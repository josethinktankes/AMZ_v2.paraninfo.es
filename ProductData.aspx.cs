using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Text;
using System.IO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Collections.Specialized;

public partial class ProductData : System.Web.UI.Page
{
   
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    private Destination _activeDestination
    {
        get { return (Destination)Session["ActiveDestination"]; }
    }

    private Product _currentProduct;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            if (Request["sku"] != null)
            {
                ConfigurarFormulario();
                HDN_CurrentSku.Value = Request["sku"];

                _currentProduct = new ProductBLL(_activeUser.Seller, _activeDestination).Get(Request["sku"]);

                if (_currentProduct != null)
                {
                    LoadPriceSimulation(_currentProduct);

                    LoadRealPriceSimulation(_currentProduct);

                    Buscar(Request["sku"]);
                }
                else
                {
                    Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
                }
            }
            else
            {
                Notificador.Mostrar("Has accedido a esta pantalla de manera incorrecta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
            }
            
            
        }
    }


    private void LoadRealPriceSimulation(Product _currentProduct)
    {
        if (_currentProduct.StandardPrice.HasValue)
        {
            decimal priceWithoutCommission = _currentProduct.Detail.Price.Value;
            decimal finalAmount = _currentProduct.StandardPrice.Value;


            // Politicas excepcionales repricing
            decimal exceptionalRepricingAmount = 0;

            if (_activeDestination.ApplyExceptionalRepricingPolicies)
            {
                exceptionalRepricingAmount = _activeDestination.ExceptionalDiscountAmount.Value;
            }


            // Retribucion por envio
            decimal transportPaymentAmount = 0;

            if (_activeDestination.ApplyAmazonTransportPayment)
            {
                transportPaymentAmount = _activeDestination.AmazonTransportPayment.Value;
            }


            // Porcentaje comision Amazon por pedido ; Importe comision Amazon por producto
            decimal amazonOrderComissionAmount = 0;
            decimal amazonProductComissionAmount = 0;

            if (_activeDestination.ApplyAmazonCommission)
            {
                amazonOrderComissionAmount = (finalAmount + exceptionalRepricingAmount + transportPaymentAmount) - ((finalAmount + exceptionalRepricingAmount + transportPaymentAmount) * (1 - (_activeDestination.AmazonCommission.Value / 100)));
                amazonProductComissionAmount = _activeDestination.VariableClosingFee.Value;
            }


            // Subtotal moneda mercado
            decimal subtotalInDestinationCurrency = finalAmount + exceptionalRepricingAmount + transportPaymentAmount - amazonOrderComissionAmount - amazonProductComissionAmount;


            // Subtotal moneda vendedor
            decimal subtotalInSellerCurrency = subtotalInDestinationCurrency * (1 / _activeDestination.ExchangeRatio.Value);


            // Shipping
            decimal shippingAmount = 0;

            if (_activeDestination.ApplyShippingPrice)
            {
                if (_activeDestination.ApplyShippingTax)
                {
                    shippingAmount = decimal.Round(_currentProduct.ShippingCost.Value + (_currentProduct.ShippingCost.Value * (_activeDestination.DefaultShippingTax.Value / 100)), 2);
                }
                else
                {
                    shippingAmount = _currentProduct.ShippingCost.Value;
                }
            }

            // Impuestos
            decimal taxAmount = 0;

            if (_activeDestination.ApplyTax)
            {
                //taxAmount = (subtotalInSellerCurrency - shippingAmount) - ((subtotalInSellerCurrency - shippingAmount) * (1 - (_currentProduct.Detail.Tax.Value / 100)));

                taxAmount = (subtotalInSellerCurrency - shippingAmount) - ((subtotalInSellerCurrency - shippingAmount) / (1 + (_currentProduct.Detail.Tax.Value / 100)));
            }

            // Comision de proveedor
            decimal commissionAmount = 0;

            Provider productProvider = new ProviderBLL().Get(_currentProduct.Detail.ProviderID.Value);

            if (productProvider.Commission != null && productProvider.Commission.Value != 0)
            {
                priceWithoutCommission = decimal.Round(_currentProduct.Detail.Price.Value / (1 + productProvider.Commission.Value / 100), 2);
                commissionAmount = _currentProduct.Detail.Price.Value - priceWithoutCommission;
            }


            // Margen comercial
            decimal benefitAmount = subtotalInSellerCurrency - shippingAmount - taxAmount - commissionAmount - priceWithoutCommission;



            LIT_RealPrice.Text = priceWithoutCommission.ToString("F2");
            LIT_RealPriceCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealProviderComissionAmount.Text = commissionAmount.ToString("F2");
            LIT_RealProviderComissionAmountCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealLowPriceLimitPercentAmount.Text = benefitAmount.ToString("F2");
            LIT_RealLowPriceLimitPercentAmountCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealTaxAmount.Text = taxAmount.ToString("F2");
            LIT_RealTaxAmountCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealShippingAmount.Text = shippingAmount.ToString("F2");
            LIT_RealShippingAmountCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealProductSubtotal.Text = subtotalInSellerCurrency.ToString("F2");
            LIT_RealProductSubtotalCurrency.Text = _activeUser.Seller.Currency;

            LIT_RealProductSubtotalConverted.Text = subtotalInDestinationCurrency.ToString("F2");
            LIT_RealProductSubtotalConvertedCurrency.Text = _activeDestination.Currency;

            LIT_RealVariableClosingFeeAmount.Text = amazonProductComissionAmount.ToString("F2");
            LIT_RealVariableClosingFeeAmountCurrency.Text = _activeDestination.Currency;

            LIT_RealAmazonCommissionAmount.Text = amazonOrderComissionAmount.ToString("F2");
            LIT_RealAmazonCommissionAmountCurrency.Text = _activeDestination.Currency;

            LIT_RealAmazonTransportPaymentAmount.Text = "- " + transportPaymentAmount.ToString("F2");
            LIT_RealAmazonTransportPaymentAmountCurrency.Text = _activeDestination.Currency;

            LIT_RealExceptionalDiscountAmount.Text = "- " + exceptionalRepricingAmount.ToString("F2");
            LIT_RealExceptionalDiscountAmountCurrency.Text = _activeDestination.Currency;

            LIT_RealProductTotalAmount.Text = finalAmount.ToString("F2");
            LIT_RealProductTotalAmountCurrency.Text = _activeDestination.Currency;

            LIT_RealProductTransportPayment.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;


            decimal amazonCommissionCosts = (amazonOrderComissionAmount + amazonProductComissionAmount - transportPaymentAmount);
            decimal originalPrice = priceWithoutCommission + commissionAmount;

            decimal profitAmount;
            decimal profitAmountTarget;
            LIT_BenefitPercent.Text = ProductBLL.CalculateProfitPercent(_currentProduct, _currentProduct.StandardPrice.Value, _activeDestination, out profitAmount, out profitAmountTarget).ToString() + " %";
        }
        else
        {
            
        }
    }







    private void LoadPriceSimulation(Product _currentProduct)
    {
        decimal priceWithoutCommission = _currentProduct.Detail.Price.Value;

        // Provider Commission

        Provider productProvider = new ProviderBLL().Get(_currentProduct.Detail.ProviderID.Value);

        if (!productProvider.Commission.HasValue)
        {
            productProvider.Commission = 0;
        }

        LIT_Provider.Text = string.Format("{0} - {1} % de comisión", productProvider.Name, productProvider.Commission.Value.ToString());

        decimal commissionAmount = 0;

        if (productProvider.Commission.Value != 0)
        {
            priceWithoutCommission = decimal.Round(_currentProduct.Detail.Price.Value / (1 + productProvider.Commission.Value / 100), 2);
            commissionAmount = _currentProduct.Detail.Price.Value - priceWithoutCommission;

            LIT_ProviderComissionAmount.Text = commissionAmount.ToString();
            LIT_MinProviderComissionAmount.Text = commissionAmount.ToString();
            
        }
        else
        {
            LIT_ProviderComissionAmount.Text = "0,00";
            LIT_MinProviderComissionAmount.Text = "0,00";
            
        }

        LIT_ProviderComissionAmountCurrency.Text = _activeUser.Seller.Currency;
        LIT_MinProviderComissionAmountCurrency.Text = _activeUser.Seller.Currency;
        


        // Product



        LIT_Price.Text = priceWithoutCommission.ToString();
        LIT_PriceCurrency.Text = _activeUser.Seller.Currency;

        LIT_MinPrice.Text = priceWithoutCommission.ToString();
        LIT_MinPriceCurrency.Text = _activeUser.Seller.Currency;


        // Product TAX

        decimal taxAmount = 0;
        decimal minTaxAmount = 0;

        if (_activeDestination.ApplyTax)
        {
            LIT_Tax.Text = string.Format("El mercado {0} aplica impuestos y el producto soporta un {1} % ", _activeDestination.Name, _currentProduct.Detail.Tax);

            taxAmount = decimal.Round((priceWithoutCommission + commissionAmount) * (_currentProduct.Detail.Tax.Value / 100), 2);
            minTaxAmount = decimal.Round(((priceWithoutCommission + commissionAmount)) * (_currentProduct.Detail.Tax.Value / 100), 2);

            LIT_TaxAmount.Text = taxAmount.ToString();
            LIT_MinTaxAmount.Text = minTaxAmount.ToString();
        }
        else
        {
            LIT_Tax.Text = string.Format("El mercado {0} NO aplica impuestos", _activeDestination.Name);
            LIT_TaxAmount.Text = "0,00";
            LIT_MinTaxAmount.Text = "0,00";
        }

        LIT_TaxAmountCurrency.Text = _activeUser.Seller.Currency;
        LIT_MinTaxAmountCurrency.Text = _activeUser.Seller.Currency;



        // LowPriceLimitPercent
        decimal lowPriceLimitPercentAmount = 0;

        if (_activeDestination.ApplyDefaultLowPriceLimitPercent)
        {
            LIT_LowPriceLimitPercent.Text = string.Format("El mercado {0} proporciona un {1}% de dto. fijo a todos los productos", _activeDestination.Name, _activeDestination.DefaultLowPriceLimitPercent.Value);

            LIT_LowPriceLimitPercentAmount.Text = "0,00";

            lowPriceLimitPercentAmount = decimal.Round((priceWithoutCommission + commissionAmount + minTaxAmount) * (_activeDestination.DefaultLowPriceLimitPercent.Value / 100), 2);

            //lowPriceLimitPercentAmount = decimal.Round((priceWithoutCommission + commissionAmount) - ((priceWithoutCommission + commissionAmount) / (1 + (_activeDestination.DefaultLowPriceLimitPercent.Value / 100))), 2);

            LIT_MinLowPriceLimitPercentAmount.Text = "- " + lowPriceLimitPercentAmount.ToString();
        }
        else
        {
            LIT_LowPriceLimitPercent.Text = string.Format("El proveedor {0} proporciona un {1}% de dto. aplicable", productProvider.Name, _currentProduct.Detail.LowPriceLimitPercent.Value);
            LIT_LowPriceLimitPercentAmount.Text = "0,00";

            lowPriceLimitPercentAmount = decimal.Round((priceWithoutCommission + commissionAmount + minTaxAmount) * (_currentProduct.Detail.LowPriceLimitPercent.Value / 100), 2);
            //lowPriceLimitPercentAmount = decimal.Round((priceWithoutCommission + commissionAmount) - ((priceWithoutCommission + commissionAmount) / (1 + (_currentProduct.Detail.LowPriceLimitPercent.Value / 100))), 2);

            LIT_MinLowPriceLimitPercentAmount.Text = "- " + lowPriceLimitPercentAmount.ToString();
        }


        LIT_LowPriceLimitPercentAmountCurrency.Text = _activeUser.Seller.Currency;
        LIT_MinLowPriceLimitPercentAmountCurrency.Text = _activeUser.Seller.Currency;


        //// Product TAX

        //decimal taxAmount = 0;
        //decimal minTaxAmount = 0;

        //if (_activeDestination.ApplyTax)
        //{
        //    LIT_Tax.Text = string.Format("El mercado {0} aplica impuestos y el producto soporta un {1} % ", _activeDestination.Name, _currentProduct.Detail.Tax);

        //    taxAmount = decimal.Round(_currentProduct.Detail.Price.Value * (_currentProduct.Detail.Tax.Value / 100), 2);
        //    minTaxAmount = decimal.Round((_currentProduct.Detail.Price.Value -lowPriceLimitPercentAmount) * (_currentProduct.Detail.Tax.Value / 100), 2);
            
        //    LIT_TaxAmount.Text = taxAmount.ToString();
        //    LIT_MinTaxAmount.Text = minTaxAmount.ToString();
        //}
        //else
        //{
        //    LIT_Tax.Text = string.Format("El mercado {0} NO aplica impuestos", _activeDestination.Name);
        //    LIT_TaxAmount.Text = "0,00";
        //    LIT_MinTaxAmount.Text = "0,00";
        //}

        //LIT_TaxAmountCurrency.Text = _activeUser.Seller.Currency;
        //LIT_MinTaxAmountCurrency.Text = _activeUser.Seller.Currency;

        // Shipping

        decimal shippingAmount = 0;

        if (_activeDestination.ApplyShippingPrice)
        {
            if (_activeDestination.ApplyShippingTax)
            {
                LIT_Shipping.Text = string.Format("{0} - {1} {2} + {3}% impuestos", _currentProduct.Detail.Weight.HasValue ? _currentProduct.Detail.Weight.ToString() + " kg" : "Sin peso", _currentProduct.ShippingCost, _activeUser.Seller.Currency, _activeDestination.DefaultShippingTax);

                shippingAmount = decimal.Round(_currentProduct.ShippingCost.Value + (_currentProduct.ShippingCost.Value * (_activeDestination.DefaultShippingTax.Value / 100)), 2);

                LIT_ShippingAmount.Text = shippingAmount.ToString();
                LIT_MinShippingAmount.Text = shippingAmount.ToString();
            }
            else
            {
                LIT_Shipping.Text = string.Format("{0} - {1} {2}", _currentProduct.Detail.Weight.HasValue ? _currentProduct.Detail.Weight.ToString() + " kg": "Sin peso", _currentProduct.ShippingCost, _activeUser.Seller.Currency);

                shippingAmount = _currentProduct.ShippingCost.Value;
                LIT_ShippingAmount.Text = shippingAmount.ToString();
                LIT_MinShippingAmount.Text = shippingAmount.ToString();
            }
        }
        else
        {
            LIT_Shipping.Text = string.Format("El mercado {0} no aplica gastos de envío sobre el producto", _activeDestination.Name);
            LIT_ShippingAmount.Text = "0,00";
            LIT_MinShippingAmount.Text = "0,00";
        }

        LIT_ShippingAmountCurrency.Text = _activeUser.Seller.Currency;
        LIT_MinShippingAmountCurrency.Text = _activeUser.Seller.Currency;
        

        // Product Subtotal

        decimal productSubtotal = priceWithoutCommission + commissionAmount + taxAmount + shippingAmount;
        decimal productMinSubtotal = priceWithoutCommission - lowPriceLimitPercentAmount + commissionAmount + minTaxAmount + shippingAmount;

        LIT_ProductSubtotal.Text = productSubtotal.ToString();
        LIT_ProductSubtotalCurrency.Text = _activeUser.Seller.Currency;

        LIT_MinProductSubtotal.Text = productMinSubtotal.ToString();
        LIT_MinProductSubtotalCurrency.Text = _activeUser.Seller.Currency;


        // Product Subtotal Currency Converted

        decimal productSubtotalConverted = decimal.Round(productSubtotal * _activeDestination.ExchangeRatio.Value, 2);
        decimal productMinSubtotalConverted = decimal.Round(productMinSubtotal * _activeDestination.ExchangeRatio.Value, 2);

        LIT_CurrencyConversion.Text = string.Format("1 {0} = {1} {2}", _activeUser.Seller.Currency, _activeDestination.ExchangeRatio.Value, _activeDestination.Currency);

        LIT_ProductSubtotalConverted.Text = productSubtotalConverted.ToString();
        LIT_ProductSubtotalConvertedCurrency.Text = _activeDestination.Currency;

        LIT_MinProductSubtotalConverted.Text = productMinSubtotalConverted.ToString();
        LIT_MinProductSubtotalConvertedCurrency.Text = _activeDestination.Currency;

        // Comisiones - VariableClosingFee

        LIT_VariableClosingFee.Text = string.Format("{0} {1} / item", _activeDestination.VariableClosingFee.Value, _activeDestination.Currency);

        LIT_VariableClosingFeeAmount.Text = _activeDestination.VariableClosingFee.Value.ToString();
        LIT_VariableClosingFeeAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinVariableClosingFeeAmount.Text = _activeDestination.VariableClosingFee.Value.ToString();
        LIT_MinVariableClosingFeeAmountCurrency.Text = _activeDestination.Currency;
        

        // Comisiones - Amazon % Commission

        decimal amazonCommissionAmount = 0;
        decimal minAmazonCommissionAmount = 0;

        if (_activeDestination.ApplyAmazonCommission)
        {
            LIT_AmazonCommission.Text = string.Format("{0} - {1}% comisión", _activeDestination.Name, _activeDestination.AmazonCommission.Value);
            
            //amazonCommissionAmount = decimal.Round(((productSubtotalConverted + _activeDestination.VariableClosingFee.Value) / (1 - (_activeDestination.AmazonCommission.Value / 100))) - (productSubtotalConverted +_activeDestination.VariableClosingFee.Value), 2);
            //minAmazonCommissionAmount = decimal.Round(((productMinSubtotalConverted + _activeDestination.VariableClosingFee.Value) / (1 - (_activeDestination.AmazonCommission.Value / 100))) - (productMinSubtotalConverted + _activeDestination.VariableClosingFee.Value), 2);

            amazonCommissionAmount = decimal.Round((1 / (1 - (_activeDestination.AmazonCommission.Value / 100)) - 1) * (productSubtotalConverted + _activeDestination.VariableClosingFee.Value), 2);
            minAmazonCommissionAmount = decimal.Round((1 / (1 - (_activeDestination.AmazonCommission.Value / 100)) - 1) * (productMinSubtotalConverted + _activeDestination.VariableClosingFee.Value), 2);





            LIT_AmazonCommissionAmount.Text = amazonCommissionAmount.ToString();
            LIT_MinAmazonCommissionAmount.Text = minAmazonCommissionAmount.ToString();
            
        }
        else
        {
            LIT_AmazonCommission.Text = string.Format("No aplica para el mercado {0}", _activeDestination.Name);
            LIT_AmazonCommissionAmount.Text = "0,00";
            LIT_MinAmazonCommissionAmount.Text = "0,00";
            
        }
        
        LIT_AmazonCommissionAmountCurrency.Text = _activeDestination.Currency;
        LIT_MinAmazonCommissionAmountCurrency.Text = _activeDestination.Currency;
        


        // Comisiones - Amazon Transport Payment

        decimal amazonTransportPaymentAmount = 0;

        if (_activeDestination.ApplyAmazonTransportPayment)
        {
            LIT_AmazonTransportPayment.Text = string.Format("{0} {1}", _activeDestination.AmazonTransportPayment.Value, _activeDestination.Currency);

            amazonTransportPaymentAmount = _activeDestination.AmazonTransportPayment.Value;

            LIT_AmazonTransportPaymentAmount.Text = "- " + amazonTransportPaymentAmount.ToString();
            LIT_MinAmazonTransportPaymentAmount.Text = "- " + amazonTransportPaymentAmount.ToString();
        }
        else
        {
            LIT_AmazonTransportPayment.Text = "No aplica";

            LIT_AmazonTransportPaymentAmount.Text = "- 0,00";
            LIT_MinAmazonTransportPaymentAmount.Text = "- 0,00";
        }

        LIT_AmazonTransportPaymentAmountCurrency.Text = _activeDestination.Currency;
        LIT_MinAmazonTransportPaymentAmountCurrency.Text = _activeDestination.Currency;


        // Exceptional repricing policies

        decimal exceptionalDiscountAmount = 0;

        if (_activeDestination.ApplyExceptionalRepricingPolicies)
        {
            exceptionalDiscountAmount = _activeDestination.ExceptionalDiscountAmount.Value;
            LIT_ExceptionalDiscountAmount.Text = string.Format("-{0} {1} de dto. por disponer de competencia y no de ventas en los últimos {2} días", exceptionalDiscountAmount.ToString("F2"), _activeDestination.Currency, _activeDestination.ExceptionalDaysWithoutSales);
            LIT_MinExceptionalDiscountAmount.Text = "-" + exceptionalDiscountAmount.ToString("F2");
        }
        else
        {
            LIT_ExceptionalDiscountAmount.Text = "No aplica";
            LIT_MinExceptionalDiscountAmount.Text = "- 0,00";
        }

        LIT_MinExceptionalDiscountAmountCurrency.Text = _activeDestination.Currency;

        // Product TOTAL
        decimal productTotalAmount = productSubtotalConverted + _activeDestination.VariableClosingFee.Value + amazonCommissionAmount - amazonTransportPaymentAmount;
        decimal productMinTotalAmount = productMinSubtotalConverted + _activeDestination.VariableClosingFee.Value + minAmazonCommissionAmount - amazonTransportPaymentAmount - exceptionalDiscountAmount;

        LIT_ProductTotalAmount.Text = productTotalAmount.ToString();
        LIT_ProductTotalAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinProductTotalAmount.Text = productMinTotalAmount.ToString();
        LIT_MinProductTotalAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinTransportPayment.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;
        LIT_TransportPayment.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;


        if (_activeDestination.ApplyDefaultLowPriceLimitPercent)
        {
            lowPriceLimitPercentAmount = decimal.Round((priceWithoutCommission + commissionAmount) - ((priceWithoutCommission + commissionAmount) * (_currentProduct.Detail.LowPriceLimitPercent.Value / 100)), 2);
        }

        decimal productCost = decimal.Round((priceWithoutCommission + commissionAmount - lowPriceLimitPercentAmount), 2);
        decimal minProfitAmount;
        decimal minProfitAmountTarget;
        LIT_MinBenefitPercent.Text = ProductBLL.CalculateProfitPercent(_currentProduct, productMinTotalAmount, _activeDestination, out minProfitAmount, out minProfitAmountTarget) + "%";

        LIT_MinProfitAmount.Text = decimal.Round(minProfitAmount, 2).ToString();
        LIT_MinProductCostAmount.Text = productCost.ToString() + " " + _activeUser.Seller.Currency;
        LIT_MinProductCostAmount.Text += " - " + decimal.Round((productCost * _activeDestination.ExchangeRatio.Value), 2).ToString() + " " + _activeDestination.Currency;

        LIT_MinGlobalCostAmount.Text = decimal.Round(productCost + minTaxAmount + shippingAmount + ((minAmazonCommissionAmount + _activeDestination.VariableClosingFee.Value - amazonTransportPaymentAmount) / _activeDestination.ExchangeRatio.Value), 2).ToString() + " " + _activeUser.Seller.Currency;
        LIT_MinGlobalCostAmount.Text += " - " + decimal.Round(((productCost + minTaxAmount + shippingAmount)* _activeDestination.ExchangeRatio.Value) + minAmazonCommissionAmount + _activeDestination.VariableClosingFee.Value - amazonTransportPaymentAmount, 2).ToString() + " " + _activeDestination.Currency;

        LIT_MinProfitAmountTarget.Text = minProfitAmountTarget.ToString() + " " + _activeUser.Seller.Currency;
        LIT_MinProfitPercentTarget.Text = _activeDestination.ProfitTarget.Value.ToString() + "%";

        decimal maxProfitAmount;
        decimal maxProfitAmountTarget;
        LIT_MaxBenefitPercent.Text = ProductBLL.CalculateProfitPercent(_currentProduct, productTotalAmount, _activeDestination, out maxProfitAmount, out maxProfitAmountTarget) + "%";

        LIT_MaxProfitAmount.Text = decimal.Round(maxProfitAmount, 2).ToString();
        LIT_MaxProductCostAmount.Text = productCost.ToString() + " " + _activeUser.Seller.Currency;
        LIT_MaxGlobalCostAmount.Text = decimal.Round(productCost + taxAmount + shippingAmount + (commissionAmount / _activeDestination.ExchangeRatio.Value), 2).ToString() + " " + _activeUser.Seller.Currency;
        LIT_MaxProfitAmountTarget.Text = maxProfitAmountTarget.ToString() + " " + _activeUser.Seller.Currency;
        LIT_MaxProfitPercentTarget.Text = _activeDestination.ProfitTarget.Value.ToString() + "%";




        LIT_MinTargetProductTotalAmount.Text = ProductBLL.CalculateLowPriceLimit(_currentProduct, _currentProduct.ShippingCost.Value, _activeDestination.ExchangeRatio.Value, _activeDestination).ToString();

        LIT_MaxTargetProductTotalAmount.Text = ProductBLL.CalculateMaxPriceLimit(_currentProduct.Detail.Price.Value, _currentProduct.Detail.Tax.Value, _activeDestination.ShippingPrice.Value, _activeDestination.ExchangeRatio.Value, _activeDestination).ToString();


        LIT_MinTargetProductTotalAmount.Text += " " + _activeDestination.Currency + " - " + ProductBLL.CalculateProfitPercent(_currentProduct, decimal.Parse(LIT_MinTargetProductTotalAmount.Text), _activeDestination, out minProfitAmount, out minProfitAmountTarget, (minProfitAmountTarget - minProfitAmount)) + "%";
        LIT_MaxTargetProductTotalAmount.Text += " " + _activeDestination.Currency + " - " + ProductBLL.CalculateProfitPercent(_currentProduct, decimal.Parse(LIT_MaxTargetProductTotalAmount.Text), _activeDestination, out maxProfitAmount, out maxProfitAmountTarget, (maxProfitAmountTarget - maxProfitAmount)) + "%";
    }

    #region EVENTOS

    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductProvider provider = (ProductProvider)e.Row.DataItem;

            try
            {

                Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                //Label LBL_SellerID = (Label)e.Row.FindControl("LBL_SellerID");
                //Label LBL_ProviderID = (Label)e.Row.FindControl("LBL_ProviderID");
                Label LBL_LowPriceLlimitPercet = (Label)e.Row.FindControl("LBL_LowPriceLlimitPercet");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                //Label LBL_CreationDate = (Label)e.Row.FindControl("LBL_CreationDate");
                Label LBL_LastModifcationDate = (Label)e.Row.FindControl("LBL_LastModifcationDate");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_Price = (Label)e.Row.FindControl("LBL_Price");
                Label LBL_Tax = (Label)e.Row.FindControl("LBL_Tax");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");




                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                 LBL_Sku.Text = provider.Sku;
                 //LBL_SellerID.Text = provider.SellerId.ToString();
                 //LBL_ProviderID.Text = provider.ProviderId.ToString();
                 LBL_LowPriceLlimitPercet.Text = provider.LowPriceLimitPercent.ToString();
                 LBL_Quantity.Text = provider.Quantity.ToString();
                 //LBL_CreationDate.Text = provider.CreationDate.ToString();
                 LBL_LastModifcationDate.Text = provider.LastModificationDate.ToString();
                 LBL_Provider.Text = provider.Provider;
                 LBL_Price.Text = provider.Price.ToString();
                 LBL_Tax.Text = provider.Tax.ToString();
                 LBL_Weight.Text = provider.Weight.ToString();
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            Buscar("");

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {


            Buscar("");

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {
        PNL_Results.Visible = true;
       
    }

   


    private void DrawChart(List<ProductTracker> data)
    {
        string scriptCode = string.Empty;
        string sellerValues = "[";
        string destinationValues = "[";

        foreach (ProductTracker tracker in data)
        {
            string sellerPrice = tracker.SellerPrice.Value.ToString();
            sellerPrice = sellerPrice.Replace(',', '.');

            sellerValues += "['" + tracker.UpdateDate.Value + "', " + sellerPrice + "], ";

            string destinationPrice = tracker.DestinationPrice.Value.ToString();
            destinationPrice = destinationPrice.Replace(',', '.');

            destinationValues += "['" + tracker.UpdateDate.Value + "', " + destinationPrice + "], ";
        }

        sellerValues = sellerValues.Substring(0, sellerValues.LastIndexOf(',')); // Se elimina la ultima coma

        sellerValues += "];";

        destinationValues = destinationValues.Substring(0, destinationValues.LastIndexOf(',')); // Se elimina la ultima coma

        destinationValues += "];";

        scriptCode += "<script>";
        scriptCode += "$(document).ready(function () {";
        scriptCode += "var line1=" + sellerValues;
        scriptCode += "var line2=" + destinationValues;
        scriptCode += "var plot1 = $.jqplot('chart1', [line1, line2], {";
        scriptCode += "title: 'Seguimiento de precio del producto " + data[0].Sku + "',";
        scriptCode += "axes: { xaxis: { renderer: $.jqplot.DateAxisRenderer} },";

        scriptCode += "cursor: { show: true, showTooltip: true, showTooltipUnitPosition: true },";

        scriptCode += "series: [{ lineWidth: 2, markerOptions: { style: 'square'}}]";
        scriptCode += "});";
        scriptCode += "});";
        scriptCode += "</script>";

        this.Page.ClientScript.RegisterClientScriptBlock(Page.GetType(), "chart", scriptCode);
        
    }

    


    private void Buscar(string sku)
    {
        ProductProviderBLL bll = new ProductProviderBLL();

        List<ProductProvider> resultados = bll.ListBySku(_activeUser.Seller.Id, sku);

        if (resultados == null || resultados.Count == 0)
        {
            Notificador.Mostrar("El producto no dispone de Ningun Proveedor Asociado/a>.");
            GRD_Proveedores.DataSource = null;
            GRD_Proveedores.DataBind();
            PNL_Results.Visible = false ;
        }
        else
        {
            GRD_Proveedores.DataSource = resultados;
            GRD_Proveedores.DataBind();

            MakeAccessible(GRD_Proveedores);
            ActivarCheckBoxSeleccionarFilas(GRD_Proveedores);

            //ActualizarResumenTotales(resultados.Count);
        }
    }

 
    private void ActivarCheckBoxSeleccionarFilas(GridView grd)
    {
        //if (grd.Rows.Count > 0)
        //{
        //    ArrayList ArrayValues = new ArrayList();
        //    CheckBox cbHeader = new CheckBox();
        //    cbHeader = (CheckBox)grd.HeaderRow.FindControl("CHK_SeleccionTotal");
        //    ArrayValues.Add(String.Concat("'", cbHeader.ClientID, "'"));
        //    cbHeader.Attributes.Add("onClick", "ChangeAllCheckBoxStates(this.checked);");
        //    int i = 0;
        //    while (i < grd.Rows.Count)
        //    {
        //        CheckBox cbItem = new CheckBox();
        //        cbItem = (CheckBox)grd.Rows[i].FindControl("CHK_Seleccion");
        //        cbItem.Attributes.Add("onClick", " ChangeHeaderState();");
        //        ArrayValues.Add(String.Concat("'", cbItem.ClientID, "'"));
        //        i++;
        //    }
        //    string[] values = (string[])ArrayValues.ToArray(typeof(string));
        //    LBL_FilasSeleccionadas.Text = "<script type=\"text/javascript\">" + Environment.NewLine + "<!--" + Environment.NewLine + String.Concat("var CheckBoxIDs = new Array(", String.Join(",", values), ");") + Environment.NewLine + "// -->" + Environment.NewLine + "</script>";
        //}
    }

    private int BorrarFilasSeleccionadas(GridView grid)
    {
        //try
        //{
        //    CheckBox filaCheckBox = new CheckBox();
        //    int i = 0;
        //    int filasModificadas = 0;

        //    while (i < grid.Rows.Count)
        //    {
        //        filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
        //        if (filaCheckBox.Checked)
        //        {
        //            string ean13 = filaCheckBox.Attributes["ID"].ToString();

        //            //LibroSoporteBLL bll = new LibroSoporteBLL();

        //            //bll.EliminarPorEan13(ean13);

        //            filasModificadas++;
        //        }
        //        i++;
        //    }

        //    return filasModificadas;
        //}
        //catch (Exception ex)
        //{
            return 0;
        //}

    }

    private void MakeAccessible(GridView grid)
    {
        if (grid.Rows.Count > 0)
        {
            //This replaces <td> with <th> and adds the scope attribute
            grid.UseAccessibleHeader = true;

            //This will add the <thead> and <tbody> elements
            grid.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion

    
}
