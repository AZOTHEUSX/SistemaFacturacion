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
    public partial class FrmClientes : BasePage
    {
        readonly SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarClientes();
        }

        void CargarClientes()
        {
            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ListarClientes", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvClientes.DataSource = dt;
                gvClientes.DataBind();
            }
        }

        protected void Guardar(object sender, EventArgs e)
        {
            if (tbNombre.Text == "")
            {
                lblError.Text = "El nombre es obligatorio!";
                return;
            }

            string sp = hfId.Value == "0" ? "GuardarCliente" : "ActualizarCliente";

            using (con)
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand(sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (hfId.Value != "0")
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = int.Parse(hfId.Value);
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = tbNombre.Text;
                    cmd.Parameters.Add("@RNC", SqlDbType.VarChar).Value = tbRNC.Text;
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = tbTelefono.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = tbEmail.Text;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            Limpiar(null, null);
            CargarClientes();
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            hfId.Value = "0";
            tbNombre.Text = tbRNC.Text = tbTelefono.Text = tbEmail.Text = "";
            lblError.Text = "";
            btnGuardar.Text = "Guardar";
        }

        protected void gvClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Eliminar")
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("EliminarCliente", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                CargarClientes();
            }
            else if (e.CommandName == "Editar")
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("ListarClientes", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataRow row = dt.Select("Id = " + id)[0];
                    hfId.Value = id.ToString();
                    tbNombre.Text = row["Nombre"].ToString();
                    tbRNC.Text = row["RNC"].ToString();
                    tbTelefono.Text = row["Telefono"].ToString();
                    tbEmail.Text = row["Email"].ToString();
                    btnGuardar.Text = "Actualizar";
                }
            }
        }
    }
}