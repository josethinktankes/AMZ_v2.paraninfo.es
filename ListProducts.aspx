<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="ListProducts.aspx.cs" Inherits="ListProducts" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <script src="bootstrap/js/pending/bootstrap-modal.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Catálogo de productos <small>cargados en la herramienta</small></h1>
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
                <asp:DropDownList ID="DDL_FiltroEstado" runat="server">
                </asp:DropDownList>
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
                <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                       <asp:LinkButton ID="LNK_DetailProduct" runat="server" ToolTip="Detalle completo de producto" CommandName="DetailProduct" CommandArgument='<%#Eval("Sku")%>'><i class="icon-bell"></i></asp:LinkButton>
                       <asp:Label ID="LBL_Estado" runat="server"></asp:Label>
                        <br />
                        <asp:Label ID="LBL_ListaNegra" runat="server"></asp:Label>
                        <asp:Label ID="LBL_Incompleto" runat="server"></asp:Label>
                        <asp:Label ID="LBL_EnAlerta" runat="server"></asp:Label>
                        <asp:Label ID="LBL_EnAlertaTAX" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SKU" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                        <br />
                        <asp:HyperLink ID="LNK_Sku" runat="server"></asp:HyperLink>
                        &nbsp;<asp:HyperLink ID="HPL_SearchOnAmazon" Target="_blank" ToolTip="Ver en Amazon" runat="server"><i class="icon-eye-open"></i></asp:HyperLink>
                        &nbsp;<asp:LinkButton ID="LNK_SimulateReprice" runat="server" ToolTip="Simular mi precio venta con las condiciones actuales" CommandName="Simulate" CommandArgument='<%#Eval("Sku")%>'><i class="icon-screenshot"></i></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Condicion" Visible="False">
                    <ItemTemplate>
                        <asp:Label ID="LBL_ConditionType" runat="server"></asp:Label>
                        -
                        <asp:Label ID="LBL_SubConditionType" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Peso (kg)">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Weight" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Peso envio (kg)">
                    <ItemTemplate>
                        <asp:Label ID="LBL_ShippingWeight" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
<%--                <asp:TemplateField HeaderText="Envio">
                    <ItemTemplate>
                        <asp:Label ID="LBL_ShippingCosts" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Stock">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio Original">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioOriginal" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="% Margen">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LowPriceLimitPercent" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio Min">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioLimite" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio Max">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioMax" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Mi Precio">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Precio" runat="server">---</asp:Label>
                         <br />
                        <asp:Label ID="LBL_PrecioFijo" runat="server"></asp:Label>
                   </ItemTemplate>
                </asp:TemplateField>
<%--               <asp:TemplateField HeaderText="Precio Min Actual">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioLimiteSimul" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio Max Actual">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioMaxSimul" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Mi Precio Actual">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioSimul" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Precio Amazon">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PrecioBarato" runat="server" >---</asp:Label><br />
                        <asp:Label ID="LBL_LastUpdateLowPrice" runat="server" Visible="false">---</asp:Label>
                        <asp:ImageButton ID="IMG_Refresh" runat="server" Visible="false" ImageUrl="Images/icons/refresh.jpg"
                            CommandName="Refresh" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actualizado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdateStandardPrice" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <i class="icon-shopping-cart" aria-hidden="true"></i>
                        <asp:Label ID="LBL_OrderCount" runat="server" CssClass="badge"></asp:Label>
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
    <div id="myDetailModal" class="modal hide fade" tabindex="-1" style="width: 80%; left: 25%" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">×</button>
            <h3 id="myModalLabel">Detalle completo de producto</h3>
        </div>
        <div class="modal-body">
            <div class="row-fluid">
            <asp:GridView ID="GRD_LibrosDetail" runat="server" AllowPaging="false" GridLines="None"
                PageSize="10" OnRowDataBound="GRD_LibrosDetail_RowDataBound" AutoGenerateColumns="false"
                CssClass="table table-striped text-smaller" EnableViewState="true">
                <Columns>
                    <%--<asp:TemplateField HeaderStyle-Width="30px">
                        <HeaderTemplate>
                            <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="left_align">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Estado" runat="server"></asp:Label>
                            <br />
                            <asp:Label ID="LBL_ListaNegra" runat="server"></asp:Label>
                            <asp:Label ID="LBL_Incompleto" runat="server"></asp:Label>
                            <asp:Label ID="LBL_EnAlerta" runat="server"></asp:Label>
                            <asp:Label ID="LBL_EnAlertaTAX" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SKU" ItemStyle-CssClass="left_align">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                            <br />
                            <asp:HyperLink ID="LNK_Sku" runat="server"></asp:HyperLink>
 <%--                           &nbsp;<asp:HyperLink ID="HPL_SearchOnAmazon" Target="_blank" ToolTip="Ver en Amazon" runat="server"><i class="icon-eye-open"></i></asp:HyperLink>
                            &nbsp;<asp:LinkButton ID="LNK_SimulateReprice" runat="server" ToolTip="Simular mi precio venta con las condiciones actuales" CommandName="Simulate" CommandArgument='<%#Eval("Sku")%>'><i class="icon-screenshot"></i></asp:LinkButton>--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Condicion" Visible="False">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ConditionType" runat="server"></asp:Label>
                            -
                            <asp:Label ID="LBL_SubConditionType" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Proveedor">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Peso (kg)">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Weight" runat="server">---</asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Peso envio (kg)">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingWeight" runat="server">---</asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Envio">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingCosts" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Stock">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Precio Original">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioOriginal" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="% Margen">
                        <ItemTemplate>
                            <asp:Label ID="LBL_LowPriceLimitPercent" runat="server">---</asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Precio Min">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioLimite" runat="server"></asp:Label><br />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Precio Max">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioMax" runat="server"></asp:Label><br />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mi Precio">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Precio" runat="server">---</asp:Label>
                             <br />
                            <asp:Label ID="LBL_PrecioFijo" runat="server"></asp:Label>
                       </ItemTemplate>
                    </asp:TemplateField>
    <%--               <asp:TemplateField HeaderText="Precio Min Actual">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioLimiteSimul" runat="server"></asp:Label><br />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Precio Max Actual">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioMaxSimul" runat="server"></asp:Label><br />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mi Precio Actual">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioSimul" runat="server">---</asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Precio Amazon">
                        <ItemTemplate>
                            <asp:Label ID="LBL_PrecioBarato" runat="server" >---</asp:Label><br />
                            <asp:Label ID="LBL_LastUpdateLowPrice" runat="server" Visible="false">---</asp:Label>
                            <asp:ImageButton ID="IMG_Refresh" runat="server" Visible="false" ImageUrl="Images/icons/refresh.jpg"
                                CommandName="Refresh" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actualizado">
                        <ItemTemplate>
                            <asp:Label ID="LBL_LastUpdateStandardPrice" runat="server">---</asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <i class="icon-shopping-cart" aria-hidden="true"></i>
                            <asp:Label ID="LBL_OrderCount" runat="server" CssClass="badge"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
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
    <script type="text/javascript">
        function showModalDetail() {
            $('#myDetailModal').modal('show');
        }
    </script>
</asp:Content>
