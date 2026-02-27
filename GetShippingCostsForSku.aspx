<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="GetShippingCostsForSku.aspx.cs" Inherits="GetShippingCostsForSku" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
 <style>
        div.configuration h2
        {
            font-size: 15px;
            font-weight: normal;
            margin-top: 15px;
            margin-bottom: 10px;
        }
        
        table.configuration
        {
            width: 100%;
            border-bottom: 1px solid #eeeeee;
            font-size: 13px;
        }
        
        table.configuration td.section
        {
            font-weight: bold;
            width: 250px;
            font-size: 12px;
        }
        
        table.configuration td
        {
            padding: 5px;
        }
        
        table.configuration input
        {
            font-size: 12px;
        }
        
        table.configuration input[type=text].small
        {
            width: 60px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>
            Consulta en linea de Gastos de Envio</h1>
        <p>Introduzca el Sku de un producto. Obtendra los datos de gastos de envío asociados a ese producto basado en su peso y destino EEUU segun las tablas de paraninfo.es</p>
        <div class="configuration">
            <h2>
                &nbsp;</h2>
            <table class="configuration">
                <tr>
                    <td class="section">
                        Sku
                    </td>
                    <td>
                        <asp:TextBox ID="TXT_Sku" runat="server"></asp:TextBox><asp:LinkButton ID="LNK_GetShippingCosts" runat="server" CssClass="button" Text="Obtener mejor precio ahora" OnClick="LNK_GetShippingCosts_Click"></asp:LinkButton>
                    </td>
                </tr>
            </table>
        </div>
        
        
    </div>
</asp:Content>
