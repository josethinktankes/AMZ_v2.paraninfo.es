<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="ficherosSINLI.aspx.cs" Inherits="ficherosSINLI" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="bootstrap/js/pending/bootstrap-modal.js" type="text/javascript"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Listado de pedidos sinli realizados a los distintos proveedores </h1>
    </div>
    <div class="row-fluid">
        <div class="span2">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Ficheros localizados</small><br />
            <asp:Label ID="LBL_Pendientes" runat="server" Text=""></asp:Label>
        </div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="CIF, Fichero"></asp:TextBox>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Sinli" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Sinli_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Sinli_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Cod pedido" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_CodPedido" runat="server"></asp:Label>
                        <asp:LinkButton ID="LNK_VerProductos" runat="server" ToolTip="Consultar productos del fichero" CommandName="Simulate" CommandArgument='<%#Eval("idFicheroSinliPedido")%>'><i class="icon-screenshot"></i></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Numero transacción">
                    <ItemTemplate>
                        <asp:Label ID="LBL_NumTransaccion" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_CifProveedor" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre Fichero">
                    <ItemTemplate>
                        <asp:HyperLink ID="LBL_NombreFichero" runat="server"></asp:HyperLink><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Fecha" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Numero de productos">
                    <ItemTemplate>
                        <asp:Label ID="LBL_NumProductos" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
      

<%--        <asp:GridView ID="GRD_pendientes" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_pendientes_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" >
            <Columns>
                <asp:TemplateField HeaderText="Categoria Pendiente">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Pendiente" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>--%>
    </div>
    <uc1:Pager ID="PaginadorResultados" runat="server" />
    <!-- Modal -->
    <div id="myModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                ×</button>
            <h3 id="myModalLabel">
                <asp:Label ID="LBL_TituloModal" runat="server"></asp:Label></h3>
        </div>
        <div class="modal-body">
            <div class="row-fluid">
        <asp:GridView ID="GRD_Detalle" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Detalle_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true">
            <Columns>
                <asp:TemplateField HeaderText="Isbn" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Isbn" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cantidad">
                    <ItemTemplate>
                        <asp:Label ID="LBL_cantidad" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
            </div>
        </div>
        <div class="modal-footer">
            <button class="btn btn-primary" data-dismiss="modal" aria-hidden="true">
                Salir</button>
        </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            $('#myModal').modal('show');
        }
    </script>

 </asp:Content>

