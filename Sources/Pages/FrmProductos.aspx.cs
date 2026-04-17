using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Finalp.Sources.Pages
{
    public partial class FrmProductos : BasePage
    {
        readonly SqlConnection con = new SqlConnection(
             ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarProductos();
        }

        void CargarProductos()
        {
            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ListarProductos", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvProductos.DataSource = dt;
                gvProductos.DataBind();
            }
        }

        protected void Guardar(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbPrecio.Text == "" || tbStock.Text == "")
            {
                lblError.Text = "Nombre, precio y stock son obligatorios!";
                return;
            }

            string sp = hfId.Value == "0" ? "GuardarProducto" : "ActualizarProducto";

            using (con)
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand(sp, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (hfId.Value != "0")
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = int.Parse(hfId.Value);
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = tbNombre.Text;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = tbDescripcion.Text;
                    cmd.Parameters.Add("@Precio", SqlDbType.Decimal).Value = decimal.Parse(tbPrecio.Text);
                    cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = int.Parse(tbStock.Text);
                    cmd.Parameters.Add("@Categoria", SqlDbType.VarChar).Value = tbCategoria.Text;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            Limpiar(null, null);
            CargarProductos();
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            hfId.Value = "0";
            tbNombre.Text = tbDescripcion.Text = tbPrecio.Text = tbStock.Text = tbCategoria.Text = "";
            lblError.Text = "";
            btnGuardar.Text = "Guardar";
        }

        protected void gvProductos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName == "Eliminar")
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("EliminarProducto", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                CargarProductos();
            }
            else if (e.CommandName == "Editar")
            {
                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("ListarProductos", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataRow row = dt.Select("Id = " + id)[0];
                    hfId.Value = id.ToString();
                    tbNombre.Text = row["Nombre"].ToString();
                    tbDescripcion.Text = row["Descripcion"].ToString();
                    tbPrecio.Text = row["Precio"].ToString();
                    tbStock.Text = row["Stock"].ToString();
                    tbCategoria.Text = row["Categoria"].ToString();
                    btnGuardar.Text = "Actualizar";
                }
            }
        }
    }
}
