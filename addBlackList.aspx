<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="addBlackList.aspx.cs" Inherits="addBlackList" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Agregar a Lista Negra</h1>
        <span class="help-block">
            El proceso puede ser costoso en tiempo, se encarga de:<br />
            -Añadir el registro a la tabla listaNegra <br />
            -Borrar el stock y generar feeds en caso de que en alguno de los mercados stock>0<br />
            -Borrar los datos históricos de acargas anteriores<br />
            </span>
    </div>
    <div class="form-horizontal">
        <h2>Datos producto a añadir</h2>
<%--        <div class="control-group">
            <label class="control-label">
            <asp:Label ID="LBL_Blocked" runat="server"></asp:Label>
            </label>
            <div class="controls">
                <asp:LinkButton ID="LNK_Blocking" runat="server" OnClick="LNK_Blocking_Click"></asp:LinkButton>
                <span class="help-block">Un vendedor bloqueado no se tendrá en cuenta en ninguno de los procesos del sistema</span>
            </div>
        </div>--%>
        <div class="control-group">
            <label class="control-label" for="TXT_ISBN">
            ISBN</label>
            <div class="controls">
                <asp:TextBox ID="TXT_ISBN" CssClass="input-xlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RFV_SellerName" CssClass="text-error" runat="server"
                    ControlToValidate="TXT_ISBN" Display="Dynamic" Text="* Introduzca el ISBN del producto"
                    ValidationGroup="New" ErrorMessage="* Introduzca el ISBN del producto"></asp:RequiredFieldValidator>
                <span class="help-block">Isbn de producto a bloquear</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_Titulo">
            Titulo</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Titulo" runat="server" CssClass="input-xlarge" placeholder="Titulo"></asp:TextBox>
                <span class="help-block">Nombre del producto </span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_Proveedor">
            Proveedor</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Proveedor" runat="server" CssClass="input-xlarge" placeholder="Proveedor"></asp:TextBox>
                <span class="help-block">Proveedor del producto </span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_Estado">
            Estado</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Estado" runat="server" CssClass="input-xlarge" placeholder="Estado"></asp:TextBox>
                <span class="help-block">Estado del producto </span>
            </div>
        </div>
       <div class="control-group">
            <label class="control-label" for="TXT_Mercado">
            Mercado</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Mercado" runat="server" CssClass="input-xlarge" placeholder="Mercado"></asp:TextBox>
                <span class="help-block">Mercado</span>
            </div>
        </div>

    </div>
    <div class="form-actions">
        <asp:LinkButton ID="LNK_AddBlackList" runat="server" CssClass="btn btn-primary" Text="Guardar"
            ValidationGroup="New" OnClick="LNK_AddBlackListr_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
    </asp:Content>
