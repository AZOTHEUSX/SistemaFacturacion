using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data;

namespace Finalp.Sources.Pages
{
    public partial class FrmRegistro : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Cancelar(object sender, EventArgs e)
        {
            Response.Redirect("/Sources/Pages/FrmLogin.aspx");
        }
        readonly SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Registrar(object sender, EventArgs e)
        {
            string contraseniasinverificar = tbClave.Text;
            Regex letras = new Regex(@"[a-zA-Z]");
            Regex numeros = new Regex(@"[0-9]");
            Regex especiales = new Regex("[!\"#\\$%&'()*+,-./:;=?@\\[\\]{|}~]");

            if (tbNombres.Text == "" || tbApellidos.Text == "" || tbFecha.Text == "" || tbUsuario.Text == "")
            { lblError.Text = "Los campos no pueden quedar vacíos!"; return; }
            if (tbClave.Text != tbClave2.Text)
            { lblError.Text = "Las contraseñas no coinciden!"; return; }
            if (!letras.IsMatch(contraseniasinverificar))
            { lblError.Text = "La contraseña debe contener letras!"; return; }
            if (!numeros.IsMatch(contraseniasinverificar))
            { lblError.Text = "La contraseña debe contener números!"; return; }
            if (!especiales.IsMatch(contraseniasinverificar))
            { lblError.Text = "La contraseña debe contener caracteres especiales!"; return; }
            if (!FUImage.HasFile)
            { lblError.Text = "No se ha cargado una imagen de perfil!"; return; }
            if (FUImage.FileContent.Length >= 2097151000)
            { lblError.Text = "El tamaño de la imagen no puede ser mayor a 10 Mb!"; return; }

            using (SqlConnection con = BaseCon())
            using (SqlConnection con2 = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                con2.Open();
                SqlCommand usuario = new SqlCommand("ContarUsuario", con2) { CommandType = CommandType.StoredProcedure };
                usuario.Parameters.Add("@usuario", SqlDbType.VarChar).Value = tbUsuario.Text;
                int user = Convert.ToInt32(usuario.ExecuteScalar());
                if (user >= 1) { lblError.Text = "El usuario " + tbUsuario.Text + " ya existe!"; return; }

                byte[] imagen = FUImage.FileBytes;
                string patron = "R20221447";
                using (SqlCommand cmd = new SqlCommand("Registrar", con2))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Nombres", SqlDbType.VarChar).Value = tbNombres.Text;
                    cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar).Value = tbApellidos.Text;
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = tbFecha.Text;
                    cmd.Parameters.Add("@Usuario", SqlDbType.VarChar).Value = tbUsuario.Text;
                    cmd.Parameters.Add("@Clave", SqlDbType.VarChar).Value = tbClave.Text;
                    cmd.Parameters.Add("@Patron", SqlDbType.VarChar).Value = patron;
                    cmd.Parameters.Add("@Imagen", SqlDbType.Image).Value = imagen;
                    cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = 0;
                    cmd.ExecuteNonQuery();
                }
            }
            Response.Redirect("/Sources/Pages/FrmLogin.aspx");
        }
    }
}
