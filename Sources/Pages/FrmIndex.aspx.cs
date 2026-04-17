using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Finalp.Sources.Pages
{
    public partial class FrmIndex : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarResumen();
                CargarUltimasFacturas();
            }
        }

        void CargarResumen()
        {
            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ResumenDashboard", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblClientes.Text = dr["TotalClientes"].ToString();
                    lblProductos.Text = dr["TotalProductos"].ToString();
                    lblFacturas.Text = dr["TotalFacturas"].ToString();
                    lblVentas.Text = "RD$ " + decimal.Parse(dr["TotalVentas"].ToString()).ToString("N2");
                }
            }
        }

        void CargarUltimasFacturas()
        {
            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ListarFacturas", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 5)
                    gvUltimas.DataSource = dt.AsEnumerable()
                        .Take(5).CopyToDataTable();
                else
                    gvUltimas.DataSource = dt;
                gvUltimas.DataBind();
            }
        }
    }
}