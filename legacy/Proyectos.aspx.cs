// ============================================================
// CODE-BEHIND LEGACY (segunda pantalla del inventario)
//
// Regla de negocio oculta: no se permiten dos proyectos con el mismo nombre.
// Al migrar → 409 Conflict + validación de servidor, y un test que lo cubra.
// ============================================================
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace TaskFlow.Legacy
{
    public partial class Proyectos : Page
    {
        private string Cs => ConfigurationManager.ConnectionStrings["Db"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarProyectos();
        }

        // ⚙️ VA AL BACKEND: GET /api/projects  (incluye el conteo de tareas por proyecto)
        private void CargarProyectos()
        {
            using (var conn = new SqlConnection(Cs))
            {
                const string sql = @"SELECT p.Id, p.Name,
                                            (SELECT COUNT(*) FROM Tasks t WHERE t.ProjectId = p.Id) AS TaskCount
                                     FROM Projects p
                                     ORDER BY p.Name";
                var da = new SqlDataAdapter(sql, conn);
                var dt = new DataTable();
                da.Fill(dt);

                rptProyectos.DataSource = dt;
                rptProyectos.DataBind();
            }
        }

        // ⚙️ VA AL BACKEND: POST /api/projects
        protected void btnCrear_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            var nombre = txtNombre.Text.Trim();

            using (var conn = new SqlConnection(Cs))
            {
                conn.Open();

                // ⚙️ REGLA DE NEGOCIO enterrada en la UI → en la API será un 409 Conflict
                var dup = new SqlCommand("SELECT COUNT(*) FROM Projects WHERE Name=@n", conn);
                dup.Parameters.AddWithValue("@n", nombre);
                if ((int)dup.ExecuteScalar() > 0)
                {
                    lblError.Text = "Ya existe un proyecto con ese nombre.";
                    return;
                }

                var ins = new SqlCommand("INSERT INTO Projects (Name) VALUES (@n)", conn);
                ins.Parameters.AddWithValue("@n", nombre);
                ins.ExecuteNonQuery();
            }

            txtNombre.Text = "";
            CargarProyectos(); // ❌ MUERE: recargar todo → en Angular es update() de la signal
        }
    }
}
