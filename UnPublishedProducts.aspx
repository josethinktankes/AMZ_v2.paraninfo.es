<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master"
    AutoEventWireup="true" CodeFile="UnPublishedProducts.aspx.cs" Inherits="UnPublishedProducts" %>

<%@ Register Src="UserControls/Pager.ascx" TagName="Pager" TagPrefix="uc1" %>
<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
     <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="stylesheet" type="text/css"/>
     <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
    <link href="Styles/grid.css" rel="stylesheet" />

    <script src="Scripts/jquery/jquery.tablesorter.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
    
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.5/jquery.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>Productos no publicados</h1>
        <p>
            A continuación listado de productos No Publicados (aquellos que no se han integrado o no se han podido integrar con el mercado Amazon activo) y la causa de su estado.</p>
        <p>
            <asp:Literal ID="LIT_LastUpdate" runat="server"></asp:Literal></p>

        <div class="grid_resume">
            <div class="grid_resumen_sections">
                <div class="grid_resume_section">
                    Libros<br />
                    <asp:Label ID="LBL_ResumenProductosTotal" runat="server">0</asp:Label><br />
                    <span class="info">Total productos encontrados.</span>
                </div>
            </div>
        </div>
        <div class="searcher_filters">
            <asp:LinkButton ID="BTN_BorrarSeleccionados" CssClass="button" runat="server" OnClick="BTN_BorrarSeleccionado_Click">Borrar seleccionados</asp:LinkButton>
            <div class="simple_searcher">
                <asp:TextBox ID="TXT_BuscadorCriterios" runat="server" ></asp:TextBox>
                <asp:LinkButton ID="BTN_Buscar" runat="server" CssClass="button" Text="Buscar" OnClick="BTN_Buscar_Click"/>
            </div>   
        </div>
        <div class="grid_results">
            <asp:GridView ID="GRD_Libros" runat="server" AllowPaging="false" GridLines="None" OnRowDataBound="GRD_Libros_RowDataBound" AutoGenerateColumns="false" CssClass="tablesorter" EnableViewState="true">
            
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
                    <asp:TemplateField HeaderText="Nombre">
                        <ItemTemplate>
                            <asp:Label ID="LBL_Name" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ultima actividad">
                        <ItemTemplate>
                            <asp:Label ID="LBL_FechaUltimaActividad" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Respuesta Amazon">
                        <ItemTemplate>
                            <asp:Label ID="LBL_AmazonResponse" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
        </div>
        <uc1:Pager ID="PaginadorResultados" runat="server"/>

    </div>
        <script type="text/javascript" charset="utf-8">
            /* Paginacion */
            /*$('#<%= GRD_Libros.ClientID %>').tablePagination({});*/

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
                        6: {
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
