<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="reviseAlertsTAX.aspx.cs" Inherits="reviseAlertsTAX" %>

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
            Productos en alerta de IVAs distintos <small>pendiente de posibles revisiones</small></h1>
    </div>
    <div class="row-fluid">
        <div class="span2">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Productos encontrados</small>
        </div>
        <%--<div class="span2">
            Productos<br />
            <asp:Label ID="LBL_ResumenContadorTotal" runat="server" CssClass="lead">0</asp:Label><br />
            <small>Total productos.</small>
        </div>
        <div class="span2">
            Publicados<br />
            <asp:Label ID="LBL_ResumenContadorTotalPublicados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Total productos publicados.</small>
        </div>
        <div class="span2">
            Mejor Precio<br />
            <asp:Label ID="LBL_ResumenContadorMejorPrecio" CssClass="lead" runat="server"></asp:Label><br />
            <small>Productos con mejor precio</small>
        </div>
        <div class="span2">
            Mejor Precio con stock<br />
            <asp:Label ID="LBL_ResumenContadorMejorPrecioConStock" CssClass="lead" runat="server"></asp:Label><br />
            <small>Productos mejor precio y stock</small>
        </div>--%>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroProveedor" runat="server">
                </asp:DropDownList>
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="Sku"></asp:TextBox>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_aceptarIvaNuevo" CssClass="btn" runat="server" OnClick="BTN_aceptarIvaNuevo_Click"  ToolTip="Acepta los nuevos ivas de las alertas selecionados. Se marca el nuevo IVA como correcto, a partir este momento los provedores que lleguen con el dato anterior quedarán bloqueados"><span>Aceptar nuevo IVA</span></asp:LinkButton>
<%--                <asp:LinkButton ID="BTN_LimpiarProveedor" CssClass="btn" runat="server" OnClick="BTN_LimpiarProveedor_Click"  ToolTip="Elimina las alertas del proveedor seleccionado"><span>Eliminar Alertas de proveedor</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_Limipiar" CssClass="btn" runat="server" OnClick="BTN_Limpiar_Click" ToolTip="Elimina todas las alertas existentes de todos los proveedores"><span>Limpiar Alertas</span></asp:LinkButton>--%>
                <asp:LinkButton ID="BTN_Eliminar" CssClass="btn" runat="server" OnClick="BTN_Eliminar_Click"  ToolTip="Se eliminan todas las alertas de iva selecionadas, eso desbloquea al producto del proveedor pero si no se cambia el IVA que llega en el fichero volverá a bloquearse"><span>Aceptar Iva actual</span></asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Libros" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Libros_RowCommand">
            <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SKU" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:HyperLink ID="LNK_Sku" runat="server"></asp:HyperLink>
                         <br />
                       <asp:Label ID="LBL_Incompleto" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nombre">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Nombre" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IVA actual">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Iva" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Nuevo IVA">
                    <ItemTemplate>
                        <asp:Label ID="LBL_NuevoIva" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fichero">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Fichero" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actualizado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>
    <uc1:Pager ID="PaginadorResultados" runat="server" />

 </asp:Content>

