<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="LimitPriceReachedProducts.aspx.cs" Inherits="LimitPriceReachedProducts" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="stylesheet" type="text/css"/>
    <style>
        h3
        {
            font-size: 15px;
            font-weight: bold;
            margin-top: 15px;
            margin-bottom: 10px;
        }
        
        p
        {
            font-size: 13px;
            font-weight: normal;
        }
        
        table
        {
            width: 100%;
        }
        
        table tr td
        {
            font-size: 13px;
            padding: 5px;
            border-bottom: 1px solid #eeeeee;
        }
        
        .ui-accordion
        {
            font-family: Arial;
            font-size: 12px;
            border:none;
            }
            
        ui-accordion-header
        {
            border-bottom: 1px solid #EBEBEB;
            background: none;
            }
    </style>
    
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.5/jquery.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js"></script>
    <script>
        $(document).ready(function () {
            $("#accordion").accordion({ collapsible: true });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>Productos que han alcanzado su precio suelo</h1>
        <p>
            A continuación se listan los productos que han alcanzado su precio suelo (precio mínimo de venta admitido) por lo que no pueden seguir compitiendo en precio con sus competidores mientras éstos no suban sus precios y sea posible volver a la batalla de precios.</p>
        <p>
            <asp:Literal ID="LIT_LastUpdate" runat="server"></asp:Literal></p>
        <div id="accordion">

            <h3>
                <a href="#">Productos que han llegado el precio suelo.
                    <asp:Label ID="LBL_ReachedLimitPriceCount" runat="server"></asp:Label></a></h3>
            <div>
                <p>
                    A continuación el listado de SKU de productos que no pueden aplicar reglas de repricing
                    debido a que su precio venta ya ha bajado hasta coincidir con el precio suelo; En
                    caso de aplicar repricing a estos productos se provocarian perdidas en la venta.</p>
                <asp:Repeater ID="RPT_ReachedLimitPrice" runat="server" OnItemDataBound="RPT_LimitPriceReached_ItemDataBound">
                    <HeaderTemplate>
                        <table>
                        <tr>
                            <th></th>
                            <th></th>
                            <th>Precio</th>
                            <th>Mejor Precio</th>
                        </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:Label ID="LBL_Sku" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_StandardPrice" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="LBL_LowestPrice" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
