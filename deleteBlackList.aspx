<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="deleteBlackList.aspx.cs" Inherits="deleteBlackList" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Borrar Lista Negra</h1>
    </div>
    <div class="form-horizontal">
        <h2>Existen 2 opciones de borrado</h2>
       <h5>1- De forma individual, agregue un isbn. </h5>
       <h5>2- A través de un csv de una sola columna sin titulo que contenga los isbn a borrar</h5>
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
 <%--               <asp:RequiredFieldValidator ID="RFV_SellerName" CssClass="text-error" runat="server"
                    ControlToValidate="TXT_ISBN" Display="Dynamic" Text="* Introduzca el ISBN del producto"
                    ValidationGroup="New" ErrorMessage="* Introduzca el ISBN del producto"></asp:RequiredFieldValidator>--%>
                <span class="help-block">Isbn de producto a eliminar de la lista negra</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label">Seleccionar fichero</label>
        
            <div class="controls">
                <asp:FileUpload id="file_upload" type="file" name="file_upload" runat="server" />
                <span class="help-block">Busque y seleccione en su equipo el fichero que contenga los isbn a borrar.</span>
            </div>
        </div>

    </div>
    <div class="form-actions">
        <asp:LinkButton ID="LNK_DeleteBlackList" runat="server" CssClass="btn btn-primary" Text="Borrar"
            OnClick="LNK_DeleteBlackListr_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
    </asp:Content>
