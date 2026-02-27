<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="impuestoPaisCategoria.aspx.cs" Inherits="impuestoPaisCategoria" %>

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
            Listado de impuestos configurados por pais <small>pendiente de posibles revisiones</small></h1>
    </div>
    <div class="row-fluid">
        <div class="span2">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Paises con configuración disponible</small>
        </div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroPais" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="DDL_FiltroCategoria" runat="server">
                </asp:DropDownList>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_addRelacion" CssClass="btn" runat="server" OnClick="BTN_addRelacion_Click"  ToolTip="Permite añadir nuevos tipos de impuesto por categoria"><span>Añadir</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_ModificarRelacion" CssClass="btn" runat="server" OnClick="BTN_ModificarRelacion_Click"  ToolTip="Permite actualizar los datos a utiliar"><span>Modificar</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_EliminarRelacion" CssClass="btn" runat="server" OnClick="BTN_EliminarRelacion_Click"  ToolTip="Se eliminan todas las configuraciones de seleccionadas, se pasa a utilizar la indicada por el producto"><span>Eliminar</span></asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_ImpuestoPaisCategoria" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_ImpuestoPaisCategoria_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_ImpuestoPaisCategoria_RowCommand">
            <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Pais" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LNK_Pais" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Codigo Pais">
                    <ItemTemplate>
                        <asp:Label ID="LBL_CodigoPais" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Categoria">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Categoria" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tipo impuesto">
                    <ItemTemplate>
                        <asp:Label ID="LBL_TipoImpuesto" runat="server"></asp:Label>
                        <asp:Label ID="LBL_ImporteImpuesto" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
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
                <div class="span12">
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_PaisCategoriaModal" Text="Pais" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:DropDownList ID="DDL_Pais" runat="server"></asp:DropDownList>
                        </div>
                     </div>
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_Categoria" Text="Categoria" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:DropDownList ID="DDL_Categoria" runat="server"></asp:DropDownList>
                        </div>
                     </div>
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_TipoImpuestoModal" Text="Tipo Impuesto" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:DropDownList ID="DDL_TipoImpuesto" runat="server"></asp:DropDownList>
                        </div>
                     </div>
                        <asp:LinkButton ID="BTN_Acept" CssClass="btn" runat="server" OnClick="BTN_Acept_Click"  ToolTip="Se añade/actualiza el pais indicado"><span>Aceptar</span></asp:LinkButton>
               </div>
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

