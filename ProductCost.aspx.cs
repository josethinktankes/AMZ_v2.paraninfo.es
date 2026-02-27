using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ProductCost : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }
    private Seller _activeSeller
    {
        get { return (Seller)Session["ActiveSeller"]; }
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
            if ((Request["sellerId"] != null) && (Request["destinationId"] != null))
            {
                SellerBLL sellerBll = new SellerBLL();
                Seller seller = sellerBll.GetSeller(int.Parse(Request["sellerId"]));
                DestinationBLL destinationBll = new DestinationBLL();
                Destination destination = destinationBll.Get(int.Parse(Request["destinationId"]));
                if (seller != null && destination != null)
                {
                    Session.Remove("ActiveDestination");
                    Session.Add("ActiveDestination", destination);
                    Session.Remove("ActiveSeller");
                    Session.Add("ActiveSeller", seller);
                    _currentProduct = new ProductBLL(seller, destination).Get(Request["sku"]);

                    if (_currentProduct != null)
                    {
                        muestraAlertas(_currentProduct);
                        LIT_Product.Text = string.Format("({0}) {1}", _currentProduct.Sku, _currentProduct.Detail.Name);
                        LoadPriceSimulation(_currentProduct);


                        CargarProveedores(_currentProduct.Sku);
                    }
                    else
                    {
                        Control masterDiv = Page.Master.FindControl("divbarrasuperior");
                        masterDiv.Visible = false;
                        Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
                    }
                }
                else
                {
                    Control masterDiv = Page.Master.FindControl("divbarrasuperior");
                    masterDiv.Visible = false;
                    Notificador.Mostrar("El mercado indicado no es correcto. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
                }
            }
            else {
                // Se comprueba que se este trabajando con alguno de los mercados disponibles
                if (_activeDestination == null)
                {
                    Response.Redirect("ListDestinations.aspx");
                    Response.End();
                }

                if (Request["sku"] != null)
                {

                    Session.Remove("ActiveSeller");
                    Session.Add("ActiveSeller", _activeUser.Seller);

                    _currentProduct = new ProductBLL(_activeSeller, _activeDestination).Get(Request["sku"]);

                    if (_currentProduct != null)
                    {
                        muestraAlertas(_currentProduct);
                        LIT_Product.Text = string.Format("({0}) {1}", _currentProduct.Sku, _currentProduct.Detail.Name);
                        LoadPriceSimulation(_currentProduct);


                        CargarProveedores(_currentProduct.Sku);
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
    }

    private void muestraAlertas(Product product)
    {
        #region enListaNegra
        ListaNegraBLL listanegraBLL = new ListaNegraBLL();
        ListaNegra listaNegra = listanegraBLL.Get(product.Sku);
        if (listaNegra != null)
        {
            LBL_ListaNegra.Visible = true;
            LBL_ListaNegra.Text = "En Lista Negra";
            LBL_ListaNegra.CssClass = "label label-important";
            LBL_ListaNegra.ToolTip = "El producto se encuentra almacenado en la lista negra, para que los ficheros de proveedor actualicen su estado es necesario eliminarlo";
        }
        else
        {
            LBL_ListaNegra.Visible = false;
        }
        #endregion enListaNegra
        #region EnAlerta tendencia
        ProviderPriceAlertBLL alertBLL = new ProviderPriceAlertBLL();
        List<ProviderPriceAlert> alertList = alertBLL.Get(product.Sku);
        if ((alertList != null) && (alertList.Count > 0))
        {
            LBL_EnAlerta.Visible = true;
            string strProviders = String.Join(", ", alertList.Select(o => o.ProviderName).ToArray());
            LBL_EnAlerta.Text = "Alerta de precio en "+strProviders;
            LBL_EnAlerta.CssClass = "label label-important";
            LBL_EnAlerta.ToolTip = "El producto se encuentra almacenado con alertas de precio de tendencia para los proveedores, " + strProviders;
        }
        else
        {
            LBL_EnAlerta.Visible = false;
        }
        #endregion EnAlerta tendencia
        #region EnAlerta PRoveedores
        ProviderPriceDistinctAlertBLL alertDistinctBLL = new ProviderPriceDistinctAlertBLL();
        List<ProviderPriceDistinctAlert> alertDitinctList = alertDistinctBLL.GetSeller(product.Sku, _activeDestination.SellerID);
        if ((alertDitinctList != null) && (alertDitinctList.Count > 0))
        {
            LBL_AlertaPrecioProveedores.Visible = true;
            string strProviders = String.Join(", ", alertDitinctList.Select(o => o.ProviderName).Distinct().ToArray());
            LBL_AlertaPrecioProveedores.Text = "Alerta de precio distinto (>0.1%) entre los proveedores <" + strProviders+ "> producto bloqueado (SIN STOCK) en sellerCentral";
            LBL_AlertaPrecioProveedores.CssClass = "label label-important";
            LBL_AlertaPrecioProveedores.ToolTip = "El producto se encuentra almacenado con alertas de precio distinto (>0.1%) para los proveedores disponibles, " + strProviders;
        }
        else
        {
            LBL_AlertaPrecioProveedores.Visible = false;
        }
        #endregion EnAlerta PRoveedores
        #region EnAlerta Precio LIBRE
        PrecioLibreBLL precioLibrebll = new PrecioLibreBLL();
        List<PrecioLibre> listado = precioLibrebll.Get(Int64.Parse(product.Sku));
        if (listado != null && listado.Count > 0)
        {
            LBL_AlertaPrecioLibre.Visible = true;
            LBL_AlertaPrecioLibre.Text = string.Format("El producto esta catalogado como PRECIO LIBRE, es importante revisar las condiciones de compra a utilizar");
            LBL_AlertaPrecioLibre.CssClass = "label label-important";
            LBL_AlertaPrecioLibre.ToolTip = "El producto se encuentra almacenado en la tabla de Precios Libre que identifica ISBN con esta característica ";
            PNL_Results.BackColor = System.Drawing.ColorTranslator.FromHtml("#F9EDBE");
        }
        else
        {
            LBL_AlertaPrecioLibre.Visible = false;
        }

 
        #endregion EnAlerta Precio LIBRE

        #region Incompleto
        ProductIncompleteDetailBLL bll = new ProductIncompleteDetailBLL();
        List<ProductIncompleteDetail> resultados = bll.Search(product.Sku, "", _activeDestination.SellerID);
        if ((resultados != null) && (resultados.Count > 0))
        {
            LBL_Incompleto.Visible = true;
            string strProviders = String.Join(", ", resultados.Select(o => o.Provider).ToArray());
            LBL_Incompleto.Text = "Incompleto en "+strProviders;
            LBL_Incompleto.CssClass = "label label-important";
            LBL_Incompleto.ToolTip = "El producto se encuentra Incompleto para los siguientes proveedores: " + strProviders;
        }
        else
        {
            LBL_Incompleto.Visible = false;
        }
        #endregion Incompleto
    }

    private void LoadPriceSimulation(Product product)
    {

        Provider productProvider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

        ProductPriceResumeBLL productPriceResumeBLL = new ProductPriceResumeBLL();

       
        ProductPriceResume productPriceResume = productPriceResumeBLL.Calculate(product, _activeDestination);

        LIT_Provider.Text = string.Format("{0} - {1} % de comisión", productProvider.Name, productProvider.Commission.HasValue ? productProvider.Commission.Value.ToString(): "0,00");
        LIT_ProviderComision.Text = string.Format("({0}/(1-{1}/100))-{2}", productPriceResume.ProductMinPrice.ProductAmount, productProvider.Commission.HasValue ? productProvider.Commission.Value.ToString() : "0,00", productPriceResume.ProductMinPrice.ProductAmount);
        LIT_ProviderComissionAmount.Text = productPriceResume.ProductMaxPrice.ProductCommissionAmount.ToString();
        LIT_MinProviderComissionAmount.Text = productPriceResume.ProductMinPrice.ProductCommissionAmount.ToString();

        LIT_ProviderComissionAmountCurrency.Text = _activeSeller.Currency;
        LIT_MinProviderComissionAmountCurrency.Text = _activeSeller.Currency;

        // Product
        LIT_Price.Text = productPriceResume.ProductMaxPrice.ProductAmount.ToString();
        LIT_PriceCurrency.Text = _activeSeller.Currency;

        LIT_MinPrice.Text = productPriceResume.ProductMinPrice.ProductAmount.ToString();
        LIT_MinPriceCurrency.Text = _activeSeller.Currency;


        ////Product+Comision
        //LIT_PriceComision.Text = decimal.Round(product.Detail.Price.Value,2).ToString();
        //LIT_PriceComisionCurrency.Text = _activeUser.Seller.Currency;

        //LIT_MinPriceComision.Text = decimal.Round(product.Detail.Price.Value, 2).ToString();
        //LIT_MinPriceComisionCurrency.Text = _activeUser.Seller.Currency;

        // Product TAX
        LIT_TaxAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductTaxAmount, 2).ToString();
        LIT_MinTaxAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.ProductTaxAmount, 2).ToString();

        if (_activeDestination.ApplyTax)
        {
            LIT_Tax.Text = string.Format("El mercado {0} aplica impuestos y el producto soporta un {1} % ", _activeDestination.Name, _currentProduct.Detail.Tax);
        }
        else
        {
            LIT_Tax.Text = string.Format("El mercado {0} NO aplica impuestos", _activeDestination.Name);
        }

        LIT_TaxAmountCurrency.Text = _activeSeller.Currency;
        LIT_MinTaxAmountCurrency.Text = _activeSeller.Currency;



        // LowPriceLimitPercent
        LIT_LowPriceLimitPercentAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductDiscountAmount, 2).ToString();
        LIT_MinLowPriceLimitPercentAmount.Text = "- " + decimal.Round(productPriceResume.ProductMinPrice.ProductDiscountAmount, 2).ToString();

        if (_activeDestination.ApplyDefaultLowPriceLimitPercent)
        {
            LIT_LowPriceLimitPercent.Text = string.Format("El mercado {0} proporciona un {1}% de dto. fijo a todos los productos", _activeDestination.Name, _activeDestination.DefaultLowPriceLimitPercent.Value);          
        }
        else
        {
            LIT_LowPriceLimitPercent.Text = string.Format("El proveedor {0} proporciona un {1}% de dto. aplicable", productProvider.Name, _currentProduct.Detail.LowPriceLimitPercent.Value);
        }


        LIT_LowPriceLimitPercentAmountCurrency.Text = _activeSeller.Currency;
        LIT_MinLowPriceLimitPercentAmountCurrency.Text = _activeSeller.Currency;


        // Shipping

        LIT_ShippingAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ShippingAmount + productPriceResume.ProductMaxPrice.ShippingTaxAmount, 2).ToString();
        LIT_MinShippingAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.ShippingAmount + productPriceResume.ProductMinPrice.ShippingTaxAmount, 2).ToString();

        if (_activeDestination.ApplyShippingPrice)
        {
            if (_activeDestination.ApplyShippingTax)
            {
                if (_currentProduct.Detail.ShippingWeight.HasValue)
                {
                    LIT_Shipping.Text = string.Format("{0} - {1} {2} + {3}% impuestos", _currentProduct.Detail.ShippingWeight.ToString() + " kg", _currentProduct.ShippingCost, _activeSeller.Currency, _activeDestination.DefaultShippingTax);
                }
                else
                {
                    Seller seller = new SellerBLL().GetSeller(_currentProduct.Detail.SellerID);
                    LIT_Shipping.Text = string.Format("{0} - {1} {2} + {3}% impuestos", _currentProduct.Detail.Weight.HasValue ? _currentProduct.Detail.Weight.ToString() +" + "+ seller.PackageWeight.ToString()+ " kg" : "Sin peso", _currentProduct.ShippingCost, _activeSeller.Currency, _activeDestination.DefaultShippingTax);
                }
            }
            else
            {
                if (_currentProduct.Detail.ShippingWeight.HasValue)
                {
                    LIT_Shipping.Text = string.Format("{0} - {1} {2}", _currentProduct.Detail.ShippingWeight.ToString() + " kg", _currentProduct.ShippingCost, _activeSeller.Currency);
                }
                else
                {
                    Seller seller = new SellerBLL().GetSeller(_currentProduct.Detail.SellerID);
                    LIT_Shipping.Text = string.Format("{0} - {1} {2}", _currentProduct.Detail.Weight.HasValue ? _currentProduct.Detail.Weight.ToString() + " + " + seller.PackageWeight.ToString() + " kg" : "Sin peso", _currentProduct.ShippingCost, _activeSeller.Currency);
                }
            }
        }
        else
        {
            LIT_Shipping.Text = string.Format("El mercado {0} no aplica gastos de envío sobre el producto", _activeDestination.Name);
        }

        LIT_ShippingAmountCurrency.Text = _activeSeller.Currency;
        LIT_MinShippingAmountCurrency.Text = _activeSeller.Currency;


        // Packing

        LIT_MinPackingCost.Text = decimal.Round(productPriceResume.ProductMinPrice.PackingCostAmount + productPriceResume.ProductMinPrice.PackingCostTaxAmount, 2).ToString();
        LIT_MaxPackingCost.Text = decimal.Round(productPriceResume.ProductMaxPrice.PackingCostAmount + productPriceResume.ProductMaxPrice.PackingCostTaxAmount, 2).ToString();

        if (_activeDestination.ApplyPackingCost)
        {
            if (_activeDestination.ApplyPackingCostTax)
            {
                LIT_PackingResume.Text = string.Format("{0} {1} + {2}% impuestos", _activeDestination.PackingCost, _activeSeller.Currency, _activeDestination.PackingCostTax);
            }
            else
            {
                LIT_PackingResume.Text = string.Format("{0} {1}", _activeDestination.PackingCost, _activeSeller.Currency);
            }
        }
        else
        {
            LIT_PackingResume.Text = string.Format("El mercado {0} no aplica gastos de embalaje sobre el producto", _activeDestination.Name);
        }

        LIT_MinPackingCostCurrency.Text = _activeSeller.Currency;
        LIT_MaxPackingCostCurrency.Text = _activeSeller.Currency;

        // Product Subtotal

        LIT_ProductSubtotal.Text = decimal.Round(productPriceResume.ProductMaxPrice.SubtotalProductAmount, 2).ToString();
        LIT_ProductSubtotalCurrency.Text = _activeSeller.Currency;

        LIT_MinProductSubtotal.Text = decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmount, 2).ToString();
        LIT_MinProductSubtotalCurrency.Text = _activeSeller.Currency;


        // Product Subtotal Currency Converted
        LIT_CurrencyConversion.Text = string.Format("1 {0} = {1} {2}", _activeSeller.Currency, _activeDestination.ExchangeRatio.Value, _activeDestination.Currency);

        LIT_ProductSubtotalConverted.Text = decimal.Round(productPriceResume.ProductMaxPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString();
        LIT_ProductSubtotalConvertedCurrency.Text = _activeDestination.Currency;

        LIT_MinProductSubtotalConverted.Text = decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString();
        LIT_MinProductSubtotalConvertedCurrency.Text = _activeDestination.Currency;


        // Comisiones - VariableClosingFee
        LIT_VariableClosingFee.Text = string.Format("{0} {1} / item", _activeDestination.VariableClosingFee.Value, _activeDestination.Currency);

        LIT_VariableClosingFeeAmount.Text = productPriceResume.ProductMaxPrice.CommissionProductAmount.ToString();
        LIT_VariableClosingFeeAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinVariableClosingFeeAmount.Text = productPriceResume.ProductMinPrice.CommissionProductAmount.ToString();
        LIT_MinVariableClosingFeeAmountCurrency.Text = _activeDestination.Currency;


        // Comisiones - Amazon % Commission
        LIT_AmazonCommissionAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.CommissionOrderAmount, 2).ToString();
        LIT_MinAmazonCommissionAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.CommissionOrderAmount, 2).ToString();

        if (_activeDestination.ApplyAmazonCommission)
        {
            LIT_AmazonCommission.Text = string.Format("{0} - {1}% comisión aplicado a (Total + {2})", _activeDestination.Name, _activeDestination.AmazonCommission.Value, ((_activeDestination.AmazonTransportPayment.HasValue) ? _activeDestination.AmazonTransportPayment.Value : 0).ToString());
        }
        else
        {
            LIT_AmazonCommission.Text = string.Format("No aplica para el mercado {0}", _activeDestination.Name);
        
        }

        LIT_AmazonCommissionAmountCurrency.Text = _activeDestination.Currency;
        LIT_MinAmazonCommissionAmountCurrency.Text = _activeDestination.Currency;


        // Comisiones - Servicios digitales
        if ((_activeDestination.ApplyAmazonDigitalServicePayment) && (_activeDestination.AmazonDigitalServicePayment.HasValue) && (_activeDestination.AmazonCommission.HasValue) && (_activeDestination.AmazonTransportPayment.HasValue) && (_activeDestination.VariableClosingFee.HasValue))
        {
                LIT_AmazonDigitalServicePayment.Text = string.Format("{0} - {1}%. Comisión aplicada a ({2} + ({3}+{4}+{5}))*({6}/100)", _activeDestination.Name, _activeDestination.AmazonDigitalServicePayment.Value, _activeDestination.VariableClosingFee.Value, decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString(), decimal.Round(productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount, 2).ToString(), _activeDestination.AmazonTransportPayment.Value,_activeDestination.AmazonCommission.Value);
        }
        else
        {
            LIT_AmazonDigitalServicePayment.Text = string.Format("No aplica para el mercado {0}", _activeDestination.Name);

        }

        LIT_AmazonDigitalServicePaymentAmountCurrency.Text = _activeDestination.Currency;
        LIT_MinAmazonDigitalServicePaymentAmountCurrency.Text = _activeDestination.Currency;
        LIT_AmazonDigitalServicePaymentAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.CommisionDigitalServiceInSellerCurrency, 2).ToString();
        LIT_MinAmazonDigitalServicePaymentAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.CommisionDigitalServiceInSellerCurrency, 2).ToString();


        // Comisiones - Amazon Transport Payment
        LIT_AmazonTransportPaymentAmount.Text = "- " + productPriceResume.ProductMaxPrice.AmazonTranportPaymentAmount.ToString();
        LIT_MinAmazonTransportPaymentAmount.Text = "- " + productPriceResume.ProductMinPrice.AmazonTranportPaymentAmount.ToString();

        if (_activeDestination.ApplyAmazonTransportPayment)
        {
            LIT_AmazonTransportPayment.Text = string.Format("{0} {1}", _activeDestination.AmazonTransportPayment.Value, _activeDestination.Currency);
        }
        else
        {
            LIT_AmazonTransportPayment.Text = "No aplica"; 
        }

        LIT_AmazonTransportPaymentAmountCurrency.Text = _activeDestination.Currency;
        LIT_MinAmazonTransportPaymentAmountCurrency.Text = _activeDestination.Currency;


        

        // Product TOTAL
        LIT_ProductTotalAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.OverallAmountWithTargetReachedInDestinationCurrency, 2).ToString();
        LIT_ProductTotalAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinProductTotalAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.OverallAmountWithTargetReachedInDestinationCurrency, 2).ToString();
        LIT_MinProductTotalAmountCurrency.Text = _activeDestination.Currency;

        LIT_MinTransportPayment.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;
        LIT_TransportPayment.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;
        LIT_MinTransportPayment2.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;
        LIT_TransportPayment2.Text = "+ " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;


        //--------------------------------------------------------------------------------------------------------------------------------------------------//


        // Costes
        LIT_ProductCostHelp.Text = product.Detail.Price.Value + "*" + "(1 - (" + product.Detail.LowPriceLimitPercent.Value + "/ 100))";

        LIT_MinProductCostAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.ProductCostAmount, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MinProductCostAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMinPrice.ProductCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;

        LIT_MaxProductCostAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductCostAmount, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MaxProductCostAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;

        if (_activeDestination.ApplyAmazonCommission)
        {
            LIT_ProductGlobalCostHelp.Text = string.Format("{0}+{1}+{2}+{3}-{4}+((({5}+{6}+{7}+{8}-{8}-{10})/(1-({11}/100)))+{18}-({12}+{13}+{14}+{15}-{16}-{17}))",
            decimal.Round(productPriceResume.ProductCost.ProductCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.ShippingCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.PackingCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(_activeDestination.VariableClosingFee.Value, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.TransportPaymentAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount, 2).ToString(),
            decimal.Round(_activeDestination.VariableClosingFee.Value, 2).ToString(),
            decimal.Round((_activeDestination.AmazonTransportPayment.HasValue) ? _activeDestination.AmazonTransportPayment.Value : 0, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.TransportPaymentAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.ExceptionalPoliciesDiscountAmount, 2).ToString(),
            decimal.Round(_activeDestination.AmazonCommission.Value, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount, 2).ToString(),
            decimal.Round(_activeDestination.VariableClosingFee.Value, 2).ToString(),
            decimal.Round((_activeDestination.AmazonTransportPayment.HasValue) ? _activeDestination.AmazonTransportPayment.Value : 0, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.TransportPaymentAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.ExceptionalPoliciesDiscountAmount, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.CommisionDigitalServiceInSellerCurrency, 2).ToString());
            LIT_ProductGlobalCostHelp.ToolTip = string.Format("{0}+{1}+{2}+{3}-{4}+((({5}+{6}+{7}+{8}-{9}-{10})/(1-({11}/100)))+{18}-({12}+{13}+{14}+{15}-{16}-{17}))",
                "ProductCostAmountInDestinationCurrency",
                "ShippingCostAmountInDestinationCurrency",
                "PackingCostAmountInDestinationCurrency",
                "VariableClosingFee",
                "TransportPaymentAmountInDestinationCurrency",
                "SubtotalProductAmountInDestinationCurrency",
                "ApplyAjustOtherOffersAmount",
                "VariableClosingFee",
                "AmazonTransportPayment",
                "TransportPaymentAmountInDestinationCurrency",
                "ExceptionalPoliciesDiscountAmount",
                "AmazonCommission.Value",
                "SubtotalProductAmountInDestinationCurrency",
                "ApplyAjustOtherOffersAmount",
                "VariableClosingFee",
                "AmazonTransportPayment",
                "TransportPaymentAmountInDestinationCurrency",
                "ExceptionalPoliciesDiscountAmount", 
                "AmazonCommissionDigitalService");
        }
        else
        {
            LIT_ProductGlobalCostHelp.Text = string.Format("{0}+{1}+{2}+{3}-{4}+(({5}+{6}+{7})*({8}/100))+{9}",
            decimal.Round(productPriceResume.ProductCost.ProductCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.ShippingCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.PackingCostAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(_activeDestination.VariableClosingFee.Value, 2).ToString(),
            decimal.Round(productPriceResume.ProductCost.TransportPaymentAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount, 2).ToString(),
            decimal.Round((_activeDestination.AmazonTransportPayment.HasValue) ? _activeDestination.AmazonTransportPayment.Value : 0, 2).ToString(),
            decimal.Round(_activeDestination.AmazonCommission.Value, 2).ToString(),
            decimal.Round(productPriceResume.ProductMinPrice.CommisionDigitalServiceInSellerCurrency, 2).ToString());
            LIT_ProductGlobalCostHelp.ToolTip = string.Format("{0}+{1}+{2}+{3}-{4}+(({5}+{6}+{7})*({8}/100))+{9}",
                "ProductCostAmountInDestinationCurrency",
                "ShippingCostAmountInDestinationCurrency",
                "PackingCostAmountInDestinationCurrency",
                "VariableClosingFee",
                "TransportPaymentAmountInDestinationCurrency",
                "SubtotalProductAmountInDestinationCurrency",
                "ApplyAjustOtherOffersAmount",
                "AmazonTransportPayment",
                "AmazonCommission.Value",
                "AmazonCommissionDigitalService"
                );

        }
        if ((_activeDestination.MaxImportAditionalShippingPrice.HasValue && _activeDestination.MaxImportAditionalShippingPrice.Value > 0) &&
       (_activeDestination.AditionalShippingPrice.HasValue && _activeDestination.AditionalShippingPrice.Value > 0) &&
        (productPriceResume.ProductMinPrice.OverallAmount < _activeDestination.MaxImportAditionalShippingPrice.Value)
       )
        {
            LIT_ProductGlobalCostHelp.Text = LIT_ProductGlobalCostHelp.Text + " +"+ _activeDestination.AditionalShippingPrice.Value;
            LIT_ProductGlobalCostHelp.ToolTip = LIT_ProductGlobalCostHelp.ToolTip + " +AditionalShippingPrice";
        }

            LIT_MinGlobalCostAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmount, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MinGlobalCostAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;

        LIT_MaxGlobalCostAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.OverallCostAmount, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MaxGlobalCostAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMaxPrice.OverallCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;


        LIT_MinProfitAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.ProfitOverProductCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;
        LIT_MaxProfitAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProfitOverProductCostAmount, 2).ToString() + " " + _activeDestination.Currency;

        LBL_Beneficio.Attributes.Add("class", "label label-success");
        if (productPriceResume.ProductMaxPrice.ProfitTargetOverProductCostPercent == _activeDestination.ProfitTarget)
        {
            LBL_Beneficio.Attributes.Add("class", "label label-success");
            LBL_Beneficio.ToolTip = "beneficio Objetivo aplicado";
        }
        else
        {
            if (productPriceResume.ProductMaxPrice.ProfitTargetOverProductCostPercent == _activeDestination.ProfitTargetNoOtherOffers)
            {
                LBL_Beneficio.ToolTip = "Aplicado beneficio Objetivo SIN COMPETENCIA";
                LBL_Beneficio.Attributes.Add("class", "label label-warning");
            }
            else
                LBL_Beneficio.Attributes.Add("class", "label label-info");

        }
        LBL_Beneficio.Text += string.Format(" ({0}%)",productPriceResume.ProductMaxPrice.ProfitTargetOverProductCostPercent.ToString());


        if (_activeDestination.ApplyTax)
        {
            if (_activeDestination.AmazonTransportPayment.HasValue)
            {
                if (_activeDestination.ApplyRetribucionShippingTax && _activeDestination.DefaultRetribucionShippingTax.HasValue && _activeDestination.DefaultRetribucionShippingTax.Value > 0)
                {
                    LIT_BenefitPercentHelp.Text = string.Format("(({0}/(1+({1}/100)))-{2})+({3} / (1 + ({4} / 100)))", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(), decimal.Round(product.Detail.Tax.Value, 2), decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2), decimal.Round(_activeDestination.AmazonTransportPayment.Value, 2), decimal.Round(_activeDestination.DefaultRetribucionShippingTax.Value, 2));//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                    LIT_BenefitPercentHelp.ToolTip = string.Format("(({0}/(1+({1}/100)))-{2})+({3} / (1 + ({4} / 100)))", "Total", "product.Detail.Tax", "Total Costes", "DefaultRetribucionShippingTax", "");//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                }
                else
                {
                    LIT_BenefitPercentHelp.Text = string.Format("(({0}/(1+({1}/100)))-{2})+{3}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(), decimal.Round(product.Detail.Tax.Value, 2), decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2), decimal.Round(_activeDestination.AmazonTransportPayment.Value, 2));//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                    LIT_BenefitPercentHelp.ToolTip = string.Format("(({0}/(1+({1}/100)))-{2})+{3}", "Total", "product.Detail.Tax", "Total Costes", "AmazonTransportPayment");//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                }
            }
            else
            {
                LIT_BenefitPercentHelp.Text = string.Format("({0}/(1+({1}/100)))-{2}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(), decimal.Round(product.Detail.Tax.Value, 2), decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2));//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                LIT_BenefitPercentHelp.ToolTip = string.Format("({0}/(1+({1}/100)))-{2}", "Total", "product.Detail.Tax", "Total Costes");//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
            }
        }
        else
        {
            if (_activeDestination.AmazonTransportPayment.HasValue)
            {
                LIT_BenefitPercentHelp.Text = string.Format("({0}-{1})+{2}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(),decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2), decimal.Round(_activeDestination.AmazonTransportPayment.Value, 2));//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                LIT_BenefitPercentHelp.ToolTip = string.Format("({0}-{1})+{2}", "Total", "Total Costes", "AmazonTransportPayment");//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
            }
            else
            {
                LIT_BenefitPercentHelp.Text = string.Format("({0}-{1}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(), decimal.Round(productPriceResume.ProductMinPrice.OverallCostAmountInDestinationCurrency, 2));//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
                LIT_BenefitPercentHelp.ToolTip = string.Format("({0}-{1}", "Total", "Total Costes");//productPriceResume.ProductMinPrice.OverallAmount + " / (1 + (" + product.Detail.Tax.Value + "/ 100))";
            }

        }

        LIT_MinBenefitPercent.Text = decimal.Round(productPriceResume.ProductMinPrice.ProfitOverProductCostPercent, 2).ToString();
        LIT_MaxBenefitPercent.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProfitOverProductCostPercent, 2).ToString();

        if (_activeDestination.ApplyProfitTarget)
        {
            if (productPriceResume.ProductMinPrice.AmountNeededToGetProfitTarget < 0)
            {
                LIT_CoeficienteCorrectivo.Text = LIT_CoeficienteCorrectivo.Text + " NO APLICA";
                LIT_CoeficienteCorrectivo.ToolTip = "Si el coeficiente correctivo es negativo, NO APLICA a los cálculos";
                LIT_CoeficienteCorrectivo.CssClass = "label label-success";

            }

            LIT_ProfitAmountTargetHelp.Text = productPriceResume.ProductCost.ProductCostAmount + "*" + "(" + productPriceResume.ProductMinPrice.ProfitTargetOverProductCostPercent + "/ 100)";

            LIT_MinProfitAmountTarget.Text = decimal.Round(productPriceResume.ProductMinPrice.ProfitTargetOverProductCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;
            LIT_MaxProfitAmountTarget.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProfitTargetOverProductCostAmountInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;

            LIT_MinProfitPercentTarget.Text = decimal.Round(productPriceResume.ProductMinPrice.ProfitTargetOverProductCostPercent, 2).ToString();
            LIT_MaxProfitPercentTarget.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProfitTargetOverProductCostPercent, 2).ToString();

            LBL_ApplyProfitCorrection.Text = string.Format("(({0}-{1})/(1-({2}/100)))/(1-({3}/100))",
                    decimal.Round(productPriceResume.ProductMinPrice.ProfitTargetOverProductCostAmountInDestinationCurrency, 2).ToString(),
                    decimal.Round(productPriceResume.ProductMinPrice.ProfitOverProductCostAmountInDestinationCurrency, 2).ToString(),
                    decimal.Round(((_activeDestination.ApplyTax) ? product.Detail.Tax.Value : 0), 2),
                    _activeDestination.AmazonCommission.Value);
                //LBL_ApplyProfitCorrection.ToolTip = string.Format("(((Total costes  + benefico objetivo )*(1 + (impuestos/ 100)) )-total actual) - Retribución envío Amazon");
                LBL_ApplyProfitCorrection.ToolTip = string.Format("(({0}-{1})/(1-({2}/100)))/(1-({3}/100))",
                                    "benefico objetivo",
                                    "benefico real",
                                    "Tax",
                                    "AmazonCommission");


            LIT_MinAmountNeededToGetTarget.Text = decimal.Round(productPriceResume.ProductMinPrice.AmountNeededToGetProfitTarget, 2).ToString() + " " + _activeSeller.Currency;
            LIT_MinAmountNeededToGetTargetInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMinPrice.AmountNeededToGetProfitTargetInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;

            LIT_MaxAmountNeededToGetTarget.Text = decimal.Round(productPriceResume.ProductMaxPrice.AmountNeededToGetProfitTarget, 2).ToString() + " " + _activeSeller.Currency;
            LIT_MaxAmountNeededToGetTargetInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMaxPrice.AmountNeededToGetProfitTargetInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency;


            LIT_MinTargetProductTotalAmountHelp.Text = string.Format("{0} + {1}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString(), decimal.Round(productPriceResume.ProductMinPrice.AmountNeededToGetProfitTarget, 2).ToString());
            LIT_MinTargetProductTotalAmountHelp.ToolTip = string.Format("Total + coeficiente correctivo");
        }
        else
        {
            LIT_ProfitAmountTargetHelp.Text = string.Format("El mercado {0} NO aplica beneficio objetivo", _activeDestination.Name);

            LIT_MinProfitAmountTarget.Text = "-";
            LIT_MaxProfitAmountTarget.Text = "-";

            LIT_MinProfitPercentTarget.Text = "";
            LIT_MaxProfitPercentTarget.Text = "";

            LBL_ApplyProfitCorrection.Text = string.Format("El mercado {0} NO aplica beneficio objetivo", _activeDestination.Name);

            LIT_MinAmountNeededToGetTarget.Text = "-";
            LIT_MinAmountNeededToGetTargetInDestinationCurrency.Text = "-";

            LIT_MaxAmountNeededToGetTarget.Text = "-";
            LIT_MaxAmountNeededToGetTargetInDestinationCurrency.Text = "-";

            LIT_MinTargetProductTotalAmountHelp.Text = string.Format("{0}", decimal.Round(productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency, 2).ToString());
            LIT_MinTargetProductTotalAmountHelp.ToolTip = string.Format("Total,  no se suma el coeficiente correctivo al no haber beneficio objetivo en el mercado {0}", _activeDestination.Name);
        }




        LIT_MinTargetProductTotalAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.OverallAmountWithTargetReached, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MinTargetProductTotalAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMinPrice.OverallAmountWithTargetReachedInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency; ;

        LIT_MaxTargetProductTotalAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.OverallAmountWithTargetReached, 2).ToString() + " " + _activeSeller.Currency;
        LIT_MaxTargetProductTotalAmountInDestinationCurrency.Text = decimal.Round(productPriceResume.ProductMaxPrice.OverallAmountWithTargetReachedInDestinationCurrency, 2).ToString() + " " + _activeDestination.Currency; ;


        // Exceptional repricing policies
        if (_activeDestination.ApplyExceptionalRepricingPolicies)
        {
            decimal exceptionalDiscountAmount = 0;



            if (productPriceResume.HasCompetitionAndNoOrders)
            {
                exceptionalDiscountAmount = _activeDestination.ExceptionalDiscountAmount.Value;

                LIT_ExceptionalDiscountAmount.Text = string.Format("-{0} {1} de dto. por disponer de competencia y no de ventas en los últimos {2} días", exceptionalDiscountAmount.ToString("F2"), _activeDestination.Currency, _activeDestination.ExceptionalDaysWithoutSales);
                LIT_MinExceptionalDiscountAmount.Text = "-" + exceptionalDiscountAmount.ToString("F2");
                LIT_MaxExceptionalDiscountAmount.Text = "-" + exceptionalDiscountAmount.ToString("F2");

            }
            else
            {
                PNL_ExceptionalPoliciesDiscount.Visible = false;

                LIT_ExceptionalDiscountAmount.Text = "No aplica";
                LIT_MinExceptionalDiscountAmount.Text = "- 0,00";
                LIT_MaxExceptionalDiscountAmount.Text = "- 0,00";
            }
        }
        else
        {
            PNL_ExceptionalPoliciesDiscount.Visible = false;

            LIT_ExceptionalDiscountAmount.Text = "No aplica";
            LIT_MinExceptionalDiscountAmount.Text = "- 0,00";
            LIT_MaxExceptionalDiscountAmount.Text = "- 0,00";
        }

        LIT_MinExceptionalDiscountAmountCurrency.Text = _activeDestination.Currency;
        LIT_MaxExceptionalDiscountAmountCurrency.Text = _activeDestination.Currency;



        //PNL_ApplyAjustOtherOffers
        if (_activeDestination.ApplyAjustOtherOffers)
        {
            decimal ApplyAjustOtherOffersAmount = 0;
            ApplyAjustOtherOffersAmount = _activeDestination.ApplyAjustOtherOffersAmount.Value;
            if(product.LowPrice.Value+product.LowPriceShippingCost<= productPriceResume.ProductMinPrice.OverallAmountInDestinationCurrency + _activeDestination.AmazonTransportPayment)
                LIT_AjusteOhterOffers.Text = string.Format("Precio de la competencia es {0} + {1} < {2}+{3} No aplica la subida", product.LowPrice.Value.ToString("F2"), product.LowPriceShippingCost.Value.ToString("F2"), productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency.ToString("F2"), _activeDestination.AmazonTransportPayment);
            else
                LIT_AjusteOhterOffers.Text = string.Format("Precio de la competencia es {0} + {1} > {2}+{3} se sube el precia hasta {4} {5} menos ({6})", product.LowPrice.Value.ToString("F2"), product.LowPriceShippingCost.Value.ToString("F2"), productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency.ToString("F2"), _activeDestination.AmazonTransportPayment, _activeDestination.ApplyAjustOtherOffersAmount.Value.ToString("F2"), _activeDestination.Currency, (productPriceResume.ProductMinPrice.SubtotalProductAmountInDestinationCurrency + _activeDestination.AmazonTransportPayment+ productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount).Value.ToString("F2"));
            LIT_MinAjusteOhterOffers.Text = productPriceResume.ProductMinPrice.ApplyAjustOtherOffersAmount.ToString("F2");
            LIT_MaxAjusteOhterOffers.Text = productPriceResume.ProductMaxPrice.ApplyAjustOtherOffersAmount.ToString("F2");
            LIT_MinAjusteOhterOffersCurrency.Text = _activeDestination.Currency;
            LIT_MaxAjusteOhterOffersCurrency.Text = _activeDestination.Currency;

        }
        else
        {
            PNL_ApplyAjustOtherOffers.Visible = false;

            LIT_AjusteOhterOffers.Text = "No aplica";
            LIT_MinAjusteOhterOffers.Text = " 0,00";
            LIT_MaxAjusteOhterOffers.Text = " 0,00";
            LIT_MinAjusteOhterOffersCurrency.Text = _activeDestination.Currency;
            LIT_MaxAjusteOhterOffersCurrency.Text = _activeDestination.Currency;
        }

        // PNL_AditionalShippingCost
        if (_activeDestination.ApplyAditionalShippingPrice)
        {
            if ((_activeDestination.MaxImportAditionalShippingPrice.HasValue && _activeDestination.MaxImportAditionalShippingPrice.Value > 0) &&
                   (_activeDestination.AditionalShippingPrice.HasValue && _activeDestination.AditionalShippingPrice.Value > 0) &&
                   (productPriceResume.ProductMinPrice.OverallAmount < _activeDestination.MaxImportAditionalShippingPrice.Value)
                   )
            {
                PNL_AditionalShippingCost.Visible = true;

                LIT_AditionalShippingCost.Text = _activeDestination.AditionalShippingPrice.Value.ToString("F2") + " " + _activeDestination.Currency;
                LIT_MaxImportAditionalShippingPrice.Text = _activeDestination.MaxImportAditionalShippingPrice.Value.ToString("F2") + " " + _activeDestination.Currency;

                LIT_MinAditionalShippingCostAmount.Text = _activeDestination.AditionalShippingPrice.Value.ToString("F2");
                LIT_MinAditionalShippingCostAmountCurrency.Text = _activeDestination.Currency;
                LIT_MaxAditionalShippingCostAmount.Text = _activeDestination.AditionalShippingPrice.Value.ToString("F2");
                LIT_MaxAditionalShippingCostAmountCurrency.Text = _activeDestination.Currency;
            }
            else
            {
                PNL_AditionalShippingCost.Visible = false;
            }
        }else
        {
            PNL_AditionalShippingCost.Visible = false;
        }

    }


    protected void Reflection(ProductPriceResume resume)
    {
        Type t = resume.ProductMinPrice.GetType();
        System.Reflection.PropertyInfo[] properties = t.GetProperties();

        string output = string.Empty;

        output = "<table>";

        foreach (System.Reflection.PropertyInfo p in properties)
        {
            output += string.Format("<tr><td>{0}</td><td>{1}</td></tr>", p.Name, p.GetValue(resume.ProductMinPrice, null).ToString());


        }

        output += "</table>";


        Response.Write(output);
        Response.End();
    }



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

                Label LBL_Bloqueado = (Label)e.Row.FindControl("LBL_Bloqueado");




                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                LBL_Sku.Text = provider.Sku;
                //LBL_SellerID.Text = provider.SellerId.ToString();
                //LBL_ProviderID.Text = provider.ProviderId.ToString();
                LBL_LowPriceLlimitPercet.Text = provider.LowPriceLimitPercent.ToString();
                LBL_Quantity.Text = provider.Quantity.ToString();
                //LBL_CreationDate.Text = provider.CreationDate.ToString();
                LBL_LastModifcationDate.Text = provider.LastModificationDate.ToString();
                LBL_Provider.Text = provider.Provider;

                ProviderBLL providerbll = new ProviderBLL();
                Provider p=providerbll.Get(provider.ProviderId);
                if (p.Blocked)
                {
                    LBL_Bloqueado.Attributes.Add("class", "label label-important");
                    LBL_Bloqueado.ToolTip = "Proveedor BLOQUEADO";
                    LBL_Bloqueado.Text = "Bloqueado";
                    e.Row.ToolTip = "Proveedor BLOQUEADO";

                }

                //ProductBLL productBll = new ProductBLL(_activeUser.Seller, _activeDestination);
                //Product product = productBll.Get(provider.Sku);
                //if(product!=null)
                //    LBL_Price.Text = product.Detail.Price.ToString();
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


    private void CargarProveedores(string sku)
    {
        ProductProviderBLL bll = new ProductProviderBLL();

        List<ProductProvider> resultados = bll.ListBySku(_activeSeller.Id, sku);

        if (resultados == null || resultados.Count == 0)
        {
            Notificador.Mostrar("El producto no dispone de Ningun Proveedor Asociado/a>.");
            GRD_Proveedores.DataSource = null;
            GRD_Proveedores.DataBind();
            PNL_Results.Visible = false;
        }
        else
        {
            GRD_Proveedores.DataSource = resultados;
            GRD_Proveedores.DataBind();

            MakeAccessible(GRD_Proveedores);
            ActivarCheckBoxSeleccionarFilas(GRD_Proveedores);

            ActualizarResumenTotales(resultados.Count);
        }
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

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
    }
}


