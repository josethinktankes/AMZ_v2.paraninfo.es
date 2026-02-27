<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="reviseStockSincronize.aspx.cs" Inherits="reviseStockSincronize" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

 <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
 <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="bootstrap-table/src/bootstrap-table.css" />
    <script src="moment-js/moment.min.js" type="text/javascript"></script>
   <script src="bootstrap-table/src/bootstrap-table.js" type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Datos de productos no sincronizados</h1>
    </div>
     <div class="row-fluid">
        <div class="span">
            Resultados <asp:Label ID="LBL_ResumenContadorResultados" runat="server">0</asp:Label><small> Productos encontrados</small>
        </div>
    </div>
     <div class="row-fluid">
        <div class="span">
        <h4>    Errores pendientes de actualización <asp:Label ID="LBL_ResumenContadorErrores" runat="server">0</asp:Label><small> Productos que deberian estar sincronizados tras eliminar resultados que no se pueden procesar por algun dato pendiente</small>
        </h4></div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner" style="height:70px">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroProveedor" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="DDL_FiltroSeller" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDL_FiltroSeller_IndexChanged">
                </asp:DropDownList>
                 <asp:DropDownList ID="DDL_FiltroDestination" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDL_FiltroDestination_IndexChanged">
                </asp:DropDownList>
                <asp:Button ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click" Text="Filtrar"></asp:Button>
            </div>
             <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_Marcar" ToolTip="Marca los productos en error mostardos en el grid para reprocesar, eliminando tod su historial anterior de procesados" runat="server" CssClass="btn" OnClick="BTN_Marcar_Click"
                    ><i class="icon-large icon-remove"></i> Reprocesar</asp:LinkButton>
            </div>
        </div>
    </div>
          <hr />
             <asp:ScriptManager ID="ScriptManager1" runat="server"/>
             <asp:Timer ID="TMrefresh" runat="server" OnTick="TMrefresh_Tick" Interval="5000"></asp:Timer>
             <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
              <Triggers>
             <asp:AsyncPostBackTrigger ControlID="TMrefresh" EventName="Tick" />
             </Triggers>
            <ContentTemplate>
             <fieldset>
             <div class="row-fluid">
                    <div class="progress progress-striped active">
                    <div id="DIV_PRogress" runat="server" class="progress-bar" role="progressbar" aria-valuemin="0" aria-valuemax="100"><asp:Literal ID="LIT_progress" runat="server"></asp:Literal></div>
                </div>
                <asp:Label ID="LBL_ProgressHelp" runat="server"></asp:Label>  
              <hr />
              </div>
              </fieldset>
             </ContentTemplate>
             </asp:UpdatePanel>
        <div class="row-fluid">
        <asp:GridView ID="GRD_Libros" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" >
            <Columns>
                <asp:TemplateField HeaderText="Sku">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Sku" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Proveedor" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stock local">
                    <ItemTemplate>
                        <asp:Label ID="LBL_stockLocal" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Stock sellerCentral">
                    <ItemTemplate>
                        <asp:Label ID="LBL_stockSellerCentral" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha Procesado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Producto a actualizar/causa no actualiza">
                    <ItemTemplate>
                        <asp:Label ID="LBL_UpdateOK" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>

 </asp:Content>

 

