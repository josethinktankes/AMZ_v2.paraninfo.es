<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="TestGetProductCategories.aspx.cs" Inherits="TestGetProductCategories" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Styles/grid.css" rel="stylesheet" />
    <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Test <small>Obtener las categorias de un producto</small></h1>
    </div>
    <div class="innertube">
        <div class="form-horizontal">
            <h2>
                Introduce el SKU del producto</h2>
            <div class="control-group">
                <label class="control-label" for="TXT_SellerName">
                    SKU (isbn13)</label>
                <div class="controls">
                    <asp:TextBox ID="TXT_SKU" CssClass="input-xlarge" placeholder="SKU / Isbn13" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RFV_SKU" runat="server" CssClass="text-error" ControlToValidate="TXT_SKU"
                        Display="Dynamic" Text="* Introduzca el SKU del producto" ValidationGroup="New"
                        ErrorMessage="* Introduzca el SKU del producto"></asp:RequiredFieldValidator>
                </div>
            </div>
        </div>
        <div class="form-actions">
            <asp:LinkButton ID="LNK_ChooseProvider" runat="server" CssClass="btn btn-primary"
                Text="Consultar" ValidationGroup="New" OnClick="LNK_ChooseProvider_Click"></asp:LinkButton>
            <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
        </div>
        <div class="well-small">
            Proveedor seleccionado:
            <asp:Label ID="LBL_SelectedProvider" runat="server"></asp:Label>
        </div>
    </div>
</asp:Content>
