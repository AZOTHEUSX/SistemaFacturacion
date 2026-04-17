using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Finalp.Sources.Pages
{
    public partial class FrmReportes : BasePage
    {
        readonly SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarFacturas();
        }

        void CargarFacturas()
        {
            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ListarFacturas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvFacturas.DataSource = dt;
                gvFacturas.DataBind();
            }
        }

        protected void gvFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VerDetalle")
            {
                int idFactura = int.Parse(e.CommandArgument.ToString());
                lblIdFactura.Text = idFactura.ToString();

                using (SqlConnection con = BaseCon())
                using (SqlCommand cmd = new SqlCommand("VerDetalle", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdFactura", SqlDbType.Int).Value = idFactura;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvDetalle.DataSource = dt;
                    gvDetalle.DataBind();
                }

                panelDetalle.Visible = true;
            }
        }

        protected void CerrarDetalle(object sender, EventArgs e)
        {
            panelDetalle.Visible = false;
        }
    }
}