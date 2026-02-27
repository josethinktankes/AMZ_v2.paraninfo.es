<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="ProductPriceTracking.aspx.cs" Inherits="ProductPriceTracking" %>
<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/morris.js/0.5.1/morris.css">
    
    <script src="//cdnjs.cloudflare.com/ajax/libs/raphael/2.1.0/raphael-min.js"></script>
    <script src="//cdnjs.cloudflare.com/ajax/libs/morris.js/0.5.1/morris.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>
            Seguimiento de precios para 
            <asp:Literal ID="LIT_Product" runat="server"></asp:Literal></h1>
        <p></p>
        <div id="myfirstchart" style="height: 250px;"></div>
    </div>
</asp:Content>

