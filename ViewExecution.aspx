<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="ViewExecution.aspx.cs" Inherits="ViewExecution" %>

<%@ Register src="UserControls/Notificador.ascx" tagname="Notificador" tagprefix="uc1" %>
<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<!-- STYLES -->

    <link href="Styles/jquery/jquery.tablePagination.css" rel="stylesheet" />
    <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
    <link href="Styles/grid.css" rel="stylesheet" />
    <link href="Styles/ctabuttons.css" rel="stylesheet" />
    <link href="Styles/jquery/jquery.watermark.css" rel="stylesheet" type="text/css" />
<!-- JS -->
    <script src="Scripts/jquery/jquery.tablesorter.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/jquery/jquery.tablePagination.0.2.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/jquery/jquery.watermark.js" type="text/javascript"></script>


     <style>
        div.configuration h2
        {
            font-size: 15px;
            font-weight: normal;
            margin-top: 15px;
            margin-bottom: 10px;
        }
        
        table.configuration
        {
            width: 100%;
            border-bottom: 1px solid #eeeeee;
            font-size: 13px;
        }
        
        table.configuration td.section
        {
            font-weight: bold;
            width: 250px;
            font-size: 12px;
        }
        
        table.configuration td
        {
            padding: 5px;
        }
        
        table.configuration input
        {
            font-size: 12px;
        }
        
        table.configuration input[type=text].small
        {
            width: 40px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        
        <h1>Detalle de ejecucion</h1>

        <div class="configuration">
            <table class="configuration">
                <tr>
                    <td class="section">
                        Fecha solicitud
                    </td>
                    <td>
                        <asp:Label ID="LBL_RequestDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="section">
                        Fecha respuesta
                    </td>
                    <td>
                        <asp:Label ID="LBL_ResponseDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="section">
                        Tipo Solicitud
                    </td>
                    <td>
                        <asp:Label ID="LBL_RequestType" runat="server"></asp:Label>
                    </td>
                </tr>
               <%-- <tr>
                    <td class="section">
                        Estado
                    </td>
                    <td>
                        <asp:Label ID="LBL_State" runat="server"></asp:Label>
                    </td>
                </tr>--%>
                <tr>
                    <td class="section">
                        Amazon batch_id
                    </td>
                    <td>
                        <asp:Label ID="LBL_AmazonResponseId" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <div class="grid_resume">
            <div class="grid_resumen_sections">
                <div class="grid_resume_section">
                    Items<br />
                    <asp:Label ID="LBL_ResumenPedidosTotal" runat="server">0</asp:Label><br />
                    <span class="info">Total items procesados.</span>
                </div>
            </div>
        </div>

        <div class="searcher_filters">
            <asp:LinkButton ID="BTN_BorrarSeleccionados" CssClass="button" runat="server" OnClick="BTN_BorrarSeleccionado_Click">Borrar seleccionados</asp:LinkButton>
            <asp:DropDownList ID="DDL_FiltroEstado" runat="server"></asp:DropDownList>
            <asp:LinkButton ID="BTN_Filtrar" CssClass="button" runat="server" OnClick="BTN_Filtrar_Click"><span>Filtrar</span></asp:LinkButton>
            <div class="simple_searcher">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" CssClass="water" ></asp:TextBox>
                <asp:LinkButton ID="BTN_Buscar" runat="server" CssClass="button" Text="Buscar" OnClick="BTN_Buscar_Click"/>
            </div>   
        </div>


        <div class="grid_results">
            <asp:GridView ID="GRD_Libros" runat="server" GridLines="None" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false" CssClass="tablesorter" EnableViewState="true" >
                <HeaderStyle CssClass="header" />
                <Columns>
                <asp:TemplateField HeaderStyle-Width="30px">
                    <HeaderTemplate>
                        <asp:CheckBox runat="server" ID="CHK_SeleccionTotal" />
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox runat="server" ID="CHK_Seleccion" />
                    </ItemTemplate>
                </asp:TemplateField>
                 
                    <asp:TemplateField HeaderText="SKU">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Sku" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Estado" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Respuesta">
                        <ItemTemplate>
                            <asp:Label ID="LBL_ResponseText" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
        </div>
        <uc1:Pager ID="PaginadorResultados" runat="server"/>
    </div>

    <script type="text/javascript" charset="utf-8">
        /* Ordenacion */
        $(document).ready(function () {
            $("#<%= GRD_Libros.ClientID %>").tablesorter({
                // pass the headers argument and assing a object
                headers: {
                    // assign the secound column (we start counting zero)
                    0: {
                        // disable it by setting the property sorter to false
                        sorter: false
                    },
                    2: {
                        // disable it by setting the property sorter to false
                        sorter: false
                    },
                    3: {
                        // disable it by setting the property sorter to false
                        sorter: false
                    }
                }
            }
            );
        });


        // Adds "over" class to rows on mouseover 
        $(".tablesorter tr").mouseover(function () { $(this).addClass("resaltado"); });
        // Removes "over" class from rows on mouseout 
        $(".tablesorter tr").mouseout(function () { $(this).removeClass("resaltado"); });
        </script>


</asp:Content>

