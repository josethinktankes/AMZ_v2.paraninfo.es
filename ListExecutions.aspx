<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="ListExecutions.aspx.cs" Inherits="ListExecutions" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script src="bootstrap/js/pending/bootstrap-modal.js" type="text/javascript"></script>

    <script type="text/javascript" src="Scripts/DaterangePicker/jquery-ui-1.8.custom.min.js"></script>
    <script type="text/javascript" src="Scripts/DaterangePicker/jquery.daterangepicker.js"></script>
    <link href="Styles/jquery/jquery.daterangepicker.css" rel="stylesheet" />
    <link href="Styles/jquery/redmond/jquery-ui-1.7.1.custom.css" rel="stylesheet" />




<style type="text/css">
    table.table span
    {
           font-size: 11px;
        }
    
    table.table a
    {
           font-size: 11px;
        }
</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Cargas de datos <small>estado sincronizacion Amazon</small></h1>
    </div>

    <div class="navbar table-filters">
        <div class="navbar-inner">
            <div class="navbar-form pull-left">
                <asp:TextBox ID="TXT_Periodo" runat="server" CssClass="datepicker"></asp:TextBox>
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click" ><i class="icon-large icon-search"></i> Buscar</asp:LinkButton>
            </div>
        </div>
    </div>

    <div class="row-fluid">
        <asp:GridView ID="GRD_ProductLoads" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_ProductLoads_RowDataBound" OnRowCommand="GRD_ProductLoads_RowCommand" AutoGenerateColumns="false"
            CssClass="table table-striped" EnableViewState="true">
            <Columns>
                <asp:TemplateField HeaderText="Fecha solicitud" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_ViewExecutions" runat="server" CommandName="ListExecutions" CommandArgument='<%#Eval("ID")%>'><i class="icon-plus"></i></asp:LinkButton>
                        <asp:Label ID="LBL_RequestDate" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Usuario" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="LBL_RequestUser" runat="server"></asp:Label><br />
                        <asp:Label ID="LBL_ProductLoadType" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Estado" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_RequestStatus" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Proveedor" ItemStyle-CssClass="left_align">
                    <ItemTemplate>
                        <asp:Label ID="LBL_ProviderName" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fichero" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:HyperLink ID="HPL_FileName" runat="server"></asp:HyperLink><br />
                        <asp:Label ID="LBL_NumberOfProductsOnFile" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Resultado" ItemStyle-VerticalAlign="Top">
                    <ItemTemplate>
                        <asp:HyperLink ID="HPL_ErrorFile" runat="server"></asp:HyperLink><br />
                        <asp:Label ID="LBL_NumberOfErrorsOnFile" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    


    <!-- Modal -->
    <div id="myModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">×</button>
            <h3 id="myModalLabel">Feeds generados a partir de la carga</h3>
        </div>
        <div class="modal-body">
            <p>Una importación de datos puede generar comunicacion de la herramienta con los mercados activos de amazon. A continuación la lista de Feeds generados a partir de la carga seleccionada y su estado actual:</p>
            <asp:GridView ID="GRD_Executions" runat="server" GridLines="None" OnRowDataBound="GRD_Executions_RowDataBound" AutoGenerateColumns="false" CssClass="table table-striped" EnableViewState="true"> 
                <Columns>
                    <asp:TemplateField HeaderText="Fecha" >
                        <ItemTemplate>
                            <asp:Label ID="LBL_RequestDate" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Mercado" >
                        <ItemTemplate>
                            <asp:Label ID="LBL_DestinationName" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tipo" >
                        <ItemTemplate>
                            <asp:Label ID="LBL_FileName" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Estado" >
                        <ItemTemplate>
                            <asp:Label ID="LBL_State" runat="server" CssClass="badge badge-tag"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
        <div class="modal-footer">
            <button class="btn btn-primary" data-dismiss="modal" aria-hidden="true">Salir</button>
        </div>
    </div>
    <script type="text/javascript">
        $(function () {
            $(".datepicker").daterangepicker({ arrows: false });
        });


        function showModal() {
            $('#myModal').modal({
                backdrop: true,
                keyboard: true,
                show: true
            }).css({
                // make width 90% of screen
                'width': function () {
                    return ($(document).width() * .9) + 'px';
                },
                // center model
                'margin-left': function () {
                    return -($(this).width() / 2);
                }
            });
        }


        
    </script>
</asp:Content>

