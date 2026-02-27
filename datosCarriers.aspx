<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="datosCarriers.aspx.cs" Inherits="datosCarriers" %>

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
            Listado de empresas de envio configuradas </h1>
    </div>
    <div class="row-fluid">
        <div class="span2">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" CssClass="lead" runat="server">0</asp:Label><br />
            <small>Empresas distintas localizadas</small><br />
            <asp:Label ID="LBL_Pendientes" runat="server" Text=""></asp:Label>
        </div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="Nombre"></asp:TextBox>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_addCategoria" CssClass="btn" runat="server" OnClick="BTN_addCategoria_Click"  ToolTip="Permite añadir nuevas configuraciones de empresas de envio"><span>Añadir</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_ModificarCategoria" CssClass="btn" runat="server" OnClick="BTN_ModificarCategoria_Click"  ToolTip="Permite actualizar los datos a utiliar"><span>Modificar</span></asp:LinkButton>
                <asp:LinkButton ID="BTN_EliminarCategoria" CssClass="btn" runat="server" OnClick="BTN_EliminarCategoria_Click"  ToolTip="Se eliminan todas las configuraciones de seleccionadas"><span>Eliminar</span></asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Categoria" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Categoria_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Categoria_RowCommand">
            <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cuenta" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LNK_Cuenta" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Mercado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Mercado" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Empresa">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Empresa" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Datos envío - Nombre">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Nombre" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Datos envío - Metodo">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Metodo" runat="server"></asp:Label><br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
         <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
       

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
                <div class="span12">
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_Mercado" Text="Mercado" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:DropDownList ID="DDL_Mercado" runat="server"></asp:DropDownList>
                        </div>
                     </div>
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_Empresa" Text="Empresa" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:TextBox ID="TXT_Empresa" runat="server"></asp:TextBox>
                        </div>
                     </div>
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_NombreEnvio" Text="Nombre envío" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:TextBox ID="TXT_NombreEnvio" runat="server"></asp:TextBox>
                        </div>
                     </div>
                     <div class="row-fluid">
                        <div class="span4">
                        <asp:Label ID="LBL_MetodoEnvio" Text="Método envío" runat="server"></asp:Label>
                        </div>
                        <div class="span8">
                        <asp:TextBox ID="TXT_MetodoEnvio" runat="server"></asp:TextBox>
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

