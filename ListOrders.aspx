<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="ListOrders.aspx.cs" Inherits="ListOrders" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
    <link href="Styles/grid.css" rel="stylesheet" />
    <script type="text/javascript" src="Scripts/DaterangePicker/jquery-ui-1.8.custom.min.js"></script>
    <script type="text/javascript" src="Scripts/DaterangePicker/jquery.daterangepicker.js"></script>
    <link href="Styles/jquery/jquery.daterangepicker.css" rel="stylesheet" />
    <link href="Styles/jquery/redmond/jquery-ui-1.7.1.custom.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Pedidos <small>Importados automaticamente de Amazon</small></h1>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroEstado" runat="server">
                </asp:DropDownList>
                <asp:TextBox ID="TXT_Periodo" runat="server" CssClass="datepicker"></asp:TextBox>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="input-large" placeholder="Nº de orden"></asp:TextBox>
                <asp:LinkButton ID="BTN_Buscar" runat="server" CssClass="btn" OnClick="BTN_Buscar_Click"
                    ><i class="icon-large icon-search"></i> Buscar</asp:LinkButton>
            </div>
        </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Orders" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Orders_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped" EnableViewState="true">
            <Columns>
                <%--<asp:TemplateField HeaderStyle-Width="30px">
                        <HeaderTemplate>
                            <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Fecha compra" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_PurchaseDate" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Detalle pedido" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <p>
                            <asp:HyperLink ID="HPL_AmazonOrderId" runat="server" />
                            <asp:Label ID="LBL_IntegrationStatus" runat="server"></asp:Label></p>
                        <asp:Repeater ID="RPT_OrderItems" runat="server" OnItemDataBound="RPT_OrderItems_ItemDataBound">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                                <br />
                                Unidades:
                                <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                                &nbsp; Sku:
                                <asp:Label ID="LBL_Sku" runat="server"></asp:Label>
                                &nbsp; Proveedor:
                                <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                                <br /><br />
                            </ItemTemplate>
                        </asp:Repeater>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Status" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tipo envío" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_ShippingService" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Importe total" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_OrderTotal" runat="server"></asp:Label>&nbsp;<asp:Label ID="LBL_OrderTotalCurrency"
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
        <div id="divPostsLoader">
            
        </div>
     <uc1:Pager ID="PaginadorResultados" runat="server" />
        

        
    </div>
    
<%--    <script type="text/javascript">
        $(window).scroll(function () {
            if ($(window).scrollTop() == $(document).height() - $(window).height()) {
                InfiniteScroll();
            }
        });

        function InfiniteScroll() {
            $('#divPostsLoader').html('<img src="Images/loader.gif">');

            //send a query to server side to present new content
            $.ajax({
                type: "POST",
                url: "ListOrders.aspx/GetOrders",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data != "") {
                        $('.divLoadData:last').after(data.d);
                    }
                    $('#divPostsLoader').empty();
                }
            })
        };

        $(function () {
            $(".datepicker").daterangepicker({ arrows: false });
        });
    </script>--%>
</asp:Content>
