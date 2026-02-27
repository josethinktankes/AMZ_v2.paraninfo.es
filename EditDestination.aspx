<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DestinationsLayout.master"
    AutoEventWireup="true" CodeFile="EditDestination.aspx.cs" Inherits="EditDestination" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="bootstrap/js/pending/bootstrap-tab.js" type="text/javascript"></script>
    <script src="bootstrap/js/pending/bootstrap-alert.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="page-header">
        <h1>
            <asp:Literal ID="LIT_DestinationName" runat="server"></asp:Literal>
            <small>Configuración del mercado</small></h1>
    </div>
    <div class="form-horizontal">
        <h2>
            Estado mercado</h2>
        <div class="control-group">
            <label class="control-label">
                <asp:Label ID="LBL_Blocked" runat="server"></asp:Label>
            </label>
            <div class="controls">
                <asp:LinkButton ID="LNK_Blocking" runat="server" OnClick="LNK_Blocking_Click"></asp:LinkButton>
                <span class="help-block">Un mercado bloqueado no se tendrá en cuenta en ninguno de los
                    procesos del sistema</span>
            </div>
        </div>
    </div>
    <ul class="nav nav-tabs" id="myTab">
        <li><a href="#price" data-toogle="tab">Estrategias de precio</a> </li>
        <li><a href="#seller" data-toogle="tab">Configuración Amazon</a></li>
        <li><a href="#amtu" data-toogle="tab">Configuración AMTU (deprecated)</a></li>
        <li><a href="#latency" data-toogle="tab">Configuración entregas</a></li>
        <li><a href="#spApi" data-toogle="tab">Configuración SP_API</a></li>
    </ul>
    <div class="tab-content" id="tabs">
        <div class="tab-pane" id="price">
            <div class="form-horizontal">
                <h2>Repricing</h2>
                <div class="control-group">
                    <label class="control-label">
                        Impuestos (IVA)
                    </label>
                    <div class="controls">
                        
                            <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyTax" runat="server" AutoPostBack="True" OnCheckedChanged="CHK_ApplyTax_CheckedChanged" />
                                ¿Aplicar impuestos?
                            </label>
                            <span class="help-block">Activando esta opción se incluirá en el precio el % impuestos
                                detallado en cada producto</span>
                           <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyCategoryTax" runat="server" Enabled="false" />
                                ¿Aplicar impuestos por categoria-pais? (solo se puede utilizar si esta activa la opcion de aplicar impuestos)
                            </label>
                            <span class="help-block">Activando esta opción se incluirá en el precio el % impuestos configurados para cada pais en funcion de la categoria del producto, si no existe esa configuracion se utiliza el IVA habitual del producto</span>
                        
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Margen comercial fijo
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_DefaultLowPriceLimitPercent" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyDefaultLowPriceLimitPercent" runat="server" />
                                    ¿Aplicar margen comercial por defecto?
                                </label>
                                <span class="help-block">Activando esta opción se aplicará el mismo margen comercial
                                    a todos los productos independientemente de su valor individual asignado en la carga</span>
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Comisión Amazon por pedido
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_AmazonCommission" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyAmazonCommission" runat="server" />
                                    ¿Aplicar comisión por pedido Amazon?
                                </label>
                                <span class="help-block">Comisión porcentual por pedido</span>
                        </div>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Comisión Amazon por item
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_VariableClosingFee" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                        ID="LBL_VariableClosingFeeCurrency" CssClass="add-on" runat="server"></asp:Label>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyVariableClosingFee" runat="server" />
                                    ¿Aplicar comisión por producto de Amazon?
                                </label>
                                <span class="help-block">Comisión fija por producto de un pedido</span>
                        </div>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Comisión Amazon por servicios digitales
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_AmazonDigitalServicePayment" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                        ID="LBL_AmazonDigitalServicePayment" CssClass="add-on" runat="server"></asp:Label>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyAmazonDigitalServicePayment" runat="server" />
                                    ¿Aplicar comisión por servicios digitales de Amazon?
                                </label>
                                <span class="help-block">Comisión de servicios digitales</span>
                        </div>
                    </div>
                </div>                <div class="control-group">
                    <label class="control-label">
                        Retribución envío Amazon
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_AmazonTransportPayment" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                        ID="LBL_AmazonTransportPaymentCurrency" CssClass="add-on" runat="server"></asp:Label>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyAmazonTransportPayment" runat="server" />
                                    ¿Aplicar retribución por envío de Amazon?
                                </label>
                                <%--<span class="help-block">Activando esta opción se restará el valor del precio venta
                                    de los productos</span>--%>
                                <span class="help-block">Importe fijo de envío marcado desde Amazon</span>
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Tramo de bajada de precio
                    </label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:TextBox ID="TXT_RepricingStretch" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                ID="LBL_RepricingStretchCurrency" CssClass="add-on" runat="server"></asp:Label>
                        </div>
                        <span class="help-block">Para un producto con competidores y un precio mejor que el del mejor competidor, indica cuanto
                            debemos bajar el precio respecto al de ese competidor. De esta forma obtenemos hasta donde podemos subir nuestro precio</span>
                    </div>
                </div>

                
                
                <h2>Políticas de repricing excepcionales</h2>
                
                <div class="control-group">
                    <label class="control-label">
                        &nbsp;
                    </label>
                    <div class="controls">
                        Permitir utilizar 
                            <div class="input-append">
                                <asp:TextBox ID="TXT_ExceptionalDiscountAmount" runat="server" CssClass="input-mini"></asp:TextBox>
                                <asp:Label ID="LBL_ExceptionalDiscountAmountCurrency" CssClass="add-on" runat="server">USD</asp:Label> 
                            </div>
                        de descuento en el cálculo de precio suelo para productos sin ventas en los últimos <asp:TextBox runat="server" ID="TXT_ExceptionalDaysWithoutSales" CssClass="input-mini"></asp:TextBox> días.
                        <br/><br/>
                        <label class="checkbox">
                            <asp:CheckBox ID="CHK_ApplyExceptionalRepricingPolicies" runat="server" />
                            ¿Aplicar politicas excepcionales?
                        </label>
                        <span class="help-block">Activando esta opción se modificará la manera de calcular el precio suelo de un producto descontando el importe introducido a productos sin ventas en los días introducidos.</span>
                        <br/><br/>
                        <label class="checkbox">
                            <asp:CheckBox ID="CHK_ApplyAjustOtherOffers" runat="server" />
                            ¿Ajustar precio al mínimo de las ofertas de competidores?
                        </label>
                        Importe descuento a aplicar respecto a la mejor oferta encontrada:
                        <div class="input-append">
                            <asp:TextBox ID="TXT_ApplyAjustOtherOffersAmount" runat="server" CssClass="input-mini"></asp:TextBox>
                            <asp:Label ID="LBL_ApplyAjustOtherOffersAmountCurrency" CssClass="add-on" runat="server">USD</asp:Label> 
                        </div>
 
                        <span class="help-block">Activando esta opción se modificará la manera de calcular el precio, Si tenemos el precio (+envío) por debajo de la competencia, se subirá hasta igualar a la competencia.</span>
                    </div>
                </div>
                
                <h2>Beneficio</h2>
                <div class="control-group">
                    <label class="control-label">
                        % Beneficio objetivo
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_ProfitTarget" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyProfitTarget" runat="server" AutoPostBack="True" OnCheckedChanged="CHK_ApplyProfitTarget_CheckedChanged" />
                                    ¿Aplicar reserva de % de beneficio como objetivo?
                                </label>
                                <span class="help-block">% de beneficio mínimo que debe cumplir el mercado ante cualquier venta de producto</span>
                        </div>
                    </div>
                </div>
                <asp:Panel ID="PNL_ProfitTargetNoOtherOffers" runat="server">
                <div class="control-group">
                    <label class="control-label">
                        % Beneficio objetivo sin competidores
                    </label>
                    <div class="controls">
                            <label >
                                Al aplicar reserva de % de beneficio como objetivo, se permite configurar un % objetivo adicional más optimista para el caso de no tener competencia 
                            </label>
                        
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_ProfitTargetNoOtherOffers" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                    <asp:CheckBox ID="CHK_ApplyProfitTargetNoOtherOffers" runat="server" />
                                    ¿Aplicar reserva de % de beneficio adicional como objetivo?
                                </label>
                                <span class="help-block">% de beneficio mínimo que debe cumplir el mercado ante cualquier venta de producto, si no existen ofertas disponnibles de otros competidores</span>
                        </div>
                    </div>
                </div>
                </asp:Panel>
                <h2>Gastos de envío</h2>

                <div class="control-group">
                    <label class="control-label">
                        Gastos de envio
                    </label>
                    <div class="controls">
                        <label class="checkbox">
                            <asp:CheckBox ID="CHK_ApplyShippingPrice" runat="server" />
                            ¿Aplicar coste de envío?
                        </label>
                        <span class="help-block">Activando esta opción se incluirán gastos de envio en el coste final del producto.</span>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Gastos de envio por defecto
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_ShippingPrice" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                        ID="LBL_ShippingPriceCurrency" CssClass="add-on" runat="server"></asp:Label>
                                </div>
                                
                                <span class="help-block">El importe <strong>SIN IVA</strong> introducido se utilizará como coste de envio <strong>sólo</strong> para aquellos productos sin informacion de peso.</span>
                                
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        % Impuestos gastos de envio
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_DefaultShippingTax" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyShippingTax" runat="server" />
                                    ¿Aplicar impuestos sobre el coste de envío?
                                </label>
                                <span class="help-block">% impuestos (IVA) a utilizar sobre los gastos de envio cuando éstos apliquen sobre el mercado en curso</span>
                                
                        </div>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        % Impuestos retribución envio Amazon
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_RetribucionShippingTax" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyRetribucionShippingTax" runat="server" />
                                    ¿Aplicar impuestos sobre retribucion envio Amazon?
                                </label>
                                <span class="help-block">% impuestos (IVA) a utilizar sobre la retribucion de envio Amazon cuando éstos apliquen sobre el mercado en curso</span>
                                
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Gastos de envio adicional
                    </label>

                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_AditionalShippingPrice" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">EUR</span>
                                </div>
                                    Importe por debajo del cual aplica el coste de envio adicional 
                            <div class="input-append">
                                <asp:TextBox ID="TXT_MaxImportAditionalShippingPrice" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">EUR</span>
                                </div>
                                 &nbsp;
                                <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyAditionalShippingPrice" runat="server" />
                                    ¿Aplicar importe adicional?
                                </label>

                                <span class="help-block">El gasto de envio adicional solo aplica si el precio está por debajo del importe indicado y el check esta activado</span>
                                
                        </div>
                    </div>
                </div>

                <h2>Gastos de embalaje</h2>

                <div class="control-group">
                    <label class="control-label">
                        Gastos de embalaje
                    </label>
                    <div class="controls">
                        <label class="checkbox">
                            <asp:CheckBox ID="CHK_ApplyPackingCost" runat="server" />
                            ¿Aplicar coste de embalaje?
                        </label>
                        <span class="help-block">Activando esta opción se incluirán gastos de embalaje en el coste final del producto.</span>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Importe genérico de embalaje
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_PackingCost" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                        ID="LBL_PackingCostCurrency" CssClass="add-on" runat="server"></asp:Label>
                                </div>
                                
                                <span class="help-block">El importe <strong>SIN IVA</strong> introducido se utilizará como coste de embalaje.</span>
                                
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        % Impuestos gastos de embalaje
                    </label>
                    <div class="controls">
                        <div class="form-inline">
                                <div class="input-append">
                                    <asp:TextBox ID="TXT_PackingCostTax" runat="server" CssClass="input-mini"></asp:TextBox><span
                                        class="add-on">%</span>
                                </div>
                                &nbsp;
                                <label class="checkbox">
                                <asp:CheckBox ID="CHK_ApplyPackingCostTax" runat="server" />
                                    ¿Aplicar impuestos sobre el coste de embalaje?
                                </label>
                                <span class="help-block">% impuestos (IVA) a utilizar sobre los gastos de envio cuando éstos apliquen sobre el mercado en curso</span>
                                
                        </div>
                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label">
                        Peso genérico embalaje</label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:TextBox ID="TXT_PackageWeight" runat="server" CssClass="input-mini" Enabled="false"></asp:TextBox><asp:Label
                                ID="LBL_PackageWeightUnit" CssClass="add-on" runat="server"></asp:Label>
                        </div>
