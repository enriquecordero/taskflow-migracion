// ============================================================
// CODE-BEHIND LEGACY (punto de partida del workshop)
//
// Nota didáctica: fíjate cómo conviven en un mismo archivo
//   - ciclo de vida de página (Page_Load / IsPostBack)
//   - acceso a datos (SqlConnection / SqlDataAdapter)
//   - reglas de negocio (no borrar tareas completadas)
//   - manejo de la UI (DataBind del GridView)
//
// En el Módulo 1 clasificamos cada bloque: MUERE / VA AL BACKEND / VA A ANGULAR.
// ============================================================
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TaskFlow.Legacy
{
    public partial class Tareas : Page
    {
        private string Cs => ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarTareas(estado: null);
        }

        // ⚙️ VA AL BACKEND: se convierte en GET /api/tasks?status=...
        private void CargarTareas(string estado)
        {
            using (var conn = new SqlConnection(Cs))
            {
                const string sql = @"SELECT Id, Title, Priority, Status, DueDate
                                     FROM Tasks
                                     WHERE (@estado IS NULL OR Status = @estado)
                                     ORDER BY DueDate";
                var da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@estado", (object)estado ?? DBNull.Value);

                var dt = new DataTable();
                da.Fill(dt);

                // 🅰️ VA A ANGULAR: el binding a la tabla se vuelve @for sobre una signal
                gvTareas.DataSource = dt;
                gvTareas.DataBind();
            }
        }

        // ❌ MUERE: el postback del dropdown se reemplaza por un computed() en el cliente
        protected void ddlEstado_Changed(object sender, EventArgs e)
        {
            CargarTareas(ddlEstado.SelectedValue == "" ? null : ddlEstado.SelectedValue);
        }

        // Mezcla de responsabilidades: borra (backend) + aplica regla (backend) + rebindea (front)
        protected void gvTareas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Borrar") return;

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            int id = (int)gvTareas.DataKeys[rowIndex].Value;

            using (var conn = new SqlConnection(Cs))
            {
                conn.Open();

                // ⚙️ REGLA DE NEGOCIO enterrada en la UI → en la API será un 409 Conflict
                var check = new SqlCommand("SELECT Status FROM Tasks WHERE Id=@id", conn);
                check.Parameters.AddWithValue("@id", id);
                var status = (string)check.ExecuteScalar();
                if (status == "Done")
                {
                    lblError.Text = "No se puede eliminar una tarea completada.";
                    return;
                }

                var del = new SqlCommand("DELETE FROM Tasks WHERE Id=@id", conn);
                del.Parameters.AddWithValue("@id", id);
                del.ExecuteNonQuery();
            }

            // ❌ MUERE: recargar todo el grid → en Angular es un update() optimista de la signal
            CargarTareas(ddlEstado.SelectedValue == "" ? null : ddlEstado.SelectedValue);
        }
    }
}
