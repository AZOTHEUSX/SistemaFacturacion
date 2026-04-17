<%@ Page Title="" Language="C#" MasterPageFile="~/Sources/Pages/MP.Master" 
    AutoEventWireup="true" CodeBehind="FrmReportes.aspx.cs" 
    Inherits="Finalp.Sources.Pages.FrmReportes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Reportes
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
<div class="container mt-4">
    <h3 class="mb-3">Historial de Facturas</h3>

    <div class="card card-body mb-4">
        <asp:GridView ID="gvFacturas" runat="server" CssClass="table table-striped table-bordered"
            AutoGenerateColumns="false" OnRowCommand="gvFacturas_RowCommand">
            <Columns>
                <asp:BoundField DataField="Id" HeaderText="# Factura"/>
                <asp:BoundField DataField="Cliente" HeaderText="Cliente"/>
                <asp:BoundField DataField="Usuario" HeaderText="Vendedor"/>
                <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}"/>
                <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C}"/>
                <asp:TemplateField HeaderText="Detalle">
                    <ItemTemplate>
                        <asp:LinkButton CommandName="VerDetalle" CommandArgument='<%# Eval("Id") %>'
                            CssClass="btn btn-info btn-sm" runat="server">Ver detalle</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <div id="panelDetalle" runat="server" visible="false">
        <div class="card card-body">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h5>Detalle de Factura #<asp:Label ID="lblIdFactura" runat="server"/></h5>
                <asp:Button ID="btnCerrar" runat="server" Text="Cerrar" 
                    CssClass="btn btn-secondary btn-sm" OnClick="CerrarDetalle"/>
            </div>
            <asp:GridView ID="gvDetalle" runat="server" CssClass="table table-bordered"
                AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="Nombre" HeaderText="Producto"/>
                    <asp:BoundField DataField="Cantidad" HeaderText="Cantidad"/>
                    <asp:BoundField DataField="PrecioUnitario" HeaderText="Precio Unit." DataFormatString="{0:C}"/>
                    <asp:BoundField DataField="Subtotal" HeaderText="Subtotal" DataFormatString="{0:C}"/>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>
</asp:Content>