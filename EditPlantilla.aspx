<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master" AutoEventWireup="true" CodeFile="EditPlantilla.aspx.cs" Inherits="EditPlantilla" %>


<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
<div class="page-header">
        <h1>
            Mis Plantillas <small>Nueva plantilla de envio</small></h1>
    </div>
    <div class="form-horizontal">
                <p><span class="more_info">Los campos con (*) son obligatorios</span></p>
        <h2>
            Datos generales</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerName">
                Nombre (*) </label>
            <div class="controls">
                <asp:TextBox ID="TXT_PlantillaNombre" CssClass="input-xlarge" placeholder="Nombre" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RFV_PlantillaNombre" runat="server" CssClass="text-error" ControlToValidate="TXT_PlantillaNombre" Display="Dynamic" Text="* Introduzca el nombre de la plantilla de envio" ValidationGroup="New" ErrorMessage="* Introduzca el nombre de la plantilla de envio"></asp:RequiredFieldValidator>
            </div>
        </div>

        <h2>Envio nacional</h2>

        <div class="control-group">
            <label class="control-label">Peninsula</label>
        
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxShippingEspania" runat="server"  CssClass="input-mini"/><span
                        class="add-on">EUR</span>
                </div>
                <span class="help-block">Precio por pedido</span>
            </div>
           <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxTransitoEspania" runat="server"  CssClass="input-large"/><span
                        class="add-on">Dias (*)</span>
                </div>
                    <asp:RequiredFieldValidator ID="FRV_TransitoEspania" runat="server" CssClass="text-error" ControlToValidate="TextBoxTransitoEspania" Display="Dynamic" Text="* Introduzca el tiempo de transito a peninsula" ValidationGroup="New" ErrorMessage="* Introduzca el tiempo de transito a peninsula"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="REV_TransitoEspanai" runat="server" ControlToValidate="TextBoxTransitoEspania"
                        ErrorMessage=" * Utilizar formato 'digito-digito' por ej: 3-5" CssClass="text-error"
                        Display="Dynamic" ValidationGroup="New" ValidationExpression="^([1-9])-([1-9])$"></asp:RegularExpressionValidator>
                <span class="help-block">Tiempo en transito, utilizar formato "digito-digito" no incluye el tiempo de preparacion</span>
            </div>
            </div>
            <div class="control-group">
            <label class="control-label">Baleares</label>
        
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxshippingBaleares" runat="server"  CssClass="input-mini"/><span
                        class="add-on">EUR</span>
                </div>
                <span class="help-block">Precio por pedido</span>
            </div>
           <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxTransitoBaleares" runat="server"  CssClass="input-large"/><span
                        class="add-on">Dias</span>
                </div>
                <span class="help-block">Tiempo en transito, utilizar formato "digito-digito", no incluye el tiempo de preparacion</span>
            </div>
            </div>
            <div class="control-group">
            <label class="control-label">Canarias</label>
        
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxShippingCanarias" runat="server"  CssClass="input-mini"/><span
                        class="add-on">EUR</span>
                </div>
                <span class="help-block">Precio por pedido</span>
            </div>
           <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxtransitoCanarias" runat="server"  CssClass="input-large"/><span
                        class="add-on">Dias</span>
                </div>
                <span class="help-block">Tiempo en transito, utilizar formato "digito-digito", no incluye el tiempo de preparacion</span>
            </div>
        </div>

        <h2>Envio Internacional</h2>

        <div class="control-group">
            <label class="control-label">Resto del mundo</label>
        
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxShippingInternacional" runat="server"  CssClass="input-mini"/><span
                        class="add-on">EUR</span>
                </div>
                <span class="help-block">Precio por pedido</span>
            </div>
           <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxTransitoInternacional" runat="server"  CssClass="input-large"/><span
                        class="add-on">Dias (*)</span>
                </div>
                <span class="help-block">Tiempo en transito, utilizar formato "digito-digito", no incluye el tiempo de preparacion</span>
            </div>
        </div>

        <h2>Tiempo de preparación</h2>

        <div class="control-group">
            <label class="control-label">Coste de preparación</label>
        
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TextBoxHorasPreparacion" runat="server"  CssClass="input-mini"/><span
                        class="add-on">HORAS</span>
                </div>
                <span class="help-block">Número de horas de prepracion de pedido</span>
            </div>
        </div>

  
    </div>

    <div class="form-actions">
        <asp:LinkButton ID="LNK_SavePlantilla" runat="server" CssClass="btn btn-primary" Text="Guardar"
            CausesValidation="true" ValidationGroup="New" OnClick="LNK_SavePlantilla_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
        <asp:HiddenField ID="HDN_Id" runat="server" />

    </asp:Content>