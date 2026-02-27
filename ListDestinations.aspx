<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="ListDestinations.aspx.cs" Inherits="ListDestinations" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="bootstrap/js/pending/bootstrap-alert.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Mis mercados <small>habilitados en Amazon</small></h1>
    </div>

     <div class="alert alert-info">
        <button type="button" class="close" data-dismiss="alert">&times;</button>
        <strong>Nota informativa!</strong> Recuerde que un mercado en estado bloqueado no se tendrá en cuenta en ninguno de los procesos del sistema por lo que quedará desactualizado hasta que vuelva a activarse.
    </div>
    
    <asp:GridView ID="GRD_Libros" runat="server" GridLines="None" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false" CssClass="table table-striped" EnableViewState="true" OnRowCommand="GRD_Libros_RowCommand">
        <Columns>
            <asp:TemplateField HeaderText="">
                <ItemTemplate>
                    <p class="lead"><asp:LinkButton ID="LNK_SelectDestination" runat="server" CommandName="Select"></asp:LinkButton>
                    &nbsp;<asp:Label ID="LBL_Blocked" runat="server" CssClass="label label-important"></asp:Label></p>
                    <asp:LinkButton ID="LNK_ViewResume" runat="server" CssClass="btn btn-link" CommandName="Resume">Ver resumen de totales <i class="icon-chevron-down"></i></asp:LinkButton>
                    <p>
                    <asp:Literal ID="LBL_ProductsResume" runat="server"></asp:Literal>
                    </p><p>
                    <asp:Literal ID="LBL_ScoreProductsResume" runat="server"></asp:Literal>
                    </p>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="">
                <ItemTemplate>
                    <asp:LinkButton ID="LNK_ConfigureDestination" runat="server" CssClass="btn" Text="Administrar" CommandName="Admin" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>

</asp:Content>

