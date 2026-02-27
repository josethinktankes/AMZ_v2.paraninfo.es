<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="NewServerTask.aspx.cs" Inherits="NewServerTask" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="jquery-plugins/multi-select-master/css/multi-select.css" rel="stylesheet"
        type="text/css" />
    <script src="jquery-plugins/multi-select-master/js/jquery.multi-select.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
<div class="page-header">
        <h1>
            Tareas de servidor  <small>Nueva solicitud de ejecución de tarea</small></h1>
    </div>
    <div class="form-horizontal">
        <h2>
            Configuración</h2>
        <div class="control-group">
            <label class="control-label" for="DDL_FeedTypes">
                Tipo de comunicación</label>
            <div class="controls">
                <asp:DropDownList ID="DDL_FeedTypes" runat="server"></asp:DropDownList>
                <span class="help-block">Seleccione el tipo de comunicación.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="DDL_Destinations">
                Mercados</label>
            <div class="controls">
                <asp:ListBox ID="DDL_Destinations" ClientIDMode="Static" runat="server" SelectionMode="Multiple"></asp:ListBox>
                <span class="help-block">Seleccione el/los mercados sobre los que desee operar.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="DDL_Providers">
                Proveedores</label>
            <div class="controls">
                <asp:ListBox ID="DDL_Providers" runat="server" ClientIDMode="Static" SelectionMode="Multiple"></asp:ListBox>              
                <span class="help-block">Seleccione el/los proveedores sobre los que desee operar.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label">Disponibilidad</label>
        
            <div class="controls">
                <div class="radio">
                  <asp:RadioButtonList ID="RBL_Stock" runat="server" AutoPostBack="false">
                        <asp:ListItem Value="0" Text="Sólo productos con stock"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Todos los productos"></asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <span class="help-block">Seleccione si aplica sólo a productos con disponibilidad o a todos independientemente del stock.</span>
            </div>
        </div>



    <div class="form-actions">
        <asp:LinkButton ID="LNK_SaveServerTask" runat="server" CssClass="btn btn-primary" Text="Solicitar ejecución de tarea de servidor"
            ValidationGroup="New" OnClick="LNK_SaveServerTask_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>

    <script language="javascript" type="text/javascript">
        $('#DDL_Destinations').multiSelect({ selectableHeader: "<div class='custom-header'>Disponibles</div>",
            selectionHeader: "<div class='custom-header'>Seleccionados</div>"
        });
        $('#DDL_Providers').multiSelect({ selectableHeader: "<div class='custom-header'>Disponibles <br/><a href='#' id='select-all'><small>Seleccionar todos</small></a></div>",
            selectionHeader: "<div class='custom-header'>Seleccionados <br/><a href='#' id='deselect-all'><small>Deseleccionar todos</small></a></div>"
        });

        $('#select-all').click(function () {
            $('#DDL_Providers').multiSelect('select_all');
            return false;
        });
        $('#deselect-all').click(function () {
            $('#DDL_Providers').multiSelect('deselect_all');
            return false;
        });
    </script>
</asp:Content>
