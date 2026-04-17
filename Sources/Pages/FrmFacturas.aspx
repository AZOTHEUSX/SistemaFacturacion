<%@ Page Title="" Language="C#" MasterPageFile="~/Sources/Pages/MP.Master" 
    AutoEventWireup="true" CodeBehind="FrmFacturas.aspx.cs" 
    Inherits="Finalp.Sources.Pages.FrmFacturas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Facturación
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
<div class="container mt-4">
    <h3 class="mb-3">Nueva Factura</h3>

    <div class="card card-body mb-3">
        <div class="row">
            <div class="col-md-4">
                <label class="form-label">Cliente</label>
                <asp:DropDownList ID="ddlClientes" runat="server" CssClass="form-control mb-2"/>
            </div>
            <div class="col-md-4">
                <label class="form-label">Producto</label>
                <asp:DropDownList ID="ddlProductos" runat="server" CssClass="form-control mb-2"/>
            </div>
            <div class="col-md-2">
                <label class="form-label">Cantidad</label>
                <asp:TextBox ID="tbCantidad" runat="server" CssClass="form-control mb-2" placeholder="1"/>
            </div>
            <div class="col-md-2 d-flex align-items-end">
                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" 
                    CssClass="btn btn-primary w-100 mb-2" OnClick="AgregarProducto"/>
            </div>
        </div>
        <asp:Label ID="lblError" runat="server" CssClass="text-danger"/>
    </div>

    <div class="card card-body mb-3">
        <h5>Detalle de la Factura</h5>
        <asp:GridView ID="gvDetalle" runat="server" CssClass="table table-bordered"
            AutoGenerateColumns="false" OnRowCommand="gvDetalle_RowCommand">
            <Columns>
                <asp:BoundField DataField="Producto" HeaderText="Producto"/>
                <asp:BoundField DataField="Cantidad" HeaderText="Cantidad"/>
                <asp:BoundField DataField="Precio" HeaderText="Precio Unit." DataFormatString="{0:C}"/>
                <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}"/>
                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <asp:LinkButton CommandName="Quitar" CommandArgument='<%# Container.DataItemIndex %>'
                            CssClass="btn btn-danger btn-sm" runat="server">Quitar</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <div class="text-end">
            <h5>Total: <asp:Label ID="lblTotal" runat="server" Text="RD$ 0.00"/></h5>
        </div>
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Factura" 
        CssClass="btn btn-success me-2" OnClick="GuardarFactura"/>
    <asp:Button ID="btnLimpiar" runat="server" Text="Nueva Factura" 
        CssClass="btn btn-secondary" OnClick="Limpiar"/>
</div>
</asp:Content>