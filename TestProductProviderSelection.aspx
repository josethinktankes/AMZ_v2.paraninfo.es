<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="TestProductProviderSelection.aspx.cs" Inherits="TestProductProviderSelection" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
<link href="Styles/grid.css" rel="stylesheet" />
 <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Test <small>Seleccionar el mejor proveedor disponible</small></h1>
    </div>

    <div class="innertube">
    <div class="form-horizontal">
        <h2>
            Elección de proveedor</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerName">
                SKU (isbn13)</label>
            <div class="controls">
                <asp:TextBox ID="TXT_SKU" CssClass="input-xlarge" placeholder="SKU / Isbn13" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RFV_SKU" runat="server" CssClass="text-error" ControlToValidate="TXT_SKU" Display="Dynamic" Text="* Introduzca el SKU del producto" ValidationGroup="New" ErrorMessage="* Introduzca el SKU del producto"></asp:RequiredFieldValidator>
            </div>
        </div>
    </div>
    <div class="form-actions">
        <asp:LinkButton ID="LNK_ChooseProvider" runat="server" CssClass="btn btn-primary" Text="Consultar"
            ValidationGroup="New" OnClick="LNK_ChooseProvider_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
    <div class="well-small">
        Proveedor seleccionado: <asp:Label ID="LBL_SelectedProvider" runat="server"></asp:Label>
    </div>
    <div class="grid_results">
        <asp:GridView ID="GRD_Proveedores" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Proveedores_RowDataBound" AutoGenerateColumns="false"
            CssClass="tablesorter" EnableViewState="true">
            <HeaderStyle CssClass="header" />
            <Columns>
                <asp:TemplateField HeaderText="SKU">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="LBL_Sku"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="SellerID">
                            <ItemTemplate>
                                <asp:Label ID="LBL_SellerID" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProviderID">
                            <ItemTemplate>
                                <asp:Label ID="LBL_ProviderID" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Margen">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LowPriceLlimitPercet" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Cantidad">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="CreationDate">
                            <ItemTemplate>
                                <asp:Label ID="LBL_CreationDate" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Actualizado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastModifcationDate" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Precio">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Price" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Iva">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Tax" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Peso">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Weight" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>
    </div>
</asp:Content>
