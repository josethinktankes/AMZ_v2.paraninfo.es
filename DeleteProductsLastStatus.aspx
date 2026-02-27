<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="DeleteProductsLastStatus.aspx.cs" Inherits="DeleteProductsLastStatus" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="bootstrap/js/pending/bootstrap-modal.js" type="text/javascript"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />

    <div class="page-header">
        <h1>Eliminación de datos de última carga de productos</h1>
    </div>
    <p>Esta herramienta permite eliminar el último valor cargado a traves de fichero para cada uno de los productos del proveedor seleccionado.</p>
    <p><small>El borrado de un proveedor provoca que se reinicie la inserción de datos de proveedor, suponiendo todos los productos como DISTINTOS</small></p>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_Eliminar" CssClass="btn" runat="server" OnClick="BTN_Eliminar_Click"><span>Eliminar Proveedores</span></asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Proveedores" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Proveedores_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Proveedores_RowCommand">
            <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Numero productos">
                    <ItemTemplate>
                        <asp:Label ID="LBL_NumProductos" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Última Actualización">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Primera importación almacenada">
                    <ItemTemplate>
                        <asp:Label ID="LBL_FirstUpdate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>
    <uc1:Pager ID="PaginadorResultados" runat="server" />

</asp:Content>

