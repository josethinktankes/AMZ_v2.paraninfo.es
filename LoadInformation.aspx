<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="LoadInformation.aspx.cs" Inherits="LoadInformation" %>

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
           <asp:Literal ID="LIT_Titulo" runat="server"></asp:Literal> </h1>
    </div>
    <div class="form-horizontal">
        <h2>
            <asp:Literal ID="LITFile" runat="server"></asp:Literal></h2>
        <div class="control-group">
            <label class="control-label" for="TXT_fecha">
                Fecha Procesado:</label>
            <div class="controls">
                <asp:Literal ID="LIT_Fecha" runat="server"></asp:Literal>
            </div>
        </div>
        <hr />
        <h2>Datos del fichero</h2>
          <div class="control-group">
            <label class="control-label" for="LIT_Products">Productos en el fichero:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Products" runat="server" ></asp:Literal>
<%--                    <span
                        class="add-on">+</span>--%>
                    <span class="help-block">Numero de productos en el fichero</span>
            </div>
        </div>
         <div class="control-group">
            <label class="control-label" for="LIT_Update">Productos a actualizar:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Update" runat="server" />
<%--                    <span
                        class="add-on">+</span>--%>
                <span class="help-block">Numero de productos a procesar tras la comparacion con los datos de la ultima carga, si se desea reprocesar todos los productos, elimine los datos de la ultima carga del proveedor y suba de nuevo el fichero</span>
            </div>
        </div>
        <div class="control-group" id="DIV_distribucion" runat="server">
         <hr />
            <label class="control-label" for="RPT_Graficas">Distribución de productos actualizados:</label>
             <div class="controls">
                    <div class="row-fluid">
                    <asp:Repeater ID="RPT_Graficas" runat="server" OnItemDataBound="RPT_Graficas_ItemDataBound">
<%--                       <ItemTemplate>
                          <div class="span3">
                           <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                            <div class="text-center">
                                <asp:Chart ID="ChartFiles" runat="server" Width="200px" Height="200px" BackColor="Transparent" Palette="EarthTones">
                                </asp:Chart>
                            </div>
                           </div>
                        </ItemTemplate>--%>
                    <HeaderTemplate>
                        <table border="1">
                        <tr>
                            <th>Mercado</th>
                            <th>Añadidos</th>
                            <th>Actualizados</th>
                            <th>Borrados</th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_add" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_update" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_remove" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                    </asp:Repeater>
                   </div>
                 </div>
            <hr />
            </div>
    <div class="control-group">
            <label class="control-label" for="LIT_Errores">Errores:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Errores" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonErrores_Click" ID="LinkButtonErrores" runat="server" ToolTip="Ver listado de errores"><i class="icon-plus"></i></asp:LinkButton>
                 <span class="help-block">Numero de productos en el fichero con errores de valización .</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="LIT_Duplicados">Duplicados:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Duplicados" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonDuplicados_Click" ID="LinkButtonDuplicados" runat="server" ToolTip="Ver listado de isbns repetidos en el fichero"><i class="icon-plus"></i></asp:LinkButton>
                <span class="help-block">Numero de ISBN repetidos en el fichero.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="LIT_Warnings">Warnings:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Warnings" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonWarning_Click" ID="LinkButtonWarning" runat="server" ToolTip="Ver listado de warnings en el fichero"><i class="icon-plus"></i></asp:LinkButton>
                <span class="help-block">Numero de productos en el fichero con alertas de valización .</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="LIT_Pendings">Pendings:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_Pendings" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonPending_Click" ID="LinkButtonPending" runat="server" ToolTip="Ver listado de productos con stock que no llegan en el fichero"><i class="icon-plus"></i></asp:LinkButton>
<%--                    <span
                        class="add-on">+</span>--%>
                <span class="help-block">Numero de productos con stock que no aparecen en el fichero</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="LIT_PriceAlerts">Alertas de precio:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_PriceAlerts" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonPrice_Click"  ID="LinkButtonPrice" runat="server" ToolTip="Ver listado de productos con alerta de precio"><i class="icon-plus"></i></asp:LinkButton>
                <span class="help-block">Numero de productos con precios en alerta, no se procesan</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="LIT_TaxAlerts">Alertas de iva:</label>
             <div class="controls">
                    <asp:Literal ID="LIT_TaxAlerts" runat="server" />
                    <asp:LinkButton OnClick="LinkButtonTax_Click"  ID="LinkButtonTax" runat="server" ToolTip="Ver listado de productos con distintos IVA"><i class="icon-plus"></i></asp:LinkButton>
                <span class="help-block">Numero de productos con precios con distintos IVA, no se procesan</span>
            </div>
        </div>
    </div>



    <div class="form-actions">
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel" NavigateUrl="~/reviseImports.aspx"></asp:HyperLink>
    </div>
    <asp:HiddenField ID="HDN_Id" runat="server" />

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
               <asp:Literal ID="LIT_titulomodal" runat="server"></asp:Literal></p>
            <asp:GridView ID="GRD_Datos" runat="server" GridLines="none" AutoGenerateColumns="false"
                CssClass="table table-striped" OnRowDataBound="GRD_Datos_RowDataBound" 
               >
                <Columns>
                    <asp:TemplateField HeaderText="Descripcion">
                        <ItemTemplate>
                            <asp:Literal ID="LIT_descripcion" runat="server" ></asp:Literal>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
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

