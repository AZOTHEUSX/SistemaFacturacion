using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Finalp.Sources.Pages
{
    public partial class FrmFacturas : BasePage
    {
        readonly SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);

        public class ItemFactura
        {
            public int IdProducto { get; set; }
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public decimal Precio { get; set; }
            public decimal Subtotal { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
                CargarProductos();
                Session["detalle"] = new List<ItemFactura>();
            }
            ActualizarGrid();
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
                ddlClientes.DataSource = dt;
                ddlClientes.DataTextField = "Nombre";
                ddlClientes.DataValueField = "Id";
                ddlClientes.DataBind();
                ddlClientes.Items.Insert(0, new ListItem("-- Seleccione cliente --", "0"));
            }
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
                ddlProductos.DataSource = dt;
                ddlProductos.DataTextField = "Nombre";
                ddlProductos.DataValueField = "Id";
                ddlProductos.DataBind();
                ddlProductos.Items.Insert(0, new ListItem("-- Seleccione producto --", "0"));
            }
        }

        void ActualizarGrid()
        {
            var detalle = Session["detalle"] as List<ItemFactura>;
            if (detalle == null) return;

            gvDetalle.DataSource = detalle;
            gvDetalle.DataBind();

            decimal total = 0;
            foreach (var item in detalle)
                total += item.Subtotal;

            lblTotal.Text = "RD$ " + total.ToString("N2");
        }

        protected void AgregarProducto(object sender, EventArgs e)
        {
            if (ddlProductos.SelectedValue == "0")
            {
                lblError.Text = "Seleccione un producto!";
                return;
            }
            if (tbCantidad.Text == "" || int.Parse(tbCantidad.Text) <= 0)
            {
                lblError.Text = "Ingrese una cantidad válida!";
                return;
            }

            int idProducto = int.Parse(ddlProductos.SelectedValue);
            int cantidad = int.Parse(tbCantidad.Text);
            decimal precio = 0;
            int stockDisponible = 0;

            using (SqlConnection con = BaseCon())
            using (SqlCommand cmd = new SqlCommand("ListarProductos", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow row = dt.Select("Id = " + idProducto)[0];
                precio = decimal.Parse(row["Precio"].ToString());
                stockDisponible = int.Parse(row["Stock"].ToString());
            }

            if (cantidad > stockDisponible)
            {
                lblError.Text = "Stock insuficiente! Disponible: " + stockDisponible;
                return;
            }

            var detalle = Session["detalle"] as List<ItemFactura>;
            detalle.Add(new ItemFactura
            {
                IdProducto = idProducto,
                Producto = ddlProductos.SelectedItem.Text,
                Cantidad = cantidad,
                Precio = precio,
                Subtotal = precio * cantidad
            });

            Session["detalle"] = detalle;
            lblError.Text = "";
            tbCantidad.Text = "";
            ActualizarGrid();
        }

        protected void gvDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Quitar")
            {
                int index = int.Parse(e.CommandArgument.ToString());
                var detalle = Session["detalle"] as List<ItemFactura>;
                detalle.RemoveAt(index);
                Session["detalle"] = detalle;
                ActualizarGrid();
            }
        }

        protected void GuardarFactura(object sender, EventArgs e)
        {
            if (ddlClientes.SelectedValue == "0")
            { lblError.Text = "Seleccione un cliente!"; return; }

            var detalle = Session["detalle"] as List<ItemFactura>;
            if (detalle == null || detalle.Count == 0)
            { lblError.Text = "Agregue al menos un producto!"; return; }

            decimal total = 0;
            foreach (var item in detalle)
                total += item.Subtotal;

            int idUsuario = int.Parse(Session["usuariologueado"].ToString());
            int idCliente = int.Parse(ddlClientes.SelectedValue);
            int idFactura = 0;

            using (SqlConnection con = BaseCon())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("CrearFactura", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IdCliente", SqlDbType.Int).Value = idCliente;
                    cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                    cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = DateTime.Now.Date;
                    cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = total;
                    idFactura = Convert.ToInt32(cmd.ExecuteScalar());
                }

                foreach (var item in detalle)
                {
                    using (SqlCommand cmd = new SqlCommand("AgregarDetalle", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@IdFactura", SqlDbType.Int).Value = idFactura;
                        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = item.IdProducto;
                        cmd.Parameters.Add("@Cantidad", SqlDbType.Int).Value = item.Cantidad;
                        cmd.Parameters.Add("@PrecioUnitario", SqlDbType.Decimal).Value = item.Precio;
                        cmd.Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = item.Subtotal;
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            Session["detalle"] = new List<ItemFactura>();
            Response.Redirect("/Sources/Pages/FrmReportes.aspx");
        }

        protected void Limpiar(object sender, EventArgs e)
        {
            Session["detalle"] = new List<ItemFactura>();
            ddlClientes.SelectedIndex = 0;
            ddlProductos.SelectedIndex = 0;
            tbCantidad.Text = "";
            lblError.Text = "";
            ActualizarGrid();
        }
    }
}