<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="ListErrors.aspx.cs" Inherits="ListProducts" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <script src="bootstrap/js/pending/bootstrap-modal.js" type="text/javascript"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            <asp:Label ID="LBL_Titulo" runat="server">0</asp:Label> <small>cargados en la herramienta</small></h1>
    </div>
    <div class="row-fluid">
        <div class="span2">
            Errores encontrados <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <asp:Literal ID="LiteralTotalProductos" runat="server"></asp:Literal> <asp:Label ID="LBL_ResumenTotal" CssClass="lead" runat="server"></asp:Label><br />
            <asp:Label ID="LBL_ResumenProcentajeErrores" CssClass="lead" runat="server">0</asp:Label><br />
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
                <asp:DropDownList ID="DDL_FiltroEstado" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="DDL_FiltroNumError" runat="server">
                </asp:DropDownList>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_Publicar" CssClass="btn" runat="server" OnClick="BTN_Publicar_Click"><span>Publicar</span></asp:LinkButton>
            </div>
                
            <div class="navbar-form pull-right">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="Sku"></asp:TextBox>
                <asp:LinkButton ID="BTN_Buscar" runat="server" CssClass="btn" OnClick="BTN_Buscar_Click"
                    ><i class="icon-large icon-search"></i> Buscar</asp:LinkButton>
            </div>
                
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Errores" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Errores_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Errores_RowCommand" >
            <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
              <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Estado" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
              <asp:TemplateField HeaderText="SKU" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
<%--                        <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                        <br />--%>
                        <asp:HyperLink ID="LNK_Sku" runat="server"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Num Error" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Error" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
<%--                <asp:TemplateField HeaderText="Proveedor" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Proveedor" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Descripcion" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Descripcion" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actualizado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdateStandardPrice" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>
    <uc1:Pager ID="PaginadorResultados" runat="server" />



    <!-- Modal -->
    <div id="myModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">×</button>
            <h3 id="myModalLabel">Simulador de precio venta</h3>
        </div>
        <div class="modal-body">
            <p>Esta herramienta realiza una simulación del precio venta del producto <strong><asp:Literal ID="LIT_SimulationModalSku" runat="server"></asp:Literal></strong> con la información actual del sistema para el mercado <strong><asp:Literal ID="LIT_ModalSimulationDestination" runat="server"></asp:Literal></strong>.</p>
            <asp:Label ID="LBL_ResumeRepricing" runat="server"></asp:Label>

            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Mejor precio Amazon
                    </label>
                    <div class="controls">
                        <asp:Label ID="LBL_ModalSimulationAmazonPrice" runat="server"></asp:Label>
                        <span class="help-block"><asp:Literal ID="LIT_ModalSimulationAmazonShippingCost" runat="server"></asp:Literal></span>
                        <span class="help-block">Información del competidor con mejor precio de venta en el mercado.</span>
                    </div>
                </div>
            </div>

            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Mi precio venta
                    </label>
                    <div class="controls">
                        <asp:Label ID="LBL_ModalSimulationMyPrice" runat="server"></asp:Label>
                        <span class="help-block"><asp:Literal ID="LIT_ModalSimulationMyShippingCost" runat="server"></asp:Literal></span>
                        <span class="help-block">Precio con el que se publicaria el producto con las condiciones actuales.</span>
                    </div>
                </div>
            </div>

            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Mi horquilla de precios
                    </label>
                    <div class="controls">
                        <asp:Label ID="LBL_ModalSimulationMyPriceRange" runat="server"></asp:Label>
                        <span class="help-block">Mi horquilla de precios mínimo - máximo.</span>
                    </div>
                </div>
            </div>
        </div>
        <div class="modal-footer">
            <button class="btn btn-primary" data-dismiss="modal" aria-hidden="true">Salir</button>
        </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>
