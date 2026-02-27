<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="IncompleteProductsReport.aspx.cs" Inherits="IncompleteProductsReport" %>
<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<uc1:Notificador ID="Notificador" runat="server" />

    <div class="page-header">
        <h1>
            Informes <small>Exportación de información de productos incompletos</small></h1>
    </div>
     <div class="alert alert-info">
        <button type="button" class="close" data-dismiss="alert">&times;</button>
        <strong>Nota informativa!</strong> Esta operación puede tener un retardo importante en función del volumen de productos de que disponga.
    </div>
    <p>Desde esta utilidad puede exportar informacion de la herramienta en formato CSV para su estudio en herramientas como Excel.</p>
    
    <div class="row-fluid">
        <div class="well span4">
            <h2>Informe de productos incompletos</h2>
            <p>Este informe presenta la información de todos los productos considerados como incompletos para su análisis.</p>
            <asp:LinkButton ID="LNK_GetIncompleteProductReport" runat="server" CssClass="btn btn-primary" Text="Generar CSV de productos incompletos" OnClick="LNK_GetIncompleteProductReport_Click"></asp:LinkButton>
        </div>
        <div class="span4"></div>
        <div class="span4"></div>
    </div>
    <%--<h2>Informe de productos no publicados</h2>
    <p>Este informe cruza la informacion propia del producto con la informacion de venta esos productos en el mercado activo.</p>
    <p><asp:LinkButton ID="LNK_GetNonPublishedProductReport" runat="server" CssClass="button" Text="Generar CSV de productos no publicados" OnClick="LNK_GetNonPublishedProductReport_Click"></asp:LinkButton></p>
    --%>

    
</asp:Content>

