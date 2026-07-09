// ============================================================
// CODE-BEHIND LEGACY (formulario — punto de partida del workshop)
//
// Nota didáctica: fíjate en las tres responsabilidades mezcladas:
//   - ciclo de vida (Page_Load / !IsPostBack decide "nueva" vs "editar")
//   - acceso a datos (SELECT para cargar, INSERT/UPDATE para guardar)
//   - reglas de negocio (título obligatorio, fecha no en el pasado,
//     no editar una tarea ya completada)
//
// En el Módulo 1 clasificamos cada bloque: MUERE / VA AL BACKEND / VA A ANGULAR.
// ============================================================
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace TaskFlow.Legacy
{
    public partial class Editar : Page
    {
        private string Cs => ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        // ❌ MUERE: el id llega por QueryString → en Angular es route.snapshot.paramMap.get('id')
        private int? TareaId =>
            int.TryParse(Request.QueryString["id"], out var id) ? id : (int?)null;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return; // ❌ MUERE: el patrón !IsPostBack se vuelve ngOnInit()

            if (TareaId is int id)
            {
                litTitulo.Text = "Editar tarea";
                CargarTarea(id); // ⚙️ VA AL BACKEND: GET /api/tasks/{id}
            }
        }

        // ⚙️ VA AL BACKEND: leer una tarea para poblar el formulario
        private void CargarTarea(int id)
        {
            using (var conn = new SqlConnection(Cs))
            {
                var cmd = new SqlCommand(
                    "SELECT Title, Description, Priority, Status, DueDate FROM Tasks WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        lblError.Text = "La tarea no existe.";
                        btnGuardar.Enabled = false;
                        return;
                    }

                    txtTitulo.Text      = r.GetString(0);
                    txtDescripcion.Text = r.IsDBNull(1) ? "" : r.GetString(1);
                    ddlPrioridad.SelectedValue = r.GetString(2);
                    txtVence.Text = r.IsDBNull(4) ? "" : r.GetDateTime(4).ToString("yyyy-MM-dd");

                    // ⚙️ REGLA DE NEGOCIO enterrada en la UI → en la API será un 409 Conflict
                    if (r.GetString(3) == "Done")
                    {
                        lblError.Text = "Una tarea completada no puede editarse.";
                        btnGuardar.Enabled = false;
                    }
                }
            }
        }

        // Mezcla de responsabilidades: valida (front+back) + persiste (back) + navega (front)
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return; // los validators de servidor ya marcaron el título vacío

            // ⚙️ REGLA DE NEGOCIO: la fecha de vencimiento no puede estar en el pasado → 400
            if (DateTime.TryParse(txtVence.Text, out var vence) && vence.Date < DateTime.Today)
            {
                lblError.Text = "La fecha de vencimiento no puede estar en el pasado.";
                return;
            }

            using (var conn = new SqlConnection(Cs))
            {
                conn.Open();
                SqlCommand cmd;

                if (TareaId is int id)
                {
                    // ⚙️ VA AL BACKEND: PUT /api/tasks/{id}
                    cmd = new SqlCommand(
                        @"UPDATE Tasks SET Title=@t, Description=@d, Priority=@p, DueDate=@v
                          WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                }
                else
                {
                    // ⚙️ VA AL BACKEND: POST /api/tasks  (Status inicial = Todo)
                    cmd = new SqlCommand(
                        @"INSERT INTO Tasks (Title, Description, Priority, Status, DueDate)
                          VALUES (@t, @d, @p, 'Todo', @v)", conn);
                }

                cmd.Parameters.AddWithValue("@t", txtTitulo.Text.Trim());
                cmd.Parameters.AddWithValue("@d", (object)txtDescripcion.Text ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@p", ddlPrioridad.SelectedValue);
                cmd.Parameters.AddWithValue("@v",
                    string.IsNullOrEmpty(txtVence.Text) ? (object)DBNull.Value : vence);
                cmd.ExecuteNonQuery();
            }

            // ❌ MUERE: Response.Redirect → en Angular es router.navigate(['/tasks'])
            Response.Redirect("Tareas.aspx");
        }
    }
}
