<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/NewLayout.master" AutoEventWireup="true" CodeFile="reviseImportsProviders.aspx.cs" Inherits="reviseImportsProviders" %>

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
 <style>
     #ContentPlaceHolder1_chkListSeries label
        {
            margin-left:5px;
            font-size:smaller;
        }
 </style>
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
            Ficheros de proveedores procesados</h1>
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
                <asp:TextBox Height="30" ID="TXT_DateRange" ClientIDMode="Static" CssClass="form-control" placeholder="Fecha" runat="server" />
                <asp:HiddenField ID="HDN_DateFrom" ClientIDMode="Static" runat="server" />
                <asp:HiddenField ID="HDN_DateTo" ClientIDMode="Static" runat="server" />
                <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            </div>
         </div>
    </div>
    <div class="row-fluid">
        <div class="span">
           <h4> Información contenida en los ficheros</h4>
        </div>
    </div>
    <div class="row-fluid">

                    <div class="span5">
                    <div class="text-center">
                        <asp:Chart ID="ChartFiles" runat="server" Width="400px" Height="400px" BackColor="Transparent" Palette="EarthTones">
                        </asp:Chart>
                    </div>
                    </div>
                    <div class="span5">
                   <div class="text-center">
                        <asp:Chart ID="ChartLoads" runat="server" Width="400px" Height="400px" BackColor="Transparent" Palette="EarthTones">
                        </asp:Chart>
                    </div>
                    </div>
                  <div class="span2">
                        <h4><asp:Label ID="lbl_titulo" Text="Series activas" runat="server"></asp:Label></h4>
                      <div class="custom-control custom-checkbox">
                        <asp:CheckBoxList ID="chkListSeries" runat="server" OnSelectedIndexChanged="chkCheckedChanged" AutoPostBack="true"></asp:CheckBoxList>
                  </div>
                      </div> 

    </div> 
    <div class="row-fluid">
        <div class="span">
           <h4> Información ultima carga (proveedores no bloqueados)</h4>
        </div>
    </div>  
      <div class="row-fluid">
        <asp:GridView ID="GRD_Proveedores" runat="server" AllowPaging="false" GridLines="None"
            PageSize="10" OnRowDataBound="GRD_Proveedores_RowDataBound" AutoGenerateColumns="false"
            CssClass="table table-striped text-smaller" EnableViewState="true" OnRowCommand="GRD_Proveedores_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Proveedor">
                    <ItemTemplate>
                        <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha última carga">
                    <ItemTemplate>
                        <asp:Label ID="LBL_FechaCarga" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Fecha estimada siguiente carga">
                    <ItemTemplate>
                        <asp:Label ID="LBL_SiguienteFechaCarga" runat="server">---</asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Subir fichero">
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_ViewInformation" runat="server" ToolTip="Pulse para ir a procesar fichero" CommandName="procesarFichero" CommandArgument='<%#Eval("Name")%>'><i class="icon-share-alt"></i></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Bloquear Proveedor">
                    <ItemTemplate>
                        <asp:LinkButton ID="LNK_blockProvider" runat="server" ToolTip="Pulse para ir a bloquear proveedor" CommandName="bloquearProveedor" CommandArgument='<%#Eval("Name")%>'><i class="icon-edit"></i></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    

 </asp:Content>

