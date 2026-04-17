using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Finalp.Sources.Pages
{
    public partial class FrmLogin : BasePage
    {
        readonly SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Registrarse(object sender, EventArgs e)
        {
            Response.Redirect("/Sources/Pages/FrmRegistro.aspx");
        }

        protected void Iniciar(object sender, EventArgs e)
        {
            if (tbUsuario.Text == "" || tbClave.Text == "")
            {
                lblError.Text = "Los campos no pueden quedar vacíos!";
                return;
            }

            string patron = "R20221447";
            using (con)
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("Validar", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Usuario", SqlDbType.VarChar).Value = tbUsuario.Text;
                    cmd.Parameters.Add("@Clave", SqlDbType.VarChar).Value = tbClave.Text;
                    cmd.Parameters.Add("@Patron", SqlDbType.VarChar).Value = patron;
                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        Session["usuariologueado"] = dr["Id"].ToString();
                        Response.Redirect("/Sources/Pages/FrmIndex.aspx");
                    }
                    else
                    {
                        lblError.Text = "Usuario o contraseña incorrecta!";
                    }
                }
            }
        }
    }
}