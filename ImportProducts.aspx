<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="ImportProducts.aspx.cs" Inherits="ImportProducts" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!-- STYLES -->
    <link href="Styles/ctabuttons.css" rel="stylesheet" />


    <script type="text/javascript" src="Scripts/jquery/jquery.messagebar.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>Carga masiva de Productos</h1>
        
        
        
        <p>A través de esta herramienta puedes cargar de manera automatica productos a partir de un fichero con formato CSV de hasta 4Mb.</p>
        <p><p><a href="Downloads/AMZ_Ejemplo_Productos.csv">Descargar ejemplo de archivo CSV de importacion de productos.</a> (actualizado a 07/05/2013)</p></p>
        <div class="form_detail">
            <h3>Fichero de carga masiva</h3>
            
                <input id="file_upload" type="file" name="file_upload" />
         <asp:HiddenField ID="HDN_SellerId" runat="server" />   
         <asp:HiddenField ID="HDN_DestinationId" runat="server" />
            
             
        </div>

       
    </div>

    



</asp:Content>
