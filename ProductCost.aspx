<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="ProductCost.aspx.cs" Inherits="ProductCost" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
    <link href="Styles/grid.css" rel="stylesheet" />
    <style>
        .resume-block {
            color: #595959;
            font-size: 12px;
            position: relative;
            top: -20px;
        }

        .ok {
            color: green;
        }

        .ko {
            color: red;
        }
    </style>

    <script src="Scripts/jquery/jquery.tablesorter.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>Detalle rango de precios</h1>
        <h2>
            <asp:Literal ID="LIT_Product" runat="server"></asp:Literal>
                        <br />
            <asp:Label ID="LBL_ListaNegra" runat="server"></asp:Label>
            <asp:Label ID="LBL_Incompleto" runat="server"></asp:Label>
            <asp:Label ID="LBL_EnAlerta" runat="server"></asp:Label>
            </h2>

        <div class="form-horizontal">
            <div class="container">
                <div class="row">
                    <div class="span7">
                    </div>
                    <div class="span1">
                    </div>
                    <div class="span2">
                        <span class="lead">Precio mínimo</span>
                    </div>
                    <div class="span2">
                        <span class="lead">Precio máximo</span>
                    </div>
                </div>
            </div>
            <h2>Producto</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Precio original <span class="help-block">Precio notificado en los ficheros de carga
                            tanto manuales como automáticas</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinPrice" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinPriceCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_Price" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_PriceCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
