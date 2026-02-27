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
using System.Diagnostics;

public partial class ListProducts : System.Web.UI.Page
{
    string strTiempo = string.Empty;
    private int totalMejorPrecio;
    
    private int pagina = 0;
    
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    private Destination _activeDestination
    {
        get { return (Destination)Session["ActiveDestination"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        // Paginador
        PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

        if (!Page.IsPostBack)
        {

            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }


            ConfigurarFormulario();

            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los producto de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            //Buscar(string.Empty, null, string.Empty, this.pagina);
        }
    }

    #region EVENTOS

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Product product = (Product)e.Row.DataItem;
            
            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                HyperLink LNK_Sku = (HyperLink)e.Row.FindControl("LNK_Sku");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_ConditionType = (Label)e.Row.FindControl("LBL_ConditionType");
                Label LBL_SubConditionType = (Label)e.Row.FindControl("LBL_SubConditionType");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");
                Label LBL_ShippingWeight = (Label)e.Row.FindControl("LBL_ShippingWeight");
                Label LBL_ShippingCosts = (Label)e.Row.FindControl("LBL_ShippingCosts");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");

                Label LBL_OrderCount = (Label)e.Row.FindControl("LBL_OrderCount");
                Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");
                Label LBL_PrecioOriginal = (Label)e.Row.FindControl("LBL_PrecioOriginal");
                Label LBL_Precio = (Label)e.Row.FindControl("LBL_Precio");
                Label LBL_PrecioLimite = (Label)e.Row.FindControl("LBL_PrecioLimite");
                Label LBL_PrecioMax = (Label)e.Row.FindControl("LBL_PrecioMax");
                Label LBL_LowPriceLimitPercent = (Label)e.Row.FindControl("LBL_LowPriceLimitPercent");
                Label LBL_PrecioBarato = (Label)e.Row.FindControl("LBL_PrecioBarato");
                Label LBL_LastUpdateLowPrice = (Label)e.Row.FindControl("LBL_LastUpdateLowPrice");
                Label LBL_LastUpdateStandardPrice = (Label)e.Row.FindControl("LBL_LastUpdateStandardPrice");
                ImageButton IMG_Refresh = (ImageButton)e.Row.FindControl("IMG_Refresh");
                //CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                HyperLink HPL_SearchOnAmazon = (HyperLink)e.Row.FindControl("HPL_SearchOnAmazon");

                //Label LBL_PrecioSimul = (Label)e.Row.FindControl("LBL_PrecioSimul");
                //Label LBL_PrecioLimiteSimul = (Label)e.Row.FindControl("LBL_PrecioLimiteSimul");
                //Label LBL_PrecioMaxSimul = (Label)e.Row.FindControl("LBL_PrecioMaxSimul");


                HPL_SearchOnAmazon.NavigateUrl = "http://www." + _activeDestination.Name + "/s/k=" +
                                                 product.Sku;
                HPL_SearchOnAmazon.ToolTip = "Ver producto en " + _activeDestination.Name;

                switch (product.State)
                {
                    case Constants.ProductStates.ACTIVE:
                        {

                            if (product.Detail.Quantity > 0)
                            {
                                LBL_Estado.Text = "Publicado";
                                LBL_Estado.CssClass = "label label-success";

                                if (!string.IsNullOrEmpty(product.AmazonResponseError))
                                {
                                    LBL_Estado.Attributes.Add("title", product.AmazonResponseError);
                                    LBL_Estado.Text += "*";
                                }
                            }
                            else
                            {
                                LBL_Estado.Text = "Publicado sin stock";
                                LBL_Estado.CssClass = "label label-info";

                                if (!string.IsNullOrEmpty(product.AmazonResponseError))
                                {
                                    LBL_Estado.Attributes.Add("title", product.AmazonResponseError);
                                    LBL_Estado.Text += "*";
                                }
                            }
                            break;
                        }
                    case Constants.ProductStates.INACTIVE:
                        {
                            if (product.AmazonResponseError != null && product.AmazonResponseError != string.Empty)
                            {
                                LBL_Estado.Attributes.Add("title", product.AmazonResponseError);

                                if (product.AmazonResponseError.Contains("Warning"))
                                {

                                    LBL_Estado.Attributes.Add("class", "label label-warning");
                                }
                                else
                                {

                                    LBL_Estado.Attributes.Add("class", "label label-important");
                                }
                            }
                            else
                            {
                                LBL_Estado.Attributes.Add("class", "label label-info");
                                LBL_Estado.Attributes.Add("title", "El producto aun no se ha notificado a Amazon");
                            }

                            LBL_Estado.Text = "No publicado";

                            break;
                        }
                }
                //stopwatch.Stop();
                //TimeSpan tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format(" GRD_Libros_RowDataBound: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();
              //  muestraAlertas(product, e);

                //stopwatch.Stop();
                //tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format(" muestraAlertas: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();

                LBL_Name.Text = Functions.CutString(product.Detail.Name, 25, true);
                LBL_Name.ToolTip = product.Detail.Name;
                LBL_Provider.Text = product.Detail.Provider;
                LBL_Quantity.Text = product.Detail.Quantity.ToString();
                LBL_PrecioOriginal.Text = product.Detail.Price.ToString() + " " + _activeUser.Seller.Currency;

                // Comisiones de proveedor

                //Provider provider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

                //if (provider != null && provider.Commission.HasValue)
                //{
                //    LBL_PrecioOriginal.ToolTip = string.Format("Producto con comision de proveedor del {0}%.",
                //        provider.Commission.Value.ToString());
                //    LBL_PrecioOriginal.Attributes.Add("style", "border-bottom: 1px dotted #ba0000");
                //}
                //stopwatch.Stop();
                //tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format("  Comisiones de proveedor: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();


                switch (product.ConditionType)
                {
                    case Constants.ConditionTypes.New:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.NewString;
                            break;
                        }
                    case Constants.ConditionTypes.Used:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.UsedString;
                            break;
                        }
                    default:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.NewString;
                            break;
                        }
                }

                switch (product.SubConditionType)
                {
                    case Constants.SubConditionTypes.New:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.NewString;
                            break;
                        }
                    case Constants.SubConditionTypes.Mint:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.MintString;
                            break;
                        }
                    default:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.NewString;
                            break;
                        }
                }



                LNK_Sku.Text = product.Sku;
                LNK_Sku.NavigateUrl = "ProductCost.aspx?sku=" + product.Sku;
                LNK_Sku.ToolTip = "Pulse para acceder al conjunto de proveedores de este libro";

                if (product.LowPrice != null)
                {
                    LBL_PrecioBarato.Text = product.LowPrice.ToString() + " " + _activeDestination.Currency;

                    if (product.LastUpdateLowPriceDate.HasValue)
                    {
                        LBL_PrecioBarato.ToolTip = string.Format("Fecha actualizacion {0}",
                            product.LastUpdateLowPriceDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                }

                if (product.StandardPrice != null)
                {
                    // Se suma la retribucion por transporte al precio final para que tanto nuestro como el de amazon contemplen los gastos de envio
                    LBL_Precio.Text =
                         (product.StandardPrice.Value + _activeDestination.AmazonTransportPayment.Value).ToString() + " " +
                        _activeDestination.Currency;
                    //LBL_Precio.Text = product.StandardPrice.ToString() + " " + _activeDestination.Currency;

                    LBL_Precio.ToolTip = string.Format("{0} + {1} {2}", product.StandardPrice.Value, _activeDestination.AmazonTransportPayment.Value, _activeDestination.Currency);

                    if (product.LastUpdateStandardPriceDate.HasValue)
                    {
                        LBL_Precio.ToolTip += string.Format(" Fecha actualización {0}",
                            product.LastUpdateStandardPriceDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                }

                //KeyValuePair<decimal?,decimal?>shippingWeight = ShippingCostsBLL.GetWeights(product, _activeUser.Seller, _activeDestination);
                decimal? peso = 0;
                decimal? pesoPaquete = 0;
                    if (product.Detail.Weight != null)
                    {
                        peso = product.Detail.Weight;
                        LBL_Weight.Attributes.Add("class", "label label-warning");
                        LBL_Weight.Attributes.Add("title", "El peso de envio se obtiene de amazon, puede NO ser la fuente mas fiable");
                    }
                    if (product.Detail.ShippingWeight != null) 
                    {
                        pesoPaquete = product.Detail.ShippingWeight;

                    }
                    else
                    {
                        if (product.Detail.Weight != null)
                        {
                            Seller seller = new SellerBLL().GetSeller(product.Detail.SellerID);
                            pesoPaquete = (product.Detail.Weight + seller.PackageWeight);
                        }

                    }

                LBL_Weight.Text = peso.ToString();
                LBL_ShippingWeight.Text = pesoPaquete.ToString();
                if (peso > pesoPaquete)
                {
                    LBL_ShippingWeight.Attributes.Add("class", "label label-warning");
                    LBL_ShippingWeight.Attributes.Add("title", "El peso de envio no debe ser menor que el peso del producto");
                }

                IMG_Refresh.CommandArgument = product.Sku;
                //CHK_Seleccion.Attributes.Add("ID", product.Sku);

                if (product.StandardPrice <= product.LowPrice)
                {
                    LBL_Precio.CssClass = "label label-success";
                    totalMejorPrecio++;
                }
                else
                {
                    if (product.StandardPrice != null)
                    {
                        LBL_Precio.CssClass = "label label-important";
                    }
                }

                if (product.LastUpdateLowPriceDate != null)
                {
                    LBL_LastUpdateLowPrice.Text = product.LastUpdateLowPriceDate.Value.ToShortDateString() + " " +
                                                  product.LastUpdateLowPriceDate.Value.ToShortTimeString();
                    LBL_LastUpdateLowPrice.Attributes.Add("style", "font-size: 9px;");
                }

                //if (product.LastUpdateStandardPriceDate != null)
                //{
                //    LBL_LastUpdateStandardPrice.Text = product.LastUpdateLowPriceDate.Value.ToShortDa9884768899004teString() + " " + product.LastUpdateLowPriceDate.Value.ToShortTimeString();
                //    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");
                //}

                if (product.LastProcessingDate != null)
                {
                    LBL_LastUpdateStandardPrice.Text = product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");

                    LBL_LastUpdateStandardPrice.ToolTip = string.Format("Fecha actualizacion producto {0}",
                        product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                }

                decimal precioLimite;

                decimal shippingCosts;

                //if (product.ShippingCost != null)
                //{
                //    shippingCosts = product.ShippingCost.Value;
                //}
                //else
                //{
                //stopwatch.Stop();
                //tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format("  Pesos: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();


                //shippingCosts = ShippingCostsBLL.GetShippingCosts(product, _activeUser.Seller, _activeDestination);
                ////}

                //LBL_ShippingCosts.Text = shippingCosts.ToString() + " EUR";

                //stopwatch.Stop();
                //tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format("  ShippingCostsBLL: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();

                //#region Nueva version con objetivo de beneficio

                ////Provider productProvider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

                //ProductPriceResumeBLL productPriceResumeBLL = new ProductPriceResumeBLL();

                //ProductPriceResume productPriceResume = productPriceResumeBLL.Calculate(product, _activeDestination);

                ////decimal? mySalePrice;
                //decimal? myMinPrice= productPriceResume.ProductMinPrice.OverallAmountWithTargetReachedInDestinationCurrency;
                //decimal? myMaxPrice= productPriceResume.ProductMaxPrice.OverallAmountWithTargetReachedInDestinationCurrency;
                //LBL_PrecioLimite.Text = (myMinPrice.HasValue?myMinPrice.Value:product.MinimunPrice) + " " + _activeDestination.Currency; 
                //LBL_PrecioMax.Text = (myMaxPrice.HasValue ? myMaxPrice.Value : product.MaximunPrice) + " " + _activeDestination.Currency;
                //if ((myMinPrice.HasValue) && (product.MinimunPrice != myMinPrice.Value))
                //{
                //    LBL_PrecioLimite.CssClass = "label label-important";
                //    LBL_PrecioLimite.ToolTip = string.Format("Existe diferencia entre el valor minimo actual ({0}) y el almacenado en bbdd ({1})", myMinPrice.Value, product.MinimunPrice);
                //}
                //if ((myMaxPrice.HasValue) && (product.MaximunPrice != myMaxPrice.Value))
                //{
                //    LBL_PrecioMax.CssClass = "label label-important";
                //    LBL_PrecioMax.ToolTip = string.Format("Existe diferencia entre el valor minimo actual ({0}) y el almacenado en bbdd ({1})", myMaxPrice.Value, product.MaximunPrice);
                //}

                LBL_PrecioLimite.Text = product.MinimunPrice + " " + _activeDestination.Currency; 
                LBL_PrecioMax.Text = product.MaximunPrice + " " + _activeDestination.Currency;

                //#endregion

                //stopwatch.Stop();
                //tiempoTranscurrido = stopwatch.Elapsed;
                //strTiempo += string.Format("  ProductPriceResumeBLL: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                //stopwatch.Start();



                if (!_activeDestination.ApplyDefaultLowPriceLimitPercent)
                {
                    LBL_LowPriceLimitPercent.Text = product.Detail.LowPriceLimitPercent.Value.ToString("F2") + " %";
                }
                else
                {
                    LBL_LowPriceLimitPercent.Text =
                        _activeDestination.DefaultLowPriceLimitPercent.Value.ToString("F2") + " %";
                }

                LBL_LowPriceLimitPercent.Attributes.Add("style", "font-size: 9px;");

                //if (_activeDestination.ApplyExceptionalRepricingPolicies)
                //{

                //    int orderCount;

                //    if (OrderBLL.ExistOrdersBySkuAndDateRange(product.Sku, _activeDestination.ExceptionalDaysWithoutSales.Value, out orderCount, _activeUser.Seller.Id,
                //        _activeDestination.Id))
                //    {
                //        LBL_OrderCount.ToolTip = string.Format("{0} pedidos en los últimos {1} día/s",
                //            orderCount.ToString(),
                //            _activeDestination.ExceptionalDaysWithoutSales.ToString());
                //        LBL_OrderCount.Text = orderCount.ToString();
                //        LBL_OrderCount.CssClass = "badge badge-success";



                //    }
                //    else
                //    {
                //        LBL_OrderCount.Text = "0";
                //        LBL_OrderCount.ToolTip = string.Format("No hay pedidos en los últimos {1} día/s",
                //            orderCount.ToString(),
                //            _activeDestination.ExceptionalDaysWithoutSales.ToString());


                //        if (product.LowPrice != null && product.LowPrice > 0)
                //        {
                //            // El producto no tiene ventas y si tiene competencia
                //            // Se resalta en el valor de precio suelo que se ha aplicado el repricing excepcional
                //            LBL_PrecioLimite.Attributes.Add("style", "border-bottom: 1px dotted red");
                //            LBL_PrecioLimite.ToolTip =
                //                string.Format(
                //                    "Se reduce el precio suelo en {0} {1} por disponer de competencia y no de ventas en los últimos {2} días",
                //                    _activeDestination.ExceptionalDiscountAmount.Value.ToString("F2"),
                //                    _activeDestination.Currency, _activeDestination.ExceptionalDaysWithoutSales.Value);
                //        }
                //    }
                //}
                //else
                //{
                    // Se oculta la columna de ventas
                    e.Row.Cells[14].Visible = false;
                //}
                stopwatch.Stop();
                TimeSpan tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  : Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();
                //Notificador.Mostrar(strTiempo);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    private  void muestraAlertas(Product product, GridViewRowEventArgs e)
    {
        #region precioFijo
        Label LBL_PrecioFijo = (Label)e.Row.FindControl("LBL_PrecioFijo");
        List<string> listDestinations = Configuration.GetValue("listDestinations").ToString().Split(';').ToList();
        if (!listDestinations.Contains(_activeDestination.Id.ToString()))
        {
            LBL_PrecioFijo.Visible = false;
        }
        else
        {
            AmazonRepricingClasses.WSIsbnCentral.WS_TipoPrecio tipoPrecio = Functions.getPrecioFijo(product, _activeDestination);
            if (tipoPrecio.TipoPrecio==Constants.TipoPrecioNav.PrecioFijo)
            {
                if(tipoPrecio.Precio.HasValue)
                    LBL_PrecioFijo.Text = string.Format("Precio fijo({0})", tipoPrecio.Precio.Value);
                else
                    LBL_PrecioFijo.Text = string.Format("Precio fijo (No disponible en isbnCentral)");
                LBL_PrecioFijo.CssClass = "label label-warning";
                LBL_PrecioFijo.ToolTip = "El isbn se considera de precio fijo por NO aparecer en isbncentral.libros_de_texto";
            }
            else
            {
                LBL_PrecioFijo.Text = "Precio Libre";
                LBL_PrecioFijo.CssClass = "label label-info";
                LBL_PrecioFijo.ToolTip = "El isbn se considera de precio libre por aparecer en isbncentral.libros_de_texto";
            }
        }

        #endregion precioFijo
        #region listanegra
        Label LBL_ListaNegra = (Label)e.Row.FindControl("LBL_ListaNegra");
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
        #endregion listanegra
        #region EnAlerta
        Label LBL_EnAlerta = (Label)e.Row.FindControl("LBL_EnAlerta");
        ProviderPriceAlertBLL alertBLL = new ProviderPriceAlertBLL();
        List<ProviderPriceAlert> alertList = alertBLL.Get(product.Sku);
        if((alertList!=null)&&(alertList.Count>0))
        {
            LBL_EnAlerta.Visible = true;
            string strProviders = String.Join(", ", alertList.Select(o => o.ProviderName).ToArray());
            LBL_EnAlerta.Text = "Alerta de precio en " + strProviders;
            LBL_EnAlerta.CssClass = "label label-important";
            LBL_EnAlerta.ToolTip = "El producto se encuentra almacenado con alertas de precio para los proveedores, " + strProviders;
        }
        else
        {
            LBL_EnAlerta.Visible = false;
        }
        #endregion EnAlerta
        #region Incompleto
        Label LBL_Incompleto = (Label)e.Row.FindControl("LBL_Incompleto");
        ProductIncompleteDetailBLL bll = new ProductIncompleteDetailBLL();
        List<ProductIncompleteDetail> resultados = bll.Search(product.Sku,"", _activeDestination.SellerID);
        if ((resultados != null) && (resultados.Count > 0))
        {
            LBL_Incompleto.Visible = true;
            string strProviders = String.Join(", ", resultados.Select(o => o.Provider).Distinct().ToArray());
            LBL_Incompleto.Text = "Incompleto en " + strProviders;
            LBL_Incompleto.CssClass = "label label-important";
            LBL_Incompleto.ToolTip = "El producto se encuentra Incompleto para los siguientes proveedores: " + strProviders;
        }
        else
        {
            LBL_Incompleto.Visible = false;
        }
        #endregion Incompleto
        #region EnAlertaTAX
        Label LBL_EnAlertaTAX = (Label)e.Row.FindControl("LBL_EnAlertaTAX");
        List<string> listDestinationsAlert = Configuration.GetValue("listDestinations").ToString().Split(';').ToList();
        if (!listDestinationsAlert.Contains(_activeDestination.Id.ToString()))
        {
            LBL_EnAlertaTAX.Visible = false;
        }
        else
        {
            ProductTaxBLL alertTaxBLL = new ProductTaxBLL();
            ProductTax alertTaxList = alertTaxBLL.ListAlertas(product.Sku).FirstOrDefault();
            if ((alertTaxList != null) && (alertTaxList.Alertas.Count > 0))
            {
                LBL_EnAlertaTAX.Visible = true;
                string strProviders = String.Join(", ", alertTaxList.Alertas.Select(o => o.Provider).ToArray());
                LBL_EnAlertaTAX.Text = "Alerta de IVA en " + strProviders;
                LBL_EnAlertaTAX.CssClass = "label label-important";
                LBL_EnAlertaTAX.ToolTip = "El producto se encuentra almacenado con alertas de IVA para los proveedores, " + strProviders;
            }
            else
            {
                LBL_EnAlertaTAX.Visible = false;
            }
        }
        #endregion
    }

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            if (TXT_BuscadorCriterios.Text.Trim().Length < 3)
            {
                Notificador.Mostrar("Introduce algún criterio de búsqueda para acotar los resultados. ");
                return;
            }

            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerProveedorSeleccionado(), 0);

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


            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerProveedorSeleccionado(), 0);

            //ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);

            //if (DDL_FiltroEstado.SelectedValue == "-1")
            //{
            //    CargarListado(0);
            //    return;
            //}

            //List<Product> resultados = bll.ListAll(int.Parse(DDL_FiltroEstado.SelectedValue));


            //if (resultados == null || resultados.Count == 0)
            //{
            //    Notificador.Mostrar("No existe ningún Libro para el filtro seleccionado");
            //}
            //else
            //{
            //    GRD_Libros.DataSource = resultados;
            //    GRD_Libros.DataBind();

            //    MakeAccessible(GRD_Libros);
            //    ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            //    ActualizarResumenTotales(resultados);
            //}
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void BTN_BorrarSeleccionado_Click(object sender, EventArgs e)
    {
        try
        {
            Notificador.Mostrar("La opción de borrado de productos no esta disponible.");
            return;


            int filasModificadas = BorrarFilasSeleccionadas(GRD_Libros);

            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se han eliminado " + filasModificadas + " Libro/s correctamente.");
            }
            else
            {
                Notificador.Mostrar("Seleccione las filas que desea borrar antes de pulsar el boton Borrar Seleccionados.");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();
        
        if (e.CommandName == "Simulate")
        {
            try
            {
                LIT_ModalSimulationDestination.Text = _activeDestination.Name;
                LIT_SimulationModalSku.Text = sku;

                decimal? mySalePrice;
                decimal? myMinPrice;
                decimal? myMaxPrice;
                decimal? amazonSalePrice;
                decimal? amazonShippingCost;


                GetSimulation(sku, out amazonSalePrice, out amazonShippingCost, out mySalePrice, out myMinPrice, out myMaxPrice);

                if (mySalePrice == null)
                {
                    // El producto no se encuentra en el catalogo del vendedor
                    LBL_ModalSimulationAmazonPrice.Text = "El producto no esta disponible en su catálogo";
                    LBL_ModalSimulationAmazonPrice.CssClass = "label label-important";
                }
                else
                {
                    if (amazonSalePrice == null || amazonSalePrice == 0)
                    {
                        // No disponemos de informacion de competencia de Amazon.
                        Product product = new ProductBLL(_activeUser.Seller, _activeDestination).Get(sku);

                        
                        if (product != null && product.State == Constants.ProductStates.ACTIVE)
                        {
                            LBL_ModalSimulationAmazonPrice.CssClass = "label label-info";

                            LBL_ModalSimulationAmazonPrice.Text = "No dispone de competencia en este producto";

                            // Si no hay comepencia mi precio es el mejor
                            LBL_ModalSimulationMyPrice.CssClass = "label label-success";
                        }
                        else
                        {
                            LBL_ModalSimulationAmazonPrice.CssClass = "label label-info";

                            LBL_ModalSimulationAmazonPrice.Text = "El producto no esta disponible en su cuenta amazon";
                        }

                        LBL_ModalSimulationMyPrice.Text = (mySalePrice.Value + _activeDestination.AmazonTransportPayment.Value).ToString() + " " + _activeDestination.Currency;
                        LIT_ModalSimulationMyShippingCost.Text = mySalePrice.Value.ToString() + " + " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;

                        LBL_ModalSimulationMyPriceRange.Text = myMinPrice + " " + _activeDestination.Currency + " - " + myMaxPrice + " " + _activeDestination.Currency;
                    }
                    else
                    {
                        LBL_ModalSimulationAmazonPrice.Text = amazonSalePrice.Value + " " +  _activeDestination.Currency;
                        LIT_ModalSimulationAmazonShippingCost.Text = (amazonSalePrice.Value - amazonShippingCost.Value) + " + " + amazonShippingCost.Value + " " + _activeDestination.Currency;
                        
                        LBL_ModalSimulationMyPrice.Text = (mySalePrice.Value + _activeDestination.AmazonTransportPayment.Value).ToString() + " " + _activeDestination.Currency;
                        LIT_ModalSimulationMyShippingCost.Text = mySalePrice.Value.ToString() + " + " + _activeDestination.AmazonTransportPayment.Value.ToString() + " " + _activeDestination.Currency;

                        LBL_ModalSimulationMyPriceRange.Text = myMinPrice + " " + _activeDestination.Currency + " - " + myMaxPrice + " " + _activeDestination.Currency;


                        if (mySalePrice <= amazonSalePrice)
                        {
                            LBL_ModalSimulationMyPrice.CssClass = "label label-success";
                            LBL_ModalSimulationMyPrice.ToolTip = "En este momento dispondrias del precio mas competitivo.";
                        }
                        else
                        {

                            if (mySalePrice == myMinPrice)
                            {
                                LBL_ModalSimulationMyPrice.CssClass = "label label-warning";
                                LBL_ModalSimulationMyPrice.ToolTip = "En este momento NO dispondrias del precio mas competitivo ni consumiendo todo el margen comercial.";
                            }
                            else
                            {
                                LBL_ModalSimulationMyPrice.CssClass = "label label-important";
                                LBL_ModalSimulationMyPrice.ToolTip = "En este momento NO dispondrias del precio mas competitivo.";
                            }
                        }
                    }

                }
                
                // Se lanza la ventana modal html
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
        if (e.CommandName == "DetailProduct")
        {
            ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);
            List<Product> resultados = new List<Product>();
            resultados.Add(bll.Get(sku));
            GRD_LibrosDetail.DataSource = resultados;
            GRD_LibrosDetail.DataBind();

            // Se lanza la ventana modal html
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModalDetail(); });", true);
        }

    }

    protected void GRD_Libros_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_Libros.PageIndex = e.NewPageIndex;

        //int startRowIndex = 100;

        //if (e.NewPageIndex != 0)
        //{
        //    startRowIndex = e.NewPageIndex * 100;
        //}

        //CargarListado(startRowIndex);
        ////BindData();

        Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerProveedorSeleccionado(), e.NewPageIndex);
    }

    protected void LNK_SimulateReprice_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    #endregion

    #region METODOS

    private void GetSimulation(string sku, out decimal? amazonSalePrice, out decimal? amazonShippingCost, out decimal? mySalePrice, out decimal? myMinPrice, out decimal? myMaxPrice)
    {
        try
        {
            ProductBLL productBLL = new ProductBLL(_activeUser.Seller, _activeDestination);

            Product product = productBLL.Get(sku);

            if (product != null)
            {
                string error;

                List<CompetitorProductInfo> competitorsPricesByCondition = productBLL.GetLowestPrice(sku, out error);

                if (competitorsPricesByCondition == null || competitorsPricesByCondition.Count == 0)
                {
                    if (error != string.Empty)
                    {
                        Notificador.Mostrar(error);
                    }

                    if ((product.LowPrice != null) && (product.LowPrice > 0))
                    {
                        // Hay competencia pero la peticion mws no la obtiene ahora mismo
                        amazonSalePrice = product.LowPrice;
                        amazonShippingCost = product.LowPriceShippingCost != null ? product.LowPriceShippingCost : 0;
                    }
                    else
                    {
                        // No disponemos de competencia para este producto
                        amazonSalePrice = null;
                        amazonShippingCost = null;
                    }
                }
                else
                {
                    // Se busca el mejor precio de la competencia para la condicion / subcondicion del producto
                    CompetitorProductInfo competitorProductInfo = ProductBLL.GetLowestPriceByConditionSubCondition(competitorsPricesByCondition, product.ConditionType, product.SubConditionType);

                    if (competitorProductInfo == null)
                    {
                        // No disponemos de competencia para la condicion/subcondicion del producto
                        amazonSalePrice = null;
                        amazonShippingCost = null;
                    }
                    else
                    {
                        amazonSalePrice = competitorProductInfo.LandedPrice;
                        amazonShippingCost = competitorProductInfo.ShippingCost;
                    }
                }
                

                product.LowPrice = amazonSalePrice;
                product.LowPriceShippingCost = amazonShippingCost;

                decimal activeExchangeRatio = _activeDestination.ExchangeRatio.Value;

                decimal shippingCosts = ShippingCostsBLL.GetShippingCosts(product, _activeUser.Seller, _activeDestination);

                // Se utiliza el nuevo metodo sobrecargado para poder utilizar las nuevas reglas excepcionales de repricing
                //myMinPrice = ProductBLL.CalculateLowPriceLimit(product, shippingCosts, activeExchangeRatio, _activeDestination);
                //myMaxPrice = ProductBLL.CalculateMaxPriceLimit(product.Detail.Price.Value, product.Detail.Tax.Value, shippingCosts, activeExchangeRatio, _activeDestination);


                //mySalePrice = productBLL.GetBestPriceForProduct(product, activeExchangeRatio, myMinPrice.Value, myMaxPrice.Value);

                #region Nueva version con objetivo de beneficio

                Provider productProvider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

                ProductPriceResumeBLL productPriceResumeBLL = new ProductPriceResumeBLL();

                ProductPriceResume productPriceResume = productPriceResumeBLL.Calculate(product, _activeDestination);

                //myMinPrice = productPriceResume.ProductMinPrice.OverallAmountWithTargetReached;
                //myMaxPrice = productPriceResume.ProductMaxPrice.OverallAmountWithTargetReached;
                myMinPrice = productPriceResume.ProductMinPrice.OverallAmountWithTargetReachedInDestinationCurrency;
                myMaxPrice = productPriceResume.ProductMaxPrice.OverallAmountWithTargetReachedInDestinationCurrency;

                mySalePrice = productBLL.GetBestPriceForProduct(product, activeExchangeRatio, myMinPrice.Value, myMaxPrice.Value);
                #endregion

            }
            else
            {
                myMinPrice = null;
                myMaxPrice = null;
                amazonSalePrice = null;
                amazonShippingCost = null;
                mySalePrice = null;
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
            myMinPrice = null;
            myMaxPrice = null;
            amazonSalePrice = null;
            amazonShippingCost = null;
            mySalePrice = null;
        }
    }


    private void ConfigurarFormulario()
    {
        CargarFiltroEstado();
        CargarFiltroProveedor();

        // Se anula la seccion de resumenes hasta que se analice la manera de evitar Timeout de base de datos
        // debido al creciente volumen de información.
        //CargarResumenTotales();

        TXT_BuscadorCriterios.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + BTN_Buscar.UniqueID + "','')");
    }

    private void CargarResumenTotales()
    {
        try
        {
            // Queda oculto hasta que se solucionen problemas de timeout con la DB

            //ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);

            //int countProducts = bll.GetNumberOfProducts();
            //int countActiveProducts = bll.GetNumberOfProducts(Constants.ProductStates.ACTIVE);
            //int countScoreProducts = bll.GetNumberOfScoreProducts(Constants.ProductStates.ACTIVE);
            //int countScoreProductsWithStock = bll.GetNumberOfScoreProductsWithStock(Constants.ProductStates.ACTIVE);

            //LBL_ResumenContadorTotal.Text = countProducts.ToString();
            //LBL_ResumenContadorTotalPublicados.Text = countActiveProducts.ToString();
            //LBL_ResumenContadorMejorPrecio.Text = countScoreProducts.ToString();
            //LBL_ResumenContadorMejorPrecioConStock.Text = countScoreProductsWithStock.ToString();
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Se ha producido un error al cargar el resumen de totales: " + ex.Message);
        }
    }

    private void CargarFiltroEstado()
    {
        ListItem estadoItem;
        DDL_FiltroEstado.Items.Clear();

        estadoItem = new ListItem("Todos los estados", "-1");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Publicado", Constants.ProductStates.ACTIVE.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("No publicado", Constants.ProductStates.INACTIVE.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);
    }

    private void CargarFiltroProveedor()
    {
        try
        {
            List<Provider> providers = new ProviderBLL().List(_activeUser.Seller.Id);
            DDL_FiltroProveedor.Items.Clear();

            if (providers != null && providers.Count > 0)
            {
                DDL_FiltroProveedor.DataTextField = "Name";
                DDL_FiltroProveedor.DataValueField = "Name";

                DDL_FiltroProveedor.DataSource = providers;
                DDL_FiltroProveedor.DataBind();
            }

            DDL_FiltroProveedor.Items.Insert(0, new ListItem("Todos los proveedores", "-1"));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }

    private void Buscar(string criterios, int? estado, string proveedor, int pagina)
    {
        strTiempo = string.Empty;
        Stopwatch stopwatch = new Stopwatch();

        ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);
        stopwatch.Start();
        List<Product> resultados = new List<Product>();
        try
        {
            resultados = bll.NewSearch(criterios, estado, proveedor, pagina);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar el listado de errores. Detalle: <" + ex.Message + ">");
        }

        stopwatch.Stop();
        TimeSpan tiempoTranscurrido = stopwatch.Elapsed;
        strTiempo+= string.Format(" Buscar: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
        int resultCount = 0;
        if ((resultados ==null)||(resultados.Count==0))
        {
            Notificador.Mostrar("No se han encontrado errores para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {
            resultCount = resultados.Count;
            GRD_Libros.DataSource = resultados;
            GRD_Libros.DataBind();

            MakeAccessible(GRD_Libros);
            //ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
    }

    private int? ObtenerEstadoSeleccionado()
    {
        if (DDL_FiltroEstado.SelectedValue == "-1")
            return null;
        else
            return int.Parse(DDL_FiltroEstado.SelectedValue);
    }

    private string ObtenerProveedorSeleccionado()
    {
        if (DDL_FiltroProveedor.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroProveedor.SelectedValue;
    }

    private void ActivarCheckBoxSeleccionarFilas(GridView grd)
    {
        if (grd.Rows.Count > 0)
        {
            ArrayList ArrayValues = new ArrayList();
            CheckBox cbHeader = new CheckBox();
            cbHeader = (CheckBox)grd.HeaderRow.FindControl("CHK_SeleccionTotal");
            ArrayValues.Add(String.Concat("'", cbHeader.ClientID, "'"));
            cbHeader.Attributes.Add("onClick", "ChangeAllCheckBoxStates(this.checked);");
            int i = 0;
            while (i < grd.Rows.Count)
            {
                CheckBox cbItem = new CheckBox();
                cbItem = (CheckBox)grd.Rows[i].FindControl("CHK_Seleccion");
                cbItem.Attributes.Add("onClick", " ChangeHeaderState();");
                ArrayValues.Add(String.Concat("'", cbItem.ClientID, "'"));
                i++;
            }
            string[] values = (string[])ArrayValues.ToArray(typeof(string));
            LBL_FilasSeleccionadas.Text = "<script type=\"text/javascript\">" + Environment.NewLine + "<!--" + Environment.NewLine + String.Concat("var CheckBoxIDs = new Array(", String.Join(",", values), ");") + Environment.NewLine + "// -->" + Environment.NewLine + "</script>";
        }
    }

    private int BorrarFilasSeleccionadas(GridView grid)
    {
        try
        {
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;

            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string ean13 = filaCheckBox.Attributes["ID"].ToString();

                    //LibroSoporteBLL bll = new LibroSoporteBLL();

                    //bll.EliminarPorEan13(ean13);

                    filasModificadas++;
                }
                i++;
            }

            return filasModificadas;
        }
        catch (Exception ex)
        {
            return 0;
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

    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion

    #region PAGINADOR

    public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    {
        try
        {
            pagina = p.page;

            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerProveedorSeleccionado(), pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion

    #region popupDetail
    protected void GRD_LibrosDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Product product = (Product)e.Row.DataItem;

            try
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();
                HyperLink LNK_Sku = (HyperLink)e.Row.FindControl("LNK_Sku");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_ConditionType = (Label)e.Row.FindControl("LBL_ConditionType");
                Label LBL_SubConditionType = (Label)e.Row.FindControl("LBL_SubConditionType");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");
                Label LBL_ShippingWeight = (Label)e.Row.FindControl("LBL_ShippingWeight");
                Label LBL_ShippingCosts = (Label)e.Row.FindControl("LBL_ShippingCosts");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");

                Label LBL_OrderCount = (Label)e.Row.FindControl("LBL_OrderCount");
                Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");
                Label LBL_PrecioOriginal = (Label)e.Row.FindControl("LBL_PrecioOriginal");
                Label LBL_Precio = (Label)e.Row.FindControl("LBL_Precio");
                Label LBL_PrecioLimite = (Label)e.Row.FindControl("LBL_PrecioLimite");
                Label LBL_PrecioMax = (Label)e.Row.FindControl("LBL_PrecioMax");
                Label LBL_LowPriceLimitPercent = (Label)e.Row.FindControl("LBL_LowPriceLimitPercent");
                Label LBL_PrecioBarato = (Label)e.Row.FindControl("LBL_PrecioBarato");
                Label LBL_LastUpdateLowPrice = (Label)e.Row.FindControl("LBL_LastUpdateLowPrice");
                Label LBL_LastUpdateStandardPrice = (Label)e.Row.FindControl("LBL_LastUpdateStandardPrice");
                ImageButton IMG_Refresh = (ImageButton)e.Row.FindControl("IMG_Refresh");
                //CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                HyperLink HPL_SearchOnAmazon = (HyperLink)e.Row.FindControl("HPL_SearchOnAmazon");

                //Label LBL_PrecioSimul = (Label)e.Row.FindControl("LBL_PrecioSimul");
                //Label LBL_PrecioLimiteSimul = (Label)e.Row.FindControl("LBL_PrecioLimiteSimul");
                //Label LBL_PrecioMaxSimul = (Label)e.Row.FindControl("LBL_PrecioMaxSimul");


                //HPL_SearchOnAmazon.NavigateUrl = "http://www." + _activeDestination.Name + "/s/k=" +
                //                                 product.Sku;
                //HPL_SearchOnAmazon.ToolTip = "Ver producto en " + _activeDestination.Name;

                switch (product.State)
                {
                    case Constants.ProductStates.ACTIVE:
                        {

                            if (product.Detail.Quantity > 0)
                            {
                                LBL_Estado.Text = "Publicado";
                                LBL_Estado.CssClass = "label label-success";

                                if (!string.IsNullOrEmpty(product.AmazonResponseError))
                                {
                                    LBL_Estado.Attributes.Add("title", product.AmazonResponseError);
                                    LBL_Estado.Text += "*";
                                }
                            }
                            else
                            {
                                LBL_Estado.Text = "Publicado sin stock";
                                LBL_Estado.CssClass = "label label-info";

                                if (!string.IsNullOrEmpty(product.AmazonResponseError))
                                {
                                    LBL_Estado.Attributes.Add("title", product.AmazonResponseError);
                                    LBL_Estado.Text += "*";
                                }
                            }
                            break;
                        }
                    case Constants.ProductStates.INACTIVE:
                        {
                            if (product.AmazonResponseError != null && product.AmazonResponseError != string.Empty)
                            {
                                LBL_Estado.Attributes.Add("title", product.AmazonResponseError);

                                if (product.AmazonResponseError.Contains("Warning"))
                                {

                                    LBL_Estado.Attributes.Add("class", "label label-warning");
                                }
                                else
                                {

                                    LBL_Estado.Attributes.Add("class", "label label-important");
                                }
                            }
                            else
                            {
                                LBL_Estado.Attributes.Add("class", "label label-info");
                                LBL_Estado.Attributes.Add("title", "El producto aun no se ha notificado a Amazon");
                            }

                            LBL_Estado.Text = "No publicado";

                            break;
                        }
                }
                stopwatch.Stop();
                TimeSpan tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format(" GRD_Libros_RowDataBound: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();
                muestraAlertas(product, e);

                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format(" muestraAlertas: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();

                LBL_Name.Text = Functions.CutString(product.Detail.Name, 25, true);
                LBL_Name.ToolTip = product.Detail.Name;
                LBL_Provider.Text = product.Detail.Provider;
                LBL_Quantity.Text = product.Detail.Quantity.ToString();
                LBL_PrecioOriginal.Text = product.Detail.Price.ToString() + " " + _activeUser.Seller.Currency;

                // Comisiones de proveedor

                Provider provider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

                if (provider != null && provider.Commission.HasValue)
                {
                    LBL_PrecioOriginal.ToolTip = string.Format("Producto con comision de proveedor del {0}%.",
                        provider.Commission.Value.ToString());
                    LBL_PrecioOriginal.Attributes.Add("style", "border-bottom: 1px dotted #ba0000");
                }
                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  Comisiones de proveedor: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();


                switch (product.ConditionType)
                {
                    case Constants.ConditionTypes.New:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.NewString;
                            break;
                        }
                    case Constants.ConditionTypes.Used:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.UsedString;
                            break;
                        }
                    default:
                        {
                            LBL_ConditionType.Text = Constants.ConditionTypes.NewString;
                            break;
                        }
                }

                switch (product.SubConditionType)
                {
                    case Constants.SubConditionTypes.New:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.NewString;
                            break;
                        }
                    case Constants.SubConditionTypes.Mint:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.MintString;
                            break;
                        }
                    default:
                        {
                            LBL_SubConditionType.Text = Constants.SubConditionTypes.NewString;
                            break;
                        }
                }



                LNK_Sku.Text = product.Sku;
                LNK_Sku.NavigateUrl = "ProductCost.aspx?sku=" + product.Sku;
                LNK_Sku.ToolTip = "Pulse para acceder al conjunto de proveedores de este libro";

                if (product.LowPrice != null)
                {
                    LBL_PrecioBarato.Text = product.LowPrice.ToString() + " " + _activeDestination.Currency;

                    if (product.LastUpdateLowPriceDate.HasValue)
                    {
                        LBL_PrecioBarato.ToolTip = string.Format("Fecha actualizacion {0}",
                            product.LastUpdateLowPriceDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                }

                if (product.StandardPrice != null)
                {
                    // Se suma la retribucion por transporte al precio final para que tanto nuestro como el de amazon contemplen los gastos de envio
                    LBL_Precio.Text =
                         (product.StandardPrice.Value + _activeDestination.AmazonTransportPayment.Value).ToString() + " " +
                        _activeDestination.Currency;
                    //LBL_Precio.Text = product.StandardPrice.ToString() + " " + _activeDestination.Currency;

                    LBL_Precio.ToolTip = string.Format("{0} + {1} {2}", product.StandardPrice.Value, _activeDestination.AmazonTransportPayment.Value, _activeDestination.Currency);

                    if (product.LastUpdateStandardPriceDate.HasValue)
                    {
                        LBL_Precio.ToolTip += string.Format(" Fecha actualización {0}",
                            product.LastUpdateStandardPriceDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                }

                KeyValuePair<decimal?, decimal?> shippingWeight = ShippingCostsBLL.GetWeights(product, _activeUser.Seller, _activeDestination);
                decimal? peso = 0;
                decimal? pesoPaquete = 0;
                //peso
                if (shippingWeight.Key.HasValue && shippingWeight.Key.Value > 0)
                {
                    peso = shippingWeight.Key.Value;
                    LBL_Weight.Attributes.Add("class", "label label-success");
                    LBL_Weight.Attributes.Add("title", "El peso de envio se obtiene de la fuente mas fiable");
                }
                else
                {
                    if (product.Detail.Weight != null)
                    {
                        peso = product.Detail.Weight;
                        LBL_Weight.Attributes.Add("class", "label label-warning");
                        LBL_Weight.Attributes.Add("title", "El peso de envio se obtiene de amazon, puede NO ser la fuente mas fiable");
                    }
                }
                //pesopaquete
                if (shippingWeight.Value.HasValue && shippingWeight.Value.Value > 0)
                {
                    pesoPaquete = shippingWeight.Value.Value;
                }
                else
                {
                    if (product.Detail.ShippingWeight != null)
                    {
                        pesoPaquete = product.Detail.ShippingWeight;

                    }
                    else
                    {
                        if (product.Detail.Weight != null)
                        {
                            Seller seller = new SellerBLL().GetSeller(product.Detail.SellerID);
                            pesoPaquete = (product.Detail.Weight + seller.PackageWeight);
                        }

                    }
                }

                LBL_Weight.Text = peso.ToString();
                LBL_ShippingWeight.Text = pesoPaquete.ToString();
                if (peso > pesoPaquete)
                {
                    LBL_ShippingWeight.Attributes.Add("class", "label label-warning");
                    LBL_ShippingWeight.Attributes.Add("title", "El peso de envio no debe ser menor que el peso del producto");
                }

                IMG_Refresh.CommandArgument = product.Sku;
                //CHK_Seleccion.Attributes.Add("ID", product.Sku);

                if (product.StandardPrice <= product.LowPrice)
                {
                    LBL_Precio.CssClass = "label label-success";
                    totalMejorPrecio++;
                }
                else
                {
                    if (product.StandardPrice != null)
                    {
                        LBL_Precio.CssClass = "label label-important";
                    }
                }

                if (product.LastUpdateLowPriceDate != null)
                {
                    LBL_LastUpdateLowPrice.Text = product.LastUpdateLowPriceDate.Value.ToShortDateString() + " " +
                                                  product.LastUpdateLowPriceDate.Value.ToShortTimeString();
                    LBL_LastUpdateLowPrice.Attributes.Add("style", "font-size: 9px;");
                }

                //if (product.LastUpdateStandardPriceDate != null)
                //{
                //    LBL_LastUpdateStandardPrice.Text = product.LastUpdateLowPriceDate.Value.ToShortDa9884768899004teString() + " " + product.LastUpdateLowPriceDate.Value.ToShortTimeString();
                //    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");
                //}

                if (product.LastProcessingDate != null)
                {
                    LBL_LastUpdateStandardPrice.Text = product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");

                    LBL_LastUpdateStandardPrice.ToolTip = string.Format("Fecha actualizacion producto {0}",
                        product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                }

                decimal precioLimite;

                decimal shippingCosts;

                //if (product.ShippingCost != null)
                //{
                //    shippingCosts = product.ShippingCost.Value;
                //}
                //else
                //{
                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  Pesos: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();


                shippingCosts = ShippingCostsBLL.GetShippingCosts(product, _activeUser.Seller, _activeDestination);
                //}

                LBL_ShippingCosts.Text = shippingCosts.ToString() + " EUR";

                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  ShippingCostsBLL: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();

                #region Nueva version con objetivo de beneficio

                //Provider productProvider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

                ProductPriceResumeBLL productPriceResumeBLL = new ProductPriceResumeBLL();

                ProductPriceResume productPriceResume = productPriceResumeBLL.Calculate(product, _activeDestination);

                //decimal? mySalePrice;
                decimal? myMinPrice = productPriceResume.ProductMinPrice.OverallAmountWithTargetReachedInDestinationCurrency;
                decimal? myMaxPrice = productPriceResume.ProductMaxPrice.OverallAmountWithTargetReachedInDestinationCurrency;
                LBL_PrecioLimite.Text = (myMinPrice.HasValue ? myMinPrice.Value : product.MinimunPrice) + " " + _activeDestination.Currency;
                LBL_PrecioMax.Text = (myMaxPrice.HasValue ? myMaxPrice.Value : product.MaximunPrice) + " " + _activeDestination.Currency;
                if ((myMinPrice.HasValue) && (product.MinimunPrice != myMinPrice.Value))
                {
                    LBL_PrecioLimite.CssClass = "label label-important";
                    LBL_PrecioLimite.ToolTip = string.Format("Existe diferencia entre el valor minimo actual ({0}) y el almacenado en bbdd ({1})", myMinPrice.Value, product.MinimunPrice);
                }
                if ((myMaxPrice.HasValue) && (product.MaximunPrice != myMaxPrice.Value))
                {
                    LBL_PrecioMax.CssClass = "label label-important";
                    LBL_PrecioMax.ToolTip = string.Format("Existe diferencia entre el valor minimo actual ({0}) y el almacenado en bbdd ({1})", myMaxPrice.Value, product.MaximunPrice);
                }

                //decimal activeExchangeRatio = _activeDestination.ExchangeRatio.Value;
                //ProductBLL productBLL = new ProductBLL(_activeUser.Seller, _activeDestination);
                //decimal? mySalePrice = productBLL.GetBestPriceForProduct(product, activeExchangeRatio, myMinPrice.Value, myMaxPrice.Value);
                //if ((mySalePrice.HasValue) && (product.MaximunPrice != mySalePrice.Value))
                //{
                //    LBL_Precio.CssClass = "label label-important";
                //    LBL_Precio.ToolTip = string.Format("Existe diferencia entre el valor minimo actual ({0}) y el almacenado en bbdd ({1})", mySalePrice.Value, product.MaximunPrice);
                //}

                //LBL_PrecioLimiteSimul.Text = myMinPrice + " " + _activeDestination.Currency;
                //LBL_PrecioLimiteSimul.ToolTip = "Precio inferior segun condiciones actuales";
                //LBL_PrecioMaxSimul.Text = myMaxPrice + " " + _activeDestination.Currency; ;
                //LBL_PrecioMaxSimul.ToolTip = "Precio maximo segun condiciones actuales";
                //LBL_PrecioSimul.Text = (mySalePrice.Value + _activeDestination.AmazonTransportPayment.Value).ToString() + " " + _activeDestination.Currency;
                //LBL_PrecioSimul.ToolTip = "Precio al que se deberia estar publicando segun condiciones actuales";

                //if (product.StandardPrice > mySalePrice)
                //{
                //    LBL_PrecioSimul.CssClass = "label label-success";
                //}
                //else
                //{
                //    if (product.StandardPrice != null)
                //    {
                //        LBL_PrecioSimul.CssClass = "label label-important";
                //    }
                //}


                #endregion

                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  ProductPriceResumeBLL: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();



                if (!_activeDestination.ApplyDefaultLowPriceLimitPercent)
                {
                    LBL_LowPriceLimitPercent.Text = product.Detail.LowPriceLimitPercent.Value.ToString("F2") + " %";
                }
                else
                {
                    LBL_LowPriceLimitPercent.Text =
                        _activeDestination.DefaultLowPriceLimitPercent.Value.ToString("F2") + " %";
                }

                LBL_LowPriceLimitPercent.Attributes.Add("style", "font-size: 9px;");

                if (_activeDestination.ApplyExceptionalRepricingPolicies)
                {

                    int orderCount;

                    if (OrderBLL.ExistOrdersBySkuAndDateRange(product.Sku, _activeDestination.ExceptionalDaysWithoutSales.Value, out orderCount, _activeUser.Seller.Id,
                        _activeDestination.Id))
                    {
                        LBL_OrderCount.ToolTip = string.Format("{0} pedidos en los últimos {1} día/s",
                            orderCount.ToString(),
                            _activeDestination.ExceptionalDaysWithoutSales.ToString());
                        LBL_OrderCount.Text = orderCount.ToString();
                        LBL_OrderCount.CssClass = "badge badge-success";



                    }
                    else
                    {
                        LBL_OrderCount.Text = "0";
                        LBL_OrderCount.ToolTip = string.Format("No hay pedidos en los últimos {1} día/s",
                            orderCount.ToString(),
                            _activeDestination.ExceptionalDaysWithoutSales.ToString());


                        if (product.LowPrice != null && product.LowPrice > 0)
                        {
                            // El producto no tiene ventas y si tiene competencia
                            // Se resalta en el valor de precio suelo que se ha aplicado el repricing excepcional
                            LBL_PrecioLimite.Attributes.Add("style", "border-bottom: 1px dotted red");
                            LBL_PrecioLimite.ToolTip =
                                string.Format(
                                    "Se reduce el precio suelo en {0} {1} por disponer de competencia y no de ventas en los últimos {2} días",
                                    _activeDestination.ExceptionalDiscountAmount.Value.ToString("F2"),
                                    _activeDestination.Currency, _activeDestination.ExceptionalDaysWithoutSales.Value);
                        }
                    }
                }
                else
                {
                    // Se oculta la columna de ventas
                    e.Row.Cells[15].Visible = false;
                }
                stopwatch.Stop();
                tiempoTranscurrido = stopwatch.Elapsed;
                strTiempo += string.Format("  ExistOrdersBySkuAndDateRange: Tiempo transcurrido: {0} ms<br />", tiempoTranscurrido.TotalMilliseconds);
                stopwatch.Start();
               // Notificador.Mostrar(strTiempo);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    #endregion popupDetail
}
