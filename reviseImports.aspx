<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="reviseImports.aspx.cs" Inherits="reviseImports" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
  <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
  <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>
    <link rel="stylesheet" type="text/css" href="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.css" />
    <link rel="stylesheet" href="bootstrap-table/src/bootstrap-table.css" />
    <script src="moment-js/moment.min.js" type="text/javascript"></script>
   <script src="bootstrap-table/src/bootstrap-table.js" type="text/javascript"></script>
    <script type="text/javascript" src="//cdn.jsdelivr.net/bootstrap.daterangepicker/2/daterangepicker.js"></script>
    <script type="text/javascript">
        $(function () {
            $("#nav-tracking").addClass("active");
            $("#nav-tracking > a").removeAttr("href");

            var datePicker = $("#TXT_DateRange");
            var datePickerOptions = {
                locale: {
                    format: 'DD/MM/YYYY'
                },
                autoApply: true
            };

            if ($("#HDN_DateFrom").val() !== "") {
                datePickerOptions.startDate = $("#HDN_DateFrom").val();
                datePickerOptions.endDate = $("#HDN_DateTo").val();
            }

            datePicker.daterangepicker(datePickerOptions)
              .on('cancel.daterangepicker', function (ev, picker) {
                $(this).val('');
            });

            if ($("#HDN_DateFrom").val() === "")
                datePicker.val('');
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Listado de ficheros de proveedores procesados</h1>
    </div>
    <div class="row-fluid">
        <div class="span">
            Resultados<br />
            <asp:Label ID="LBL_ResumenContadorResultados" runat="server">0</asp:Label><br />
            <small>Ficheros encontrados</small>
        </div>
    </div>
    <div class="navbar table-filters">
        <div class="navbar-inner" style="height:70px">
            <div class="navbar-form pull-left">
                <asp:DropDownList ID="DDL_FiltroProveedor" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="DDL_FiltroStatus" runat="server">
                </asp:DropDownList>
                <asp:TextBox Height="30" ID="TXT_DateRange" ClientIDMode="Static" CssClass="form-control" placeholder="Fecha" runat="server" />
                <asp:HiddenField ID="HDN_DateFrom" ClientIDMode="Static" runat="server" />
                <asp:HiddenField ID="HDN_DateTo" ClientIDMode="Static" runat="server" />
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
         </div>
    </div>
    <div class="row-fluid">
        <asp:GridView ID="GRD_Libros" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Libros_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_ViewInformation" runat="server" ToolTip="Pulse para ir a detalles del fichero" CommandName="ListDetalle" CommandArgument='<%#Eval("idLoad")%>'><i class="icon-plus"></i></asp:LinkButton>
                        <asp:HyperLink ID="LNK_Provider" runat="server"></asp:HyperLink><br />
                        <asp:HyperLink ID="LNK_ProviderErrors" runat="server"></asp:HyperLink>
                        <asp:Label ID="LBL_NumberOfProductsOnFile" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha Solicitud">
                    <ItemTemplate>
                        <asp:Label ID="LBL_FechaSolicitud" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha Procesado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_LastUpdate" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Tam Bytes">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Tamanio" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Estado">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Estado" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Situación de la carga">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Situacion" runat="server">---</asp:Label><br />
                        <asp:Label ID="LBL_Pendientes" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
    </div>

 </asp:Content>

