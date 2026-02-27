<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="NewProvider.aspx.cs" Inherits="NewProvider" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
<div class="page-header">
        <h1>
            Mis proveedores <small>Nuevo proveedor</small></h1>
    </div>
    <div class="form-horizontal">
        <h2>
            Datos generales</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerName">
                Nombre / Razón social</label>
            <div class="controls">
                <asp:TextBox ID="TXT_ProviderName" CssClass="input-xlarge" placeholder="Nombre/Razón social proveedor" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RFV_ProviderName" runat="server" CssClass="text-error" ControlToValidate="TXT_ProviderName" Display="Dynamic" Text="* Introduzca el nombre del proveedor" ValidationGroup="New" ErrorMessage="* Introduzca el nombre del proveedor"></asp:RequiredFieldValidator>
            </div>
        </div>
        <div class="control-group">
            <label class="control-label" for="TXT_SellerName">
                Nif / Cif</label>
            <div class="controls">
                <asp:TextBox ID="TXT_ProviderCIF" CssClass="input-medium" placeholder="Nif / Cif proveedor" runat="server"></asp:TextBox>
            </div>
        </div>

        <h2>Situación de proveedor</h2>

        <div class="control-group">
            <label class="control-label">¿Debe el proveedor trabajar con su vendedor?</label>
        
            <div class="controls">
                <div class="radio">
                  <asp:RadioButtonList ID="RBL_Blocked" runat="server" AutoPostBack="true">
                        <asp:ListItem Value="0" Text="Inactivo"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Activo"></asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <span class="help-block">Un proveedor inactivo no se tendra en cuenta en las cargas de productos.</span>
            </div>
        </div>


        <h2>Depósito</h2>
        <p>Marque la casilla de a continuación si disponemos de libros en depósito de este proveedor.</p>
        <div class="control-group">
            <label class="control-label" for="CHK_IsDeposit">
                </label>
            <div class="controls">
                <div class="input-append">
                    <asp:CheckBox ID="CHK_IsDeposit" runat="server" />
                </div>
                <span class="help-block">Un proveedor marcado con Depósito tendrá prioridad a la hora de colocarse como proveedor principal de un producto aun disponiendo de menor margen comercial o stock.</span>

            </div>
        </div>

        <h2>
            Tiempo de preparación de envío</h2>
        <p></p>
        <div class="control-group">
            <label class="control-label" for="TXT_FullfilmentLatency">
                Días de preparación</label>
            <div class="controls">
                    <asp:TextBox ID="TXT_FullfilmentLatency" runat="server" CssClass="input-mini"></asp:TextBox>
                    <asp:RangeValidator ID="RGV_FulfillmentLatency" runat="server" CssClass="text-error" ControlToValidate="TXT_FullfilmentLatency" Type="Integer" MinimumValue="1" MaximumValue="30" Display="Dynamic" Text="* Introduzca un valor entre 1 y 30" ValidationGroup="New"></asp:RangeValidator>
                    <asp:RequiredFieldValidator ID="RFV_FulfillmentLatency" runat="server" CssClass="text-error" ControlToValidate="TXT_FullfilmentLatency" Display="Dynamic" Text="* Introduzca los dias de preparación de pedido" ValidationGroup="New" ErrorMessage="* Introduzca los dias de preparación de pedido"></asp:RequiredFieldValidator>

                <span class="help-block">Valores enteros entre 1 - 30.</span>
            </div>
        </div>
        <h2>
            Comisiones</h2>
        <div class="control-group">
            <label class="control-label" for="TXT_Commission">
                Comision de proveedor</label>
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TXT_Commission" runat="server" CssClass="input-mini"></asp:TextBox><span
                        class="add-on">%</span>
                </div>
                <span class="help-block">Comisión aplicable a todos los productos del proveedor. Para comisiones acumulativas p.ej 2% + 15% utilizar la formula: (1,02 * 1,15) / 100 = 17,30 % </span>

            </div>
        </div>

        <h2>Configuración de cargas de datos</h2>

        <div class="control-group">
            <label class="control-label">Tipo de carga</label>
        
            <div class="controls">
                <div class="radio">
                  <asp:RadioButtonList ID="RBL_ProductLoadType" runat="server" AutoPostBack="true">
                        <asp:ListItem Selected="True" Value="0" Text="Procesar la informacion del fichero sobrescribiendo los productos existentes"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Resetear el stock de el/los proveedores del fichero y procesar la informacion del fichero sobrescribiendo los productos existentes"></asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <span class="help-block">Seleccionar el tipo de carga para indicar el tipo de procesamiento que debe realizarse en base al fichero seleccionado.</span>
            </div>
        </div>

        <div class="control-group">
            <label class="control-label" for="TXT_DefaultLowPriceLimitPercent">% Margen por defecto
                </label>
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TXT_DefaultLowPriceLimitPercent" runat="server"  CssClass="input-mini"/><span
                        class="add-on">%</span>
                </div>
                <span class="help-block">Indica un valor por defecto para el % de margen comercial cuando no esta presente en los ficheros de carga de datos.</span>

            </div>
        </div>

        <div class="control-group">
            <label class="control-label" for="TXT_DefaultQuantity">Cantidad (ud.) por defecto
                </label>
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TXT_DefaultQuantity" runat="server"  CssClass="input-mini"/><span
                        class="add-on">unidades</span>
                </div>
                <span class="help-block">Indica un valor por defecto de disponibilidad cuando no esta presente en los ficheros de carga de datos.</span>

            </div>
        </div>

        <div class="control-group">
            <label class="control-label" for="TXT_MinimumQuantity">Stock mínimo
                </label>
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TXT_MinimumQuantity" runat="server"  CssClass="input-mini"/><span
                        class="add-on">unidades</span>
                </div>
                <span class="help-block">Indica un valor mínimo de cantidad; por debajo de este valor se considerará que el producto no esta disponible.</span>

            </div>
        </div>

        <div class="control-group">
            <label class="control-label" for="TXT_MinimumPrice">Precio mínimo
                </label>
            <div class="controls">
                <div class="input-append">
                    <asp:TextBox ID="TXT_MinimumPrice" runat="server" CssClass="input-mini" />
                    <span
                        class="add-on">EUR</span>
                </div>
                <span class="help-block">Indica un valor mínimo de precio; por debajo de este valor se considerará que el producto no debe acceder al sistema.</span>

            </div>
        </div>
    </div>

    <div class="form-actions">
        <asp:LinkButton ID="LNK_SaveProvider" runat="server" CssClass="btn btn-primary" Text="Guardar"
            ValidationGroup="New" OnClick="LNK_SaveProvider_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div>
</asp:Content>
