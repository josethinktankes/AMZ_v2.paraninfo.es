<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="ListProviders.aspx.cs" Inherits="ListProviders" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    
    <div class="page-header">
        <h1>
            Proveedores <small>cargados en la herramienta</small></h1>
    </div>

    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroBloqueados" runat="server">
                </asp:DropDownList>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>

            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_Eliminar" CssClass="btn" runat="server" OnClick="BTN_Eliminar_Click"><span>Eliminar Proveedor</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <a href="NewProvider.aspx" class="btn btn-primary"><i class="icon-large icon-plus icon-white"></i> Nuevo proveedor</a>
            </div>
        </div>
    </div>

    <div class="row-fluid">
            <asp:GridView ID="GRD_Providers" runat="server" AllowPaging="false" GridLines="None"
                PageSize="10" OnRowDataBound="GRD_Providers_RowDataBound" AutoGenerateColumns="false"
                CssClass="table table-striped table-hover" EnableViewState="true">
                <HeaderStyle CssClass="header" />
                <Columns>
                    <asp:TemplateField HeaderStyle-Width="30px">
                        <%--<HeaderTemplate>
                            <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                        </HeaderTemplate>
                            --%>
                        <ItemTemplate>
                            <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Nombre / Razón social" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:HyperLink ID="HPL_ProviderName" runat="server"/> &nbsp;<asp:Label ID="LBL_Warning" runat="server" CssClass="label label-warning"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CIF" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ProviderCif" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Comisión" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Commission" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tiempo preparación (días)" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_FulfillmentLatency" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Depósito" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:CheckBox ID="CHK_IsDeposit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Plantilla Envio" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Plantilla" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
        </div>
        
</asp:Content>
