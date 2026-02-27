<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="EditOrder.aspx.cs" Inherits="EditOrder" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            #
            <asp:Label ID="LBL_AmazonOrderId" runat="server"></asp:Label>
            <small><asp:Label ID="LBL_PurchaseDate" runat="server"></asp:Label></small> <asp:Label ID="LBL_OrderStatus" runat="server"></asp:Label> <asp:Label ID="LBL_IsNotified" runat="server"></asp:Label></h1>
    </div>

    <div class="row-fluid">
        <address>
            <strong><asp:Label ID="LBL_ShippingAddressName" runat="server"></asp:Label></strong><br />
            <asp:Label ID="LBL_ShippingAddressLine1" runat="server"></asp:Label><br />
            <asp:Label ID="LBL_ShippingAddressLine2" runat="server"></asp:Label><br />
            <asp:Label ID="LBL_ShippingAddressCountry" runat="server"></asp:Label><br />
            <asp:Label ID="LBL_ShippingAddressPhone" runat="server"></asp:Label><br />
        </address>
    </div>
    
    <div class="row-fluid">
        <asp:GridView ID="GRD_OrderItems" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_OrderItems_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped table-hover" EnableViewState="true">
            <HeaderStyle CssClass="header" />
            <Columns>
                <%--<asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Detalle producto" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <b>
                            <asp:Label ID="LBL_OrderItemTitle" runat="server"></asp:Label><br />
                        </b>Order-Item Id:
                        <asp:Label ID="LBL_OrderItemID" runat="server"></asp:Label><br />
                        Cantidad:
                        <asp:Label ID="LBL_OrderItemQuantity" runat="server"></asp:Label><br />
                        Sku:
                        <asp:Label ID="LBL_OrderItemSku" runat="server"></asp:Label><br />
                        Proveedor:
                        <asp:Label ID="LBL_OrderItemProvider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_OrderItemPrice" runat="server"></asp:Label>
                        <asp:Label ID="LBL_OrderItemPriceCurrencyCode" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Gastos de envío" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_OrderItemShippingPrice" runat="server"></asp:Label>
                        <asp:Label ID="LBL_OrderItemShippingPriceCurrencyCode" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>
    <div class="form-actions">
        <asp:HyperLink ID="HPL_GoBack" runat="server" CssClass="btn" Text="Volver" NavigateUrl="ListOrders.aspx" />
    </div>
</asp:Content>