<%--            <div class="container">
                <div class="row">
                    <div class="span7">
                        Precio proveedor  <span class="help-block">Precio notificado en los ficheros de carga + % comisión que el proveedor aplica al precio original</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinPriceComision" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinPriceComisionCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_PriceComision" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_PriceComisionCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>--%>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Comisión de proveedor (<asp:Literal ID="LIT_Provider" runat="server"></asp:Literal>)
                        <span class="help-block">% comisión que el proveedor aplica al precio original (<asp:Literal ID="LIT_ProviderComision" runat="server"></asp:Literal>)</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProviderComissionAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinProviderComissionAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_ProviderComissionAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_ProviderComissionAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        % Margen comercial (<asp:Literal ID="LIT_LowPriceLimitPercent" runat="server"></asp:Literal>)
                        <span class="help-block">% de descuento comercial que se utilizará para la competencia
                            de precios</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinLowPriceLimitPercentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinLowPriceLimitPercentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_LowPriceLimitPercentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_LowPriceLimitPercentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Impuestos aplicables (<asp:Literal ID="LIT_Tax" runat="server"></asp:Literal>) <span
                            class="help-block">% impuestos aplicable al producto segun la información obtenida
                            de los ficheros de carga</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinTaxAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinTaxAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_TaxAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_TaxAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <h2>Gastos de envío</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Tarifa aplicable (<asp:Literal ID="LIT_Shipping" runat="server"></asp:Literal>)
                        <span class="help-block">Importe de gastos de envío a incluir en el precio venta final</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinShippingAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinShippingAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_ShippingAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_ShippingAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>

            <h2>Gastos de embalaje</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Tarifa aplicable (<asp:Literal ID="LIT_PackingResume" runat="server"></asp:Literal>)
                        <span class="help-block">Importe de gastos de embalaje a incluir en el precio venta final</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinPackingCost" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinPackingCostCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxPackingCost" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MaxPackingCostCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>


            <div class="container">
                <div class="row">
                    <div class="span7">
                    </div>
                    <div class="span1">
                        <label class="lead">
                            Subtotal</label>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProductSubtotal" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinProductSubtotalCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_ProductSubtotal" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_ProductSubtotalCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <h2>Conversión de moneda</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Tasa de conversion:
                        <asp:Literal ID="LIT_CurrencyConversion" runat="server"></asp:Literal>
                        <span class="help-block">Conversión de la moneda del vendedor a la moneda del mercado
                            destino</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProductSubtotalConverted" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinProductSubtotalConvertedCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_ProductSubtotalConverted" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_ProductSubtotalConvertedCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>




            <h2>Retribuciones</h2>
            
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Retribución por gastos de envio:
                        <asp:Literal ID="LIT_AmazonTransportPayment" runat="server"></asp:Literal>
                        <span class="help-block">Importe fijo que el mercado destino nos ingresa en concepto
                            de gastos de envio</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinAmazonTransportPaymentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinAmazonTransportPaymentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_AmazonTransportPaymentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_AmazonTransportPaymentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>


            <asp:Panel ID="PNL_ExceptionalPoliciesDiscount" runat="server">
                <h2>Políticas excepcionales de repricing</h2>
                <div class="container">
                    <div class="row">
                        <div class="span7">
                            Descuento excepcional:
                        <asp:Literal ID="LIT_ExceptionalDiscountAmount" runat="server"></asp:Literal>
                            <span class="help-block">Descuento en precio suelo para productos con competencia y sin ventas</span>
                        </div>
                        <div class="span1"></div>
                        <div class="span2">
                            <label class="lead">
                                <asp:Literal ID="LIT_MinExceptionalDiscountAmount" runat="server"></asp:Literal>
                                <asp:Literal ID="LIT_MinExceptionalDiscountAmountCurrency" runat="server"></asp:Literal>
                            </label>
                        </div>


                        <div class="span2">
                            <label class="lead">
                                <asp:Literal ID="LIT_MaxExceptionalDiscountAmount" runat="server"></asp:Literal>
                                <asp:Literal ID="LIT_MaxExceptionalDiscountAmountCurrency" runat="server"></asp:Literal>
                            </label>
                        </div>
                    </div>
                </div>

            </asp:Panel>


            <h2>Comisiones</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Comisión Amazon / item:
                        <asp:Literal ID="LIT_VariableClosingFee" runat="server"></asp:Literal>
                        <span class="help-block">Comisión del mercado destino sobre cada producto de un pedido</span>
                    </div>
                    <div class="span1"></div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinVariableClosingFeeAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinVariableClosingFeeAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_VariableClosingFeeAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_VariableClosingFeeAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        % Comisión Amazon / pedido:
                        <asp:Literal ID="LIT_AmazonCommission" runat="server"></asp:Literal>
                        <span class="help-block">Comisión del mercado destino aplicable al precio final de un
                            pedido</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinAmazonCommissionAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinAmazonCommissionAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_AmazonCommissionAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_AmazonCommissionAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        % Comisión Amazon / Servicios digitales:
                        <asp:Literal ID="LIT_AmazonDigitalServicePayment" runat="server"></asp:Literal>
                        <span class="help-block">Comisión de servicios digitales aplicables al mercado destino</span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinAmazonDigitalServicePaymentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinAmazonDigitalServicePaymentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_AmazonDigitalServicePaymentAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_AmazonDigitalServicePaymentAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>

            <asp:Panel ID="PNL_AditionalShippingCost" runat="server">
            <h2>Gastos de envio adicional</h2>
            <div class="container">
                <div class="row">
                    <div class="span7">
                        Importe adicional :
                        <asp:Literal ID="LIT_AditionalShippingCost" runat="server"></asp:Literal>
                        <span class="help-block">Importe fijo que el mercado destino nos aplica en concepto
                            de gastos de envio si el coste total esta por debajo de 
                        <asp:Literal ID="LIT_MaxImportAditionalShippingPrice" runat="server"></asp:Literal>

                        </span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinAditionalShippingCostAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinAditionalShippingCostAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>



                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxAditionalShippingCostAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MaxAditionalShippingCostAmountCurrency" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>

            </asp:Panel>

           <asp:Panel ID="PNL_ApplyAjustOtherOffers" runat="server">
                <h2>Ajuste a competidores</h2>
                <div class="container">
                    <div class="row">
                        <div class="span7">
                            <asp:Literal ID="LIT_AjusteOhterOffers" runat="server"></asp:Literal>
                            <span class="help-block">Aumento de precio para productos por debajo de la competencia</span>
                        </div>
                        <div class="span1"></div>
                        <div class="span2">
                            <label class="lead">
                                <asp:Literal ID="LIT_MinAjusteOhterOffers" runat="server"></asp:Literal>
                                <asp:Literal ID="LIT_MinAjusteOhterOffersCurrency" runat="server"></asp:Literal>
                            </label>
                        </div>


                        <div class="span2">
                            <label class="lead">
                                <asp:Literal ID="LIT_MaxAjusteOhterOffers" runat="server"></asp:Literal>
                                <asp:Literal ID="LIT_MaxAjusteOhterOffersCurrency" runat="server"></asp:Literal>
                            </label>
                        </div>
                    </div>
                </div>

            </asp:Panel>






            <div class="container">
                <div class="row">
                    <div class="span7">
                    </div>
                    <div class="span1">
                        <label class="lead">
                            Total</label>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProductTotalAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_MinProductTotalAmountCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="help-block">
                            <asp:Literal ID="LIT_MinTransportPayment" runat="server"></asp:Literal></span>
                    </div>


                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_ProductTotalAmount" runat="server"></asp:Literal>
                            <asp:Literal ID="LIT_ProductTotalAmountCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="help-block">
                            <asp:Literal ID="LIT_TransportPayment" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>

            <hr />

            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <label class="lead">
                            Coste producto</label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_ProductCostHelp" runat="server"></asp:Literal></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProductCostAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinProductCostAmount" runat="server"></asp:Literal></span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxProductCostAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxProductCostAmount" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>
            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <label class="lead">
                            Total costes</label>
                        <span class="resume-block">
                            <asp:Label ID="LIT_ProductGlobalCostHelp" runat="server"></asp:Label></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinGlobalCostAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinGlobalCostAmount" runat="server"></asp:Literal></span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxGlobalCostAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxGlobalCostAmount" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>

            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <label class="lead">
                            Beneficio real</label>
                        <span class="resume-block">
                            <asp:Label ID="LIT_BenefitPercentHelp" runat="server"></asp:Label></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProfitAmount" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinBenefitPercent" runat="server"></asp:Literal>
                            %</span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxProfitAmount" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxBenefitPercent" runat="server"></asp:Literal>
                            %</span>
                    </div>
                </div>
            </div>

            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <div style="display: flex; align-items: center; gap: 10px;">
                        <label class="lead">
                            Beneficio Objetivo</label>
                            <asp:Label id="LBL_Beneficio" runat="server"></asp:Label>
                        </div>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_ProfitAmountTargetHelp" runat="server"></asp:Literal></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinProfitAmountTarget" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinProfitPercentTarget" runat="server"></asp:Literal>
                            %</span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxProfitAmountTarget" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxProfitPercentTarget" runat="server"></asp:Literal>
                            %</span>
                    </div>
                </div>
            </div>

            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <label class="lead">
                           <asp:Label ID="LIT_CoeficienteCorrectivo" Text="Coeficiente correctivo" runat="server"></asp:Label>
                        </label>
                            <span class="resume-block">
                                <asp:Label ID="LBL_ApplyProfitCorrection" runat="server"></asp:Label></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinAmountNeededToGetTargetInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinAmountNeededToGetTarget" runat="server"></asp:Literal></span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxAmountNeededToGetTargetInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxAmountNeededToGetTarget" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>
        





            <div class="container">
                <div class="row">
                    <div class="span5">
                    </div>
                    <div class="span3">
                        <label class="lead">
                            Precio definitivo</label>
                            <span class="resume-block">
                                <asp:Label ID="LIT_MinTargetProductTotalAmountHelp" runat="server"></asp:Label></span>
                    </div>
                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MinTargetProductTotalAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MinTargetProductTotalAmount" runat="server"></asp:Literal></span>
                        <span class="help-block">
                            <asp:Literal ID="LIT_MinTransportPayment2" runat="server"></asp:Literal></span>
                    </div>

                    <div class="span2">
                        <label class="lead">
                            <asp:Literal ID="LIT_MaxTargetProductTotalAmountInDestinationCurrency" runat="server"></asp:Literal>
                        </label>
                        <span class="resume-block">
                            <asp:Literal ID="LIT_MaxTargetProductTotalAmount" runat="server"></asp:Literal></span>
                        <span class="help-block">
                            <asp:Literal ID="LIT_TransportPayment2" runat="server"></asp:Literal></span>
                    </div>
                </div>
            </div>




        </div>



        <hr />
        <h1>Proveedores disponibles</h1>
        <asp:Label ID="LBL_AlertaPrecioProveedores" runat="server"></asp:Label>
        <asp:Label ID="LBL_AlertaPrecioLibre" runat="server"></asp:Label>
        <p>
            A continuación se presentan los datos de cada uno de los productos dependiendo del
            proveedor que los sirve.
        </p>
        <asp:Panel ID="PNL_Results" runat="server">
            <div class="grid_resume">
                <div class="grid_resumen_sections">
                    <div class="grid_resume_section">
                        Proveedores para el producto<br />
                        <asp:Label ID="LBL_ResumenContadorResultados" runat="server">0</asp:Label><br />
                        <span class="info">Proveedores encontrados.</span>
                    </div>
                </div>
            </div>
            <div class="grid_results">
                <asp:GridView ID="GRD_Proveedores" runat="server" AllowPaging="false" GridLines="None"
                    PageSize="10" OnRowDataBound="GRD_Proveedores_RowDataBound" AutoGenerateColumns="false"
                    CssClass="tablesorter" EnableViewState="true">
                    <HeaderStyle CssClass="header" />
                    <Columns>
                        <asp:TemplateField HeaderText="SKU">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="LBL_Sku"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="SellerID">
                            <ItemTemplate>
                                <asp:Label ID="LBL_SellerID" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProviderID">
                            <ItemTemplate>
                                <asp:Label ID="LBL_ProviderID" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Margen">
                            <ItemTemplate>
                                <asp:Label ID="LBL_LowPriceLlimitPercet" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cantidad">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Quantity" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="CreationDate">
                            <ItemTemplate>
                                <asp:Label ID="LBL_CreationDate" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Actualizado">
                            <ItemTemplate>
                                <asp:Label ID="LBL_LastModifcationDate" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Proveedor">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Provider" runat="server"></asp:Label>
                                <asp:Label ID="LBL_Bloqueado" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Precio">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Price" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iva">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Tax" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Peso">
                            <ItemTemplate>
                                <asp:Label ID="LBL_Weight" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:Label ID="LBL_FilasSeleccionadas" runat="server" Text=""></asp:Label>
            </div>
            <asp:HiddenField ID="HDN_CurrentSku" runat="server" />
        </asp:Panel>



    </div>
    <script type="text/javascript" charset="utf-8">
        /* Paginacion */
        /*$('#<%= GRD_Proveedores.ClientID %>').tablePagination({});*/

        /* Ordenacion */
        $(document).ready(function () {
            $("#<%= GRD_Proveedores.ClientID %>").tablesorter({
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

