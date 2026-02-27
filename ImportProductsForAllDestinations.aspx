<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="ImportProductsForAllDestinations.aspx.cs" Inherits="ImportProductsForAllDestinations" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    
    <div class="page-header">
        <h1>
            Carga de productos <small>Aplicable a todos los mercados habilitados</small> <asp:Label ID="LBL_NotifyProductsToExternalSystem" runat="server"></asp:Label></h1>
    </div>
    <%--<div class="alert">
        <button type="button" class="close" data-dismiss="alert">&times;</button>
        <strong>Atención!</strong> SIEMPRE QUE SE CARGUE UN FICHERO PROVOCARA QUE EL STOCK DEL PROVEEDOR INCLUIDO EN EL FICHERO SE RESETEE A CERO ANTES DE PROCESAR LA INFORMACION
    </div>--%>
    <p>A través de esta herramienta puedes cargar de manera automatica productos a partir de un fichero con formato predefinido y extensión CSV de hasta 4Mb.</p>
    <p>Una vez procesado el fichero, en el caso de existir errores, podrá descargar un CSV donde se detallará por cada producto el error por el cual no pudo cargarse en el sistema; solucione los conflictos y vuelva a cargar los productos corregidos con esta misma herramienta.</p>
    <p class="well"><i class="icon-download"></i> <a href="Downloads/AMZ_Ejemplo_Productos.csv">Descargar ejemplo de archivo CSV de importacion de productos.</a> (actualizado a 07/05/2013)</p>
    
    <div class="form-horizontal">
        <div class="control-group" id="divProveedor" runat="server">
            <label class="control-label">Proveedor</label>
        
            <div class="controls">
                <asp:Label runat="server" ID="LBL_Proveedor"></asp:Label><br />
                <asp:CheckBox id="chk_lastStatusProvider" runat="server" Text="Activa la casilla si quierres borrar todos los datos de carga anteriores almacenados" Checked="false"/>
                <span class="help-block">Permite borrar los datos de ultima carga del proveedor.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label">Tipo de carga</label>
        
            <div class="controls">

                <div class="radio">
                  <asp:RadioButtonList ID="RBL_ProductLoadType" runat="server" AutoPostBack="true">
                        <asp:ListItem Value="0" Text="Procesar la informacion del fichero sobrescribiendo los productos existentes"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Resetear el stock de el/los proveedores del fichero y procesar la informacion del fichero sobrescribiendo los productos existentes"></asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <span class="help-block">Seleccionar el tipo de carga para indicar el tipo de procesamiento que debe realizarse en base al fichero seleccionado.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label">Seleccionar fichero</label>
            <div class="controls">
                <asp:FileUpload id="file_upload" type="file" name="file_upload" runat="server" />
                <span class="help-block">Busque y seleccione en su equipo el fichero de productos con el formato indicado en el ejemplo descargable anterior.</span>
            </div>
        </div>
        <div class="control-group">
             <label class="control-label"></label>
           <div class="controls">
            <asp:LinkButton ID="LNK_Upload" runat="server" CssClass="btn btn-primary" Text="Upload File"
                OnClick="LNK_Upload_Click"></asp:LinkButton>
            </div>
        </div>
    </div>
            

             
        

    



</asp:Content>
