<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="ImportWeightForAllDestinations.aspx.cs" Inherits="ImportWeightForAllDestinations" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

 </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />

    <div class="page-header">
        <h1>
            Carga de pesos <small>Aplicable a todos los productos del vendedor</small></h1>
    </div>
    <p>A través de esta herramienta puedes cargar de manera automatica productos a partir de un fichero con formato predefinido y extensión CSV de hasta 4Mb.</p>
    <p>Una vez procesado el fichero, en el caso de existir errores, podrá descargar un CSV donde se detallará por cada producto el error por el cual no pudo cargarse en el sistema; solucione los conflictos y vuelva a cargar el fichero corregido con esta misma herramienta.</p>
    <p class="well"><i class="icon-download-alt"></i> <a href="Downloads/AMZ_Ejemplo_Peso.csv">Descargar ejemplo de archivo CSV de importacion de pesos.</a> (actualizado a 12/06/2013)</p>
    
    <div class="form-horizontal">
        <div class="control-group">
            <label class="control-label">Seleccionar fichero</label>
        
            <div class="controls">
                <asp:FileUpload id="file_upload" type="file" name="file_upload" runat="server" />
                <span class="help-block">Busque y seleccione en su equipo el fichero de pesos con el formato indicado en el ejemplo descargable anterior.</span>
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
    <asp:HiddenField ID="HDN_SellerId" runat="server" />   
    <asp:HiddenField ID="HDN_DestinationId" runat="server" />

<%--<div class="container">
  <div class="alert alert-danger alert-dismissible" id="myAlert" visible="false">
    <a href="#" class="close">&times;</a>
    <strong>Error!</strong> Flash was not detected or flash version is not supported.".
  </div>
</div>--%>



</asp:Content>
