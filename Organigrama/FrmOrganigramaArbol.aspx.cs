using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplicationOrganigrama.Organigrama
{
    public partial class FrmOrganigramaArbol : System.Web.UI.Page
    {
        protected string empleadosJson = "[]"; // Se inyecta en el script
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                empleadosJson = ObtenerDatosOrganigrama();
            }
        }
        string RetornarListaEmployes()
        {
            return string.Empty;
        }
        private string ObtenerDatosOrganigrama()
        {
            var lista = new List<object>();
            string[] imagenesEjemplo = new string[]
            {
        "https://cdn.balkan.app/shared/2.jpg",
        "https://cdn.balkan.app/shared/3.jpg",
        "https://cdn.balkan.app/shared/4.jpg",
        "https://cdn.balkan.app/shared/5.jpg",
        "https://cdn.balkan.app/shared/6.jpg",
        "https://cdn.balkan.app/shared/7.jpg",
        "https://cdn.balkan.app/shared/8.jpg"
            };

            Random rnd = new Random();
            int jefeId = -1;

            using (SqlConnection conn = new SqlConnection("Server=(localdb)\\MSSQLLocalDB;Database=BD_Desarollo;Trusted_Connection=True;"))
            {
                conn.Open();
                string query = @"
            SELECT 
            e.id,
            e.nombre,
            e.cargo,
            e.imagen,
            CASE 
                    WHEN e.IdPadre = 7 THEN 'Jefe'
                    ELSE 'Subordinado'
            END AS Jerarquia
            FROM dbo.Empleados e
            WHERE estado = 0 AND id <> 7";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var empleadosRaw = new List<dynamic>();

                    while (reader.Read())
                    {
                        string jerarquia = reader["Jerarquia"].ToString();
                        int id = Convert.ToInt32(reader["id"]);

                        if (jerarquia == "Jefe")
                        {
                            jefeId = id;
                        }

                        string imagen = reader["imagen"] == DBNull.Value || string.IsNullOrWhiteSpace(reader["imagen"].ToString())
                            ? imagenesEjemplo[rnd.Next(imagenesEjemplo.Length)]
                            : reader["imagen"].ToString();

                        empleadosRaw.Add(new
                        {
                            id = id,
                            nombre = reader["nombre"].ToString(),
                            cargo = reader["cargo"].ToString(),
                            photo = imagen,
                            jerarquia = jerarquia
                        });
                    }

                    foreach (var emp in empleadosRaw)
                    {
                        lista.Add(new
                        {
                            id = emp.id,
                            pid = emp.jerarquia == "Subordinado" ? jefeId : (int?)null,
                            Employee_Name = emp.nombre,
                            Title = emp.cargo,
                            Photo = emp.photo
                        });
                    }
                }
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string json = serializer.Serialize(lista);

            // Reemplaza propiedad para OrgChart
            json = json.Replace("Employee_Name", "Employee Name");

            return json;
        }
    }
}
