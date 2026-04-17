<%@ Page Title="" Language="C#" MasterPageFile="~/Sources/Pages/MP.Master" 
    AutoEventWireup="true" CodeBehind="FrmIndex.aspx.cs" 
    Inherits="Finalp.Sources.Pages.FrmIndex" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Inicio
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
<div class="container mt-4">
    <h3 class="mb-4">Panel de Control</h3>
    <div class="row">
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-primary text-center p-3">
                <h5>Clientes</h5>
                <h2><asp:Label ID="lblClientes" runat="server"/></h2>
                <small>registrados</small>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-success text-center p-3">
                <h5>Productos</h5>
                <h2><asp:Label ID="lblProductos" runat="server"/></h2>
                <small>en inventario</small>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-warning text-center p-3">
                <h5>Facturas</h5>
                <h2><asp:Label ID="lblFacturas" runat="server"/></h2>
                <small>emitidas</small>
            </div>
        </div>
        <div class="col-md-3 mb-3">
            <div class="card text-white bg-danger text-center p-3">
                <h5>Total Ventas</h5>
                <h2><asp:Label ID="lblVentas" runat="server"/></h2>
                <small>acumulado</small>
            </div>
        </div>
    </div>

    <div class="row mt-3">
        <div class="col-md-4 mb-3">
            <div class="card card-body text-center">
                <h5>Accesos rápidos</h5>
                <a href="/Sources/Pages/FrmFacturas.aspx" class="btn btn-primary mb-2">Nueva Factura</a>
                <a href="/Sources/Pages/FrmProductos.aspx" class="btn btn-success mb-2">Gestionar Productos</a>
                <a href="/Sources/Pages/FrmClientes.aspx" class="btn btn-info mb-2">Gestionar Clientes</a>
                <a href="/Sources/Pages/FrmReportes.aspx" class="btn btn-secondary">Ver Reportes</a>
            </div>
        </div>
        <div class="col-md-8 mb-3">
            <div class="card card-body">
                <h5>Últimas Facturas</h5>
                <asp:GridView ID="gvUltimas" runat="server" CssClass="table table-sm table-striped"
                    AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="#"/>
                        <asp:BoundField DataField="Cliente" HeaderText="Cliente"/>
                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}"/>
                        <asp:BoundField DataField="Total" HeaderText="Total" DataFormatString="{0:C}"/>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</div>
</asp:Content>