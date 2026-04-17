<%@ Page Title="" Language="C#" MasterPageFile="~/Sources/Pages/MP.Master" 
    AutoEventWireup="true" CodeBehind="FrmClientes.aspx.cs" 
    Inherits="Finalp.Sources.Pages.FrmClientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="title" runat="server">
    Clientes
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="body" runat="server">
<div class="container mt-4">
    <h3 class="mb-3">Gestión de Clientes</h3>
    <div class="card card-body mb-4">
        <div class="row">
            <div class="col-md-4">
                <asp:HiddenField ID="hfId" runat="server" Value="0" />
                <div class="mb-2">
                    <asp:TextBox ID="tbNombre" runat="server" CssClass="form-control" placeholder="Nombre completo"/>
                </div>
                <div class="mb-2">
                    <asp:TextBox ID="tbRNC" runat="server" CssClass="form-control" placeholder="RNC (opcional)"/>
                </div>
                <div class="mb-2">
                    <asp:TextBox ID="tbTelefono" runat="server" CssClass="form-control" placeholder="Teléfono (opcional)"/>
                </div>
                <div class="mb-2">
                    <asp:TextBox ID="tbEmail" runat="server" CssClass="form-control" placeholder="Email (opcional)"/>
                </div>
                <asp:Label ID="lblError" runat="server" CssClass="text-danger d-block mb-2"/>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" 
                    CssClass="btn btn-success me-2" OnClick="Guardar"/>
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" 
                    CssClass="btn btn-secondary" OnClick="Limpiar"/>
            </div>
            <div class="col-md-8">
                <asp:GridView ID="gvClientes" runat="server" CssClass="table table-striped table-bordered"
                    AutoGenerateColumns="false" OnRowCommand="gvClientes_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="ID" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                        <asp:BoundField DataField="RNC" HeaderText="RNC" />
                        <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:TemplateField HeaderText="Acciones">
                            <ItemTemplate>
                                <asp:LinkButton CommandName="Editar" CommandArgument='<%# Eval("Id") %>'
                                    CssClass="btn btn-warning btn-sm me-1" runat="server">Editar</asp:LinkButton>
                                <asp:LinkButton CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>'
                                    CssClass="btn btn-danger btn-sm" runat="server"
                                    OnClientClick="return confirm('¿Eliminar este cliente?')">Eliminar</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</div>
</asp:Content>