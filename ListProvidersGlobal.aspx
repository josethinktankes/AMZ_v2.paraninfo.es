<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="ListProvidersGlobal.aspx.cs" Inherits="ListProvidersGlobal" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
  <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <link rel="stylesheet" type="text/css" href="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.css" />
    <link rel="stylesheet" href="bootstrap-table/src/bootstrap-table.css" />
    <script src="moment-js/moment.min.js" type="text/javascript"></script>
   <script src="bootstrap-table/src/bootstrap-table.js" type="text/javascript"></script>
    <script type="text/javascript" src="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.js"></script>
  <style>
     #ContentPlaceHolder1_chkMercados label
        {
            margin-left:5px;
            font-size:smaller;
        }
 </style></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Listado de proveedores</h1>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner" style="height:70px">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroProveedor" runat="server">
                </asp:DropDownList>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
         </div>
    </div>
      <div class="row-fluid">
        <asp:GridView ID="GRD_Proveedores" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Proveedores_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Proveedores_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_Bloquear" runat="server" ToolTip="Pulse para bloquear el proveedor" CommandName="bloqueaProveedor" CommandArgument='<%#Eval("Name")%>'><i class="icon-remove-circle"></i></asp:LinkButton>
                        <asp:LinkButton ID="LNK_DesBloquear" runat="server" ToolTip="Pulse para desbloquear el proveedor" CommandName="desbloqueaProveedor" CommandArgument='<%#Eval("Name")%>'><i class="icon-ok-circle"></i></asp:LinkButton>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

      <div id="myModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                ×</button>
            <h3 id="myModalLabel">
                <asp:Literal ID="MOD_titulo" runat="server"></asp:Literal></h3>
        </div>
        <div class="modal-body">
            <p>
            <div class="controls">
               <asp:Literal ID="LIT_titulomodal" runat="server"></asp:Literal></p>
               <div class="input-append" runat="server" id="chkRecarga">
               <asp:CheckBox ID="CHK_recargaDatos" runat="server" Text="Active la casilla si quiere realizar la carga de datos anteriores al bloqueo."/>
                </div>
                <hr />
                <div class="radio">
                   <asp:CheckBoxList ID="chkMercados" runat="server" ></asp:CheckBoxList>
                </div>
             </div>
        <div class="modal-footer">
             <asp:LinkButton ID="LNK_Actualizar" runat="server" CssClass="btn btn-success" OnClick="btnActualizarClick">
                 <span class="glyphicon glyphicon-chevron-right" aria-hidden="true" ></span>&nbsp;Actualizar</asp:LinkButton>
            <button class="btn btn-secondary" data-dismiss="modal" aria-hidden="true" id="save-event">
                Salir</button>
        </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            $('#myModal').modal('show');
        }
    </script>


 </asp:Content>

