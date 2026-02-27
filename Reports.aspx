<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="Reports.aspx.cs" Inherits="Reports" %>
<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<uc1:Notificador ID="Notificador" runat="server" />

    <div class="page-header">
        <h1>
            Informes <small>Exportación de información de productos</small></h1>
    </div>
     <%--<div class="alert alert-info">
        <button type="button" class="close" data-dismiss="alert">&times;</button>
        <strong>Nota informativa!</strong> Esta operación puede tener un retardo importante en función del volumen de productos de que disponga.
    </div>--%>
    <p>Desde esta utilidad puede exportar informacion de la herramienta en formato CSV para su estudio en herramientas como Excel.</p>
    
    <div class="row-fluid">
        <div class="well span4">
            <h2>Informe completo de productos</h2>
            <p>Este informe cruza la informacion propia del producto con la informacion de venta en el mercado activo.</p>
            <asp:LinkButton ID="LNK_GetFullProductReport" runat="server" CssClass="btn btn-primary" Text="Generar CSV completo de productos" OnClick="LNK_GetFullProductReport_Click"></asp:LinkButton>
        </div>
        <div class="span4"></div>
        <div class="span4"></div>
    </div>

    <div class="row-fluid">
        <asp:GridView ID="GRD_ReportRequest" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_ReportRequest_RowDataBound" OnRowDeleting="GRD_ReportRequest_RowDeleting" OnRowCommand="GRD_ReportRequest_RowCommand" AutoGenerateColumns="false"
            CssClass="table table-striped">
            <Columns>
                <asp:TemplateField HeaderText="Fecha solicitud" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_RequestDate" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Usuario" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_RequestUser" runat="server"></asp:Label><br />
                        <asp:Label ID="LBL_RequestType" runat="server" CssClass="label label-inverse"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="left_align">
                <HeaderTemplate>
                            Estado&nbsp;<asp:LinkButton ID="LNK_RefreshPage" ToolTip="Actualizar estado de solicitudes" runat="server" CssClass="" OnClick="LNK_RefreshPage_Click"><i class="icon-refresh"></i></asp:LinkButton>                
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:Label ID="LBL_RequestStatus" runat="server"></asp:Label><br />
                        <asp:Label ID="LBL_ResponseDate" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fichero" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:HyperLink ID="HPL_FileName" runat="server"></asp:HyperLink>
                        
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="" ItemStyle-VerticalAlign="Top">
                    
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_DeleteReportRequest" runat="server" ToolTip="Eliminar la solicitud y el informe asociado si éste ya se hubiera generado" CommandName="Delete" CommandArgument='<%#Eval("ID")%>'><i class="icon-remove"></i> Eliminar</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    
    <%--<h2>Informe de productos no publicados</h2>
    <p>Este informe cruza la informacion propia del producto con la informacion de venta esos productos en el mercado activo.</p>
    <p><asp:LinkButton ID="LNK_GetNonPublishedProductReport" runat="server" CssClass="button" Text="Generar CSV de productos no publicados" OnClick="LNK_GetNonPublishedProductReport_Click"></asp:LinkButton></p>
    --%>

    
</asp:Content>