<%--                        <span class="help-block">Peso genérico de embalaje de producto que se suma al peso del producto para calcular el coste de envío.</span>--%>
                        <span class="help-block">Este dato es común a todos los mercados y se configura desde
                            la configuración del vendedor</span>
                    </div>
                </div>

                <h2>Moneda</h2>
                
                <div class="control-group">
                    <label class="control-label">
                        Código de moneda original
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_Currency" runat="server" CssClass="input-mini" Enabled="false"></asp:TextBox>
                        <span class="help-block">Este dato es común a todos los mercados y se configura desde
                            la configuración del vendedor</span>
                    </div>
                </div>
                
                
                <div class="control-group">
                    <label class="control-label">
                        Conversión de moneda
                    </label>
                    <div class="controls">
                        <div class="input-append input-prepend">
                            <asp:Label ID="LBL_ExchangeRatioSellerCurrency" CssClass="add-on" runat="server"></asp:Label><asp:TextBox
                                ID="TXT_ExchangeRatio" runat="server" CssClass="input-mini"></asp:TextBox><asp:Label
                                    ID="LBL_ExchangeRatioDestinationCurrency" CssClass="add-on" runat="server"></asp:Label>
                        </div>
                        <span class="help-block">Ratio de conversión obtenido del webservice de conversion de
                            moneda de Google.</span>
                    </div>
                </div>
                

               <h2>Configuración de cargas de datos</h2>

                 <div class="control-group">
                    <label class="control-label" for="TXT_MinimumWeight">Peso mínimo
                        </label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:TextBox ID="TXT_MinimumWeight" runat="server"  CssClass="input-mini"/><span
                                class="add-on">KG</span>
                        </div>
                        <span class="help-block">Indica un valor mínimo de peso permitido; por debajo de este valor se considerará que el producto no esta disponible.</span>

                    </div>
                </div>

                <div class="control-group">
                    <label class="control-label" for="TXT_MaximumWeight">Peso máximo
                        </label>
                    <div class="controls">
                        <div class="input-append">
                            <asp:TextBox ID="TXT_MaximumWeight" runat="server" CssClass="input-mini" />
                            <span
                                class="add-on">KG</span>
                        </div>
                        <span class="help-block">Indica un valor maximo de peso permitido; por encima de este valor se considerará que el producto no esta disponible.</span>

                    </div>
                </div>

            </div>
        </div>
        <div class="tab-pane" id="seller">
            <div class="alert">
                <button type="button" class="close" data-dismiss="alert">&times;</button>
                <strong>Atención!</strong> Esta información es crucial para el correcto funcionamiento del sistema. No modifique esta información si no tiene la certeza de que debe hacerlo.
            </div>

            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Código de moneda mercado
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_DestinationCurrency" runat="server" CssClass="input-mini" disabled></asp:TextBox>
                        <span class="help-block">Código de moneda en la que vende el mercado</span>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Pais de implantación
                    </label>
                    <div class="controls">
                        <asp:DropDownList ID="DDL_Countries" runat="server">
                        </asp:DropDownList>
                        <span class="help-block">Indica el pais del mercado y junto con el dato peso del productos
                            se utiliza para el calculo en linea de los costes de envío</span>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MWS Amazon Access Id
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MWSAccessId" runat="server"  CssClass="input-xlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MWS Amazon Secret Key
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MWSSecretKey" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MWS Amazon Merchant Id
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MerchantId" runat="server" CssClass="input-xlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MWS Amazon MarketPlace Id
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MarketPlaceId" runat="server" CssClass="input-xlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MW Product Service Url
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MWProductServiceUrl" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MW Order Service Url
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MWOrderServiceUrl" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        MW Feed Service Url
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TXT_MWServicesUrl" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                       Url SQS
                    </label>
                    <div class="controls">
                        <asp:TextBox ID="TextBoxSqsUrl" runat="server" CssClass="input-xxlarge" ></asp:TextBox>
                        <span class="help-block">Url de la cola SQS encargada de gestionar notificaciones</span>
                    </div>
                </div>

            </div>
        </div>
        <div class="tab-pane" id="amtu">
                <div class="alert">
                    <button type="button" class="close" data-dismiss="alert">&times;</button>
                    <strong>Atención!</strong> Esta información es crucial para el correcto funcionamiento del sistema. No modifique esta información si no tiene la certeza de que debe hacerlo.
                </div>
            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Ruta feeds pendientes de envio</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_AMTUOutgoing" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                        <span class="help-block">Ruta donde se almacenan los ficheros pendientes de envío a Amazon.</span>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Ruta feeds enviados</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_AMTUSent" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                        <span class="help-block">Ruta donde se almacenan los ficheros ya enviados a Amazon.</span>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Ruta feeds respuesta Amazon</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_AMTUProcessed" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                        <span class="help-block">Ruta donde se almacenan las respuestas de Amazon.</span>
                    </div>
                </div>
                
            </div>
        </div>
        <div class="tab-pane" id="latency">
                <div class="alert">
                    <button type="button" class="close" data-dismiss="alert">&times;</button>
                       <p>Introduce los dias de preparación de pedido adicional para el mercado y que se sumará al tiempo configurado para cada proveedor.</p>
                </div>
        <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Tiempo adicional de preparación de envío</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_FullfilmentLatency" runat="server" CssClass="input-mini" placeholder="Nº días"></asp:TextBox>
                        <asp:RangeValidator ID="RGV_FulfillmentLatency" runat="server" CssClass="text-error" ControlToValidate="TXT_FullfilmentLatency" Type="Integer" MinimumValue="0" MaximumValue="30" Display="Dynamic" Text="* Introduzca un valor entre 0 y 30" ValidationGroup="Edit"></asp:RangeValidator>
                            <asp:RequiredFieldValidator ID="RFV_FullfilmentLatency" runat="server" CssClass="text-error" ControlToValidate="TXT_FullfilmentLatency" Display="Dynamic" Text="* Introduce los dias de preparación de pedido adicional para el mercado y que se sumará al tiempo configurado para cada proveedor" ValidationGroup="Edit"></asp:RequiredFieldValidator>
                        <span class="help-block">Valores enteros entre 0 - 30.</span>
                    </div>
                </div>
            </div>
        </div>
        <div class="tab-pane" id="spApi">
                <div class="alert">
                    <button type="button" class="close" data-dismiss="alert">&times;</button>
                    <strong>Atención!</strong> Esta información es crucial para el correcto funcionamiento del sistema. No modifique esta información si no tiene la certeza de que debe hacerlo.
                </div>
            <div class="form-horizontal">
                <div class="control-group">
                    <label class="control-label">
                        Ruta feeds enviados</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_Ficheros" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                        <span class="help-block">Ruta donde se almacenan los ficheros enviados a Amazon.</span>
                    </div>
                </div>
                <div class="control-group">
                    <label class="control-label">
                        Ruta feeds respuesta Amazon</label>
                    <div class="controls">
                            <asp:TextBox ID="TXT_Respuesta" runat="server" CssClass="input-xxlarge"></asp:TextBox>
                        <span class="help-block">Ruta donde se almacenan las respuestas de Amazon.</span>
                    </div>
                </div>
                
            </div>
        </div>
    </div>
    <div class="form-actions"> 
        <asp:LinkButton ID="LNK_SaveDestination" runat="server" CssClass="btn btn-primary" Text="Guardar" ValidationGroup="New" OnClick="LNK_SaveDestination_Click"></asp:LinkButton>
        <asp:HyperLink ID="HPL_Cancel" runat="server" CssClass="btn" Text="Volver" ValidationGroup="Cancel"></asp:HyperLink>
    </div> 
    <asp:HiddenField ID="HDN_Id" runat="server" /> 
    
    <script type="text/javascript">
        $(document).ready(function () 
        {
            $('#myTab a').click(function (e) 
            { 
                e.preventDefault();
                $(this).tab('show'); 
            })

            // Se activa el tab por defecto 
            $('#myTab a[href="#price"]').tab('show');
            
            $('a[data-toggle="tab"]').on('shown', function (e) 
            { 
                e.target // activated tab 
                e.relatedTarget // previous tab 
            }) 
        }); 
    </script>
</asp:Content>
