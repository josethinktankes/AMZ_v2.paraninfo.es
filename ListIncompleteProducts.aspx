<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="ListIncompleteProducts.aspx.cs" Inherits="ListIncompleteProducts" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="bootstrap/js/bootstrap-tooltip.js" type="text/javascript"></script>
    <script src="bootstrap/js/bootstrap-popover.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Catálogo de productos incompletos <small>cargados en la herramienta</small></h1>
    </div>

    <div class="row-fluid">
        <div class="span2">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Productos encontrados</small>
        </div>
        <div class="span2">
            Productos incompletos<br />
            <asp:Label ID="LBL_ResumenContadorTotal" runat="server" CssClass="lead">0</asp:Label><br />
            <small>Total productos incompletos.</small>
        </div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroProveedor" runat="server">
                </asp:DropDownList>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="Sku, Titulo"></asp:TextBox>
                <asp:LinkButton ID="BTN_Buscar" runat="server" CssClass="btn" OnClick="BTN_Buscar_Click"
                    ><i class="icon-large icon-search"></i> Buscar</asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Libros" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Libros_RowCommand">
            <Columns>
                <%--<asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="SKU" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                        <br />
                        <asp:HyperLink ID="LNK_Sku" runat="server"></asp:HyperLink>
                        <%--&nbsp;<asp:HyperLink ID="HPL_SearchOnAmazon" Target="_blank" ToolTip="Ver en Amazon" runat="server"><i class="icon-eye-open"></i></asp:HyperLink>
                        &nbsp;<asp:LinkButton ID="LNK_SimulateReprice" runat="server" ToolTip="Simular mi precio venta con las condiciones actuales" CommandName="Simulate" CommandArgument='<%#Eval("Sku")%>'><i class="icon-screenshot"></i></asp:LinkButton>--%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Causa Error">
                    <ItemTemplate>
                        <asp:Label ID="LBL_CausaError" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Peso (kg)">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Weight" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stock">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio sin impuestos">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioOriginal" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="% IVA">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Tax" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="% Margen">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LowPriceLimitPercent" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha alta">
                    <ItemTemplate>
                        <asp:Label ID="LBL_CreationDate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Competencia">
                    <ItemTemplate>
                        <asp:HyperLink ID="HPL_Competitor" runat="server" CssClass="mi-popover" rel="popover" ></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>

    <script>
        $(function () {
            $(".mi-popover").popover({ trigger: 'hover', placement: 'bottom' });
        });
    </script>

</asp:Content>
