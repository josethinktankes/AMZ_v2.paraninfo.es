<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="ListPlantillas.aspx.cs" Inherits="ListPlantillas" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    
    <div class="page-header">
        <h1>
            Plantillas de envio <small>cargados en la herramienta</small></h1>
    </div>

    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-right">
                <asp:LinkButton ID="BTN_Eliminar" CssClass="btn" runat="server" OnClick="BTN_Eliminar_Click"><span>Eliminar Plantilla</span></asp:LinkButton>
            </div>
            <div class="navbar-form pull-right">
                <a href="NewPlantilla.aspx" class="btn btn-primary"><i class="icon-large icon-plus icon-white"></i> Nueva plantilla</a>
            </div>
        </div>
    </div>

    <div class="row-fluid">
            <asp:GridView ID="GRD_Plantillas" runat="server" AllowPaging="false" GridLines="None"
                PageSize="10" OnRowDataBound="GRD_Plantillas_RowDataBound" AutoGenerateColumns="false"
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
                     <asp:TemplateField HeaderText="Nombre " ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:HyperLink ID="HPL_PlantillaNombre" runat="server"/> 
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Envio España" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingEspania" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Transito España" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_TransitoEspania" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Envio Baleares" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingBaleares" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Transito Baleares" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_TransitoBaleares" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Envio Canarias" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingCanarias" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Transito Canarias" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_TransitoCanarias" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Envio Internacional" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ShippingInternacional" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="Transito Internacional" ItemStyle-VerticalAlign="Top">
                        <ItemTemplate>
                            <asp:Label ID="LBL_TransitoInternacional" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
        </div>
        
</asp:Content>
