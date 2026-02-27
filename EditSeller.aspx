<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="EditSeller.aspx.cs" Inherits="EditSeller" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            Mi cuenta <small>Configuración de vendedor</small></h1>
    </div>
    <div class="form-horizontal">
        <h2>Estado cuenta</h2>
        <div class="control-group">
            <label class="control-label">
                <asp:Label ID="LBL_Blocked" runat="server"></asp:Label>
            </label>
            <div class="controls">
                <asp:LinkButton ID="LNK_Blocking" runat="server" OnClick="LNK_Blocking_Click"></asp:LinkButton>
                <span class="help-block">Un vendedor bloqueado no se tendrá en cuenta en ninguno de los procesos del sistema</span>
            </div>
        </div>
        <h2>
            Datos generales</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerName">
                Nombre / Razón social</label>
            <div class="controls">
                <asp:TextBox ID="TXT_SellerName" CssClass="input-xlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RFV_SellerName" CssClass="text-error" runat="server"
                    ControlToValidate="TXT_SellerName" Display="Dynamic" Text="* Introduzca el nombre del proveedor"
                    ValidationGroup="New" ErrorMessage="* Introduzca el nombre del proveedor"></asp:RequiredFieldValidator>
                <span class="help-block">Dato para uso exclusivamente interno</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerCurrency">
                Código de moneda</label>
            <div class="controls">
                <asp:TextBox ID="TXT_SellerCurrency" runat="server" CssClass="input-mini" placeholder="Código de moneda"></asp:TextBox>
                <span class="help-block">Código de moneda segun ISO 4217. Ver <a target="_blank" href="http://es.wikipedia.org/wiki/ISO_4217">
                    http://es.wikipedia.org/wiki/ISO_4217</a></span>
            </div>
        </div>
        <h2>
            Servicio de pedidos</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerCurrency">
                Activar suscripcion</label>
            <div class="controls">
                <label class="checkbox">
                    <asp:CheckBox ID="CHK_IsOrderSubscriber" runat="server" />
                </label>
                <span class="help-block">Los pedidos se descargarán periodicamente de Amazon y aparecerán
                    en la seccion Mis Pedidos de cada mercado habilitado.</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerCurrency">
                Activar notificaciones</label>
            <div class="controls">
                <label class="checkbox">
                    <asp:CheckBox ID="CHK_NotifyOrdersToExternalSystem" runat="server" />
                </label>
                <span class="help-block">Los pedidos descargados se notificarán a un sistema externo (léase Navision) para que los incorpore.</span>
            </div>
        </div>
         <h2>
            Servicio de productos</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerCurrency">
                Activar notificaciones</label>
            <div class="controls">
                <label class="checkbox">
                    <asp:CheckBox ID="CHK_NotifyProductsToExternalSystem" runat="server" />
                </label>
                <span class="help-block">Los nuevos productos se notificaran a un sistema externo (léase Navision).</span>
            </div>
        </div>
        <h2>
            Servicio de código de seguimiento de pedidos</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerCurrency">
                Activar notificación tracking</label>
            <div class="controls">
                <label class="checkbox">
                    <asp:CheckBox ID="CHK_NotifyOrderTrackingToAmazon" runat="server" />
                </label>
                <span class="help-block">Los códigos de seguimiento de los pedidos serán notificados automaticamente a los mercados correspondientes</span>
            </div>
        </div>
        <h2>Gastos de embalaje</h2>
                <div class="control-group">
                    <label class="control-label">
                        Peso genérico embalaje</label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:TextBox ID="TXT_PackageWeight" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                ID="LBL_PackageWeightUnit" CssClass="add-on" runat="server"></asp:Label>
                        </div>
                        <span class="help-block">Peso genérico de embalaje de producto que se suma al peso del producto en caso de no existir el peso de envío, para calcular el coste de envío.</span>
                    </div>
                </div>
        <h2>Configuración proveedores con datos obsoletos</h2>
                <div class="control-group">
                    <label class="control-label">
                        Comportamiento de los proveedores:</label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:DropDownList ID="DDL_StoppedHowTo" runat="server"></asp:DropDownList>
                        </div>
                        <span class="help-block">Como se comportan los proveedores que dejan de recibir los ficheros de producto NADA, SOLO NOTIFICACION, o DETENCION Y BLOQUEO.</span>
                    </div>
                </div>
        <h2>Configuración SP_API</h2>
        <div class="alert">
        <button type="button" class="close" data-dismiss="alert">&times;</button>
        <strong>Atención!</strong> Esta información es crucial para el correcto funcionamiento del sistema. No modifique esta información si no tiene la certeza de que debe hacerlo.
        </div>
       <div class="control-group">
            <label class="control-label" for="TXT_Token">
                Token</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Token" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Refresh token</span>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_ClientId">
                Client Id</label>
            <div class="controls">
                <asp:TextBox ID="TXT_ClientId" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Client Id (Rotacion credenciales -> Client)</span>
            </div>
        </div>
       <div class="control-group">
            <label class="control-label" for="TXT_ClientSecret">
                Client Secret</label>
            <div class="controls">
                <asp:TextBox ID="TXT_ClientSecret" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Client Secret (Rotacion credenciales -> Secret, es el dato que se ve afectado por las rotaciones)</span>
            </div>
        </div>
       <div class="control-group">
            <label class="control-label" for="TXT_AccessKey">
                Access Key</label>
            <div class="controls">
                <asp:TextBox ID="TXT_AccessKey" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Access Key</span>
            </div>
        </div>
      <div class="control-group">
            <label class="control-label" for="TXT_SecretKey">
                Secret Key</label>
            <div class="controls">
                <asp:TextBox ID="TXT_SecretKey" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Secret Key</span>
            </div>
        </div>
      <div class="control-group">
            <label class="control-label" for="TXT_Role">
                Role</label>
            <div class="controls">
                <asp:TextBox ID="TXT_Role" CssClass="input-xxlarge" runat="server" placeholder="Nombre"></asp:TextBox>
                <span class="help-block">Role:ARN</span>
            </div>
        </div>
    </div>
    <div class="form-actions">
        <asp:LinkButton ID="LNK_SaveSeller" runat="server" CssClass="btn btn-primary" Text="Guardar"
            ValidationGroup="New" OnClick="LNK_SaveSeller_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
    <asp:HiddenField ID="HDN_Id" runat="server" />
</asp:Content>
