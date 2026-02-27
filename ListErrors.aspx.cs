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
using productInformationLibrary;
using System.Globalization;
using productInformationLibrary.DTO;
using System.Net;
using Newtonsoft.Json;
using System.Security.Cryptography;
using productInformationLibrary.BLL;

public partial class ListProducts : System.Web.UI.Page
{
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
            // se oculta n los totales
            mostrarTotales(false);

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
            //se comprueba el tipo de error
            int SelectedError;
            if (int.TryParse(Request["CodeError"], out SelectedError))
            {
                if (SelectedError == 0)
                    Session.Add("SelectedError", Constants.ProductErrors.WARNING);
                else
                    Session.Add("SelectedError", Constants.ProductErrors.ALL);
            }
            else
                Session.Add("SelectedError", Constants.ProductErrors.ALL);
            //se controla el titulo a mostrar
            if (ObtenerErrorSeleccionado() == Constants.ProductErrors.WARNING)
                LBL_Titulo.Text = "Listado de WARNINGS";
            else
                LBL_Titulo.Text = "Listado de ERRORES";



            ConfigurarFormulario();

            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los errores de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            //Buscar(string.Empty, null, string.Empty, this.pagina);
        }
        else
        {
            addToolTipItems();
           // TXT_BuscadorCriterios.Text = string.Empty;
        }
    }

    #region EVENTOS

    protected void GRD_Errores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        AmazonRepricingClasses.BLL.ProductBLL productBLL = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Product product = (Product)e.Row.DataItem;

            try
            {
                Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");
                HyperLink LNK_Sku = (HyperLink) e.Row.FindControl("LNK_Sku");
                //Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");
                //Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_Error = (Label)e.Row.FindControl("LBL_Error");
               // Label LBL_Proveedor=(Label)e.Row.FindControl("LBL_Proveedor");
                Label LBL_Descripcion = (Label) e.Row.FindControl("LBL_Descripcion");
                Label LBL_LastUpdateStandardPrice = (Label) e.Row.FindControl("LBL_LastUpdateStandardPrice");
                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                switch (product.State)
                {
                    case Constants.ProductStates.ACTIVE:
                        {

                                if((product.Detail != null)&&(product.Detail.Quantity > 0))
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

                if (product.AmazonResponseError != null && product.AmazonResponseError != string.Empty)
                {
                    LBL_Descripcion.Attributes.Add("title", product.AmazonResponseError);

                    if (product.AmazonResponseError.Contains("Warning"))
                    {

                        LBL_Descripcion.Attributes.Add("class", "warning");
                    }
                    else
                    {

                        LBL_Descripcion.Attributes.Add("class", "error");
                    }
                    LBL_Descripcion.Text = product.AmazonResponseError;
                    LBL_Error.Text = productBLL.FindNumError(product.AmazonResponseError, ObtenerErrorSeleccionado());
                }
                else
                {
                    if (product.State == Constants.ProductStates.ACTIVE)
                    {
                        LBL_Error.Attributes.Add("class", "success");
                    }
                    LBL_Error.Text = "success";
                }

                //LBL_Name.Text = Functions.CutString(product.Detail.Name, 25, true);
                //LBL_Name.ToolTip = product.Detail.Name;

                LNK_Sku.Text = product.Sku;
                CHK_Seleccion.Attributes.Add("ID", product.Sku);
                //LNK_Sku.NavigateUrl = "ProductCost.aspx?sku=" + product.Sku;
                //LNK_Sku.ToolTip = "Pulse para acceder al conjunto de proveedores de este libro";
                LNK_Sku.NavigateUrl = "ErrorHandler.aspx?sku=" + product.Sku;
                LNK_Sku.ToolTip = "Pulse para solucionar de forma manual";

                //LBL_Proveedor.Text = "Pendiente Util??";


                //if (product.LastUpdateStandardPriceDate != null)
                //{
                //    LBL_LastUpdateStandardPrice.Text = product.LastUpdateLowPriceDate.Value.ToShortDateString() + " " + product.LastUpdateLowPriceDate.Value.ToShortTimeString();
                //    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");
                //}

                if (product.LastProcessingDate != null)
                {
                    LBL_LastUpdateStandardPrice.Text = product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    LBL_LastUpdateStandardPrice.Attributes.Add("style", "font-size: 9px;");

                    LBL_LastUpdateStandardPrice.ToolTip = string.Format("Fecha actualizacion producto {0}",
                        product.LastProcessingDate.Value.ToString("dd/MM/yyyy HH:mm:ss"));
                }

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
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

            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerCriterioNumErrorSeleccionado(), 0);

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


                Buscar(TXT_BuscadorCriterios.Text,ObtenerEstadoSeleccionado(), ObtenerCriterioNumErrorSeleccionado(), 0);
                //Buscar(ObtenerCriterioNumErrorSeleccionado(), ObtenerProveedorSeleccionado(), 0);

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


            int filasModificadas = BorrarFilasSeleccionadas(GRD_Errores);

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

    protected void GRD_Errores_RowCommand(Object sender, GridViewCommandEventArgs e)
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
                        Product product = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).Get(sku);

                        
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
    }

    protected void GRD_Errores_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_Errores.PageIndex = e.NewPageIndex;

        //int startRowIndex = 100;

        //if (e.NewPageIndex != 0)
        //{
        //    startRowIndex = e.NewPageIndex * 100;
        //}

        //CargarListado(startRowIndex);
        ////BindData();

        Buscar(TXT_BuscadorCriterios.Text,ObtenerEstadoSeleccionado(),ObtenerCriterioNumErrorSeleccionado(),  e.NewPageIndex);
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
            AmazonRepricingClasses.BLL.ProductBLL productBLL = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);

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

                    // No disponemos de competencia para este producto
                    amazonSalePrice = null;
                    amazonShippingCost = null;
                }
                else
                {
                    // Se busca el mejor precio de la competencia para la condicion / subcondicion del producto
                    CompetitorProductInfo competitorProductInfo = AmazonRepricingClasses.BLL.ProductBLL.GetLowestPriceByConditionSubCondition(competitorsPricesByCondition, product.ConditionType, product.SubConditionType);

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

                myMinPrice = productPriceResume.ProductMinPrice.OverallAmountWithTargetReached;
                myMaxPrice = productPriceResume.ProductMaxPrice.OverallAmountWithTargetReached;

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
        CargarFiltroNumError();

        //AmazonRepricingClasses.BLL.ProductBLL bll = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);
        //int resultCount = bll.GetNumberOfTypeErrors(TXT_BuscadorCriterios.Text,ObtenerEstadoSeleccionado(), ObtenerCriterioNumErrorSeleccionado(), ObtenerErrorSeleccionado());
        //ActualizarResumenTotales(resultCount);
        //ActualizarResumenPorcentaje(resultCount);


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

    private void CargarFiltroNumError()
    {
        try
        {
            BTN_Filtrar.Enabled = false;
            BTN_Filtrar.Visible = false;
            List<Provider> providers = new ProviderBLL().List(_activeUser.Seller.Id);
            //List<string> listNumErrors = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).ListNumErrors("", ObtenerErrorSeleccionado());
            //DDL_FiltroNumError.Items.Clear();

            //if (listNumErrors != null && listNumErrors.Count > 0)
            //{
            //    DDL_FiltroNumError.DataSource = listNumErrors;
            //    DDL_FiltroNumError.DataBind();
            //}

            SortedList<string,int> listNumErrorsAndCount = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).ListNumErrorsAndCount("", ObtenerErrorSeleccionado());
            DDL_FiltroNumError.Items.Clear();

            if (listNumErrorsAndCount != null && listNumErrorsAndCount.Count > 0)
            {
                DDL_FiltroNumError.DataSource = listNumErrorsAndCount.Keys;
                DDL_FiltroNumError.DataBind();
            }


            DDL_FiltroNumError.Items.Insert(0, new ListItem("Todos los tipos", "-1"));
            //DDL_FiltroNumError.Items.Insert(0, new ListItem("Unknow code", "-2"));
            DDL_FiltroNumError.Enabled = true;
            BTN_Filtrar.Enabled = true;
            BTN_Filtrar.Visible = true;

            addToolTipItems(listNumErrorsAndCount);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los codigos. " + ex.Message);
        }

    }

    private void addToolTipItems()
    {
        if (DDL_FiltroNumError != null)
        {
            ErrorsBLL errorBLL = new ErrorsBLL();
            foreach (ListItem li in DDL_FiltroNumError.Items)
            {
                if (li.Text == "Unknow code")
                {
                    li.Attributes.Add("title", "Pendiente CODIGO de error [NO SOLUCIONABLE]");
                    li.Attributes.Add("class", "label label-important");
                }
                else
                {
                    ErrorsDTO error = errorBLL.Get(li.Text);
                    if (error != null)
                    {
                        li.Attributes.Add("title", error.DESCRIPCION + ((error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION) ? " [NO SOLUCIONABLE]" : ""));
                        if ((error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION))
                        {
                            //li.Attributes.Add("style", "background-color:#f89406");
                            li.Attributes.Add("class", "label label-important");
                        }
                        //else
                        //{
                        //    li.Attributes.Add("class", "label label-info");
                        //}
                    }
                }
            }
        }
    }
    private void addToolTipItems(SortedList<string, int> listNumErrorsAndCount)
    {
        if (listNumErrorsAndCount != null)
        {
            ActualizarResumenTotales(listNumErrorsAndCount.Values.Sum());
        }
        if (DDL_FiltroNumError != null)
        {
            ErrorsBLL errorBLL = new ErrorsBLL();
            foreach (ListItem li in DDL_FiltroNumError.Items)
            {
                int numOcurrencias = 0;
                if (listNumErrorsAndCount != null)
                {
                    try
                    {
                        numOcurrencias = listNumErrorsAndCount[li.Text];
                    }
                    catch (Exception ex)
                    { }
                }
                if (li.Text == "Unknow code")
                {
                    li.Attributes.Add("title", "Pendiente CODIGO de error [NO SOLUCIONABLE] ocurrencias["+ numOcurrencias+"]");
                    li.Attributes.Add("class", "label label-important");
                }
                else
                {
                    ErrorsDTO error = errorBLL.Get(li.Text);
                    if (error != null)
                    {
                        li.Attributes.Add("title", error.DESCRIPCION + ((error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION) ? " [NO SOLUCIONABLE]" : "")+" ocurrencias["+ numOcurrencias + "]");
                        if ((error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION))
                        {
                            //li.Attributes.Add("style", "background-color:#f89406");
                            li.Attributes.Add("class", "label label-important");
                        }
                        //else
                        //{
                        //    li.Attributes.Add("class", "label label-info");
                        //}
                    }
                }
            }
        }
    }

    private void CargarFiltroEstado()
    {
        ListItem estadoItem;
        DDL_FiltroEstado.Items.Clear();

        estadoItem = new ListItem("Todos", "-1");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Proveedores Inactivos", Constants.BlockedStates.INACTIVE.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Proveedores activos", Constants.BlockedStates.ACTIVE.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);

    }


    private void Buscar(string criteria, int? blockedStatus, string criterios, int pagina)
    {

        AmazonRepricingClasses.BLL.ProductBLL bll = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);
        int intBlocked;
        int resultCount = bll.GetNumberOfTypeErrors(TXT_BuscadorCriterios.Text,blockedStatus, criterios, ObtenerErrorSeleccionado());

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado productos para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            ActualizarResumenPorcentaje(0);
            GRD_Errores.DataSource = null;
            GRD_Errores.DataBind();
        }
        else
        {

            List<Product> resultados = new List<Product>();

            try
            {
                resultados = bll.SearchByErrorsPaginated(criteria,blockedStatus,criterios, ObtenerErrorSeleccionado(), pagina);//Search(criterios, estado, proveedor, pagina);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado. Detalle: <" + ex.Message + ">");
            }

            GRD_Errores.DataSource = resultados;
            GRD_Errores.DataBind();

            MakeAccessible(GRD_Errores);
            ActivarCheckBoxSeleccionarFilas(GRD_Errores);

            ActualizarResumenTotales(resultCount);
            ActualizarResumenPorcentaje(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
    }
    private void ActualizarResumenPorcentaje(int resultados)
    {
        AmazonRepricingClasses.BLL.ProductBLL productBLL = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);
        int numProducts = productBLL.GetNumberOfProductsToErrors(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado());
        mostrarTotales(true);
        LBL_ResumenTotal.Text = numProducts.ToString();
        LiteralTotalProductos.Text = "Total Productos: ";
        if (numProducts > 0)
            LBL_ResumenProcentajeErrores.Text = Math.Round((float.Parse(resultados.ToString()) / numProducts) * 100, 2).ToString()+ "% ";
        else
            LBL_ResumenProcentajeErrores.Text = "0" + "% ";
    }

    private void mostrarTotales(bool opcion)
    {
        LBL_ResumenTotal.Visible = opcion;
        LiteralTotalProductos.Visible = opcion;
        LBL_ResumenProcentajeErrores.Visible = opcion;
        BTN_Publicar.Visible = opcion;
    }

    private int ObtenerErrorSeleccionado()
    {
        int SelectedError;
        if (int.TryParse(String.Format("{0}", Session["SelectedError"]), out SelectedError))
        {
            return SelectedError;
        }
        else
        {
            Session.Add("SelectedError", Constants.ProductErrors.ALL);
            return Constants.ProductErrors.ALL;
        }
    }
    private string ObtenerNumErrorSeleccionado()
    {
        if (DDL_FiltroNumError.SelectedValue == "-1")
            return string.Empty;
        else
        {
            return DDL_FiltroNumError.SelectedValue;
        }
    }
    private int? ObtenerEstadoSeleccionado()
    {
        if (DDL_FiltroEstado.SelectedValue == "-1")
            return null;
        else
            return int.Parse(DDL_FiltroEstado.SelectedValue);
    }


    private string ObtenerCriterioNumErrorSeleccionado()
    {
        string result = string.Empty;
        string numError = ObtenerNumErrorSeleccionado();
        switch (ObtenerErrorSeleccionado())
        {
            case Constants.ProductErrors.WARNING:
                {
                    if(numError!=string.Empty)
                        result =Constants.ProductErrors.STRWARNING + " (" + numError + ")"; 
                    else
                        result =Constants.ProductErrors.STRWARNING;
                    break;
                }
            case Constants.ProductErrors.ERROR:
                {
                    if (numError != string.Empty)
                        result =Constants.ProductErrors.STRERROR +" (" + numError + ")";
                    else
                        result =Constants.ProductErrors.STRERROR;
                    break;
                }
            case Constants.ProductErrors.ALL:
                {
                    if (numError == Constants.ProductErrors.STRUNKNOWCODE)
                        result = numError;
                    else
                    {
                        if (numError != string.Empty)
                            result = '(' + numError + ")";
                    }
                    break;
                }
            default:
                {
                    result = string.Empty;
                    break;
                }

        }

        return result;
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

            Buscar(TXT_BuscadorCriterios.Text,ObtenerEstadoSeleccionado(), ObtenerCriterioNumErrorSeleccionado(), pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion

    #region ErrorHandler

    protected void BTN_Publicar_Click(object sender, EventArgs e)
    {
        try
        {
            ErrorsBLL errorBLL = new ErrorsBLL();
            ErrorsDTO error = errorBLL.Get(ObtenerNumErrorSeleccionado());
            if ((error != null)&&((error.Type== productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION)))
            { 
                Notificador.Mostrar("Los Errores de tipo "+ error.CODE + " no son Solucionables, ["+error.DESCRIPCION+"]");
            }
            else
            {
                if (ObtenerErrorSeleccionado() == Constants.ProductErrors.WARNING)
                {
                    Notificador.Mostrar("Los Errores de tipo WARNING no son Solucionables");
                }
                else
                {
                    if (DDL_FiltroNumError.SelectedItem.Text=="Unknow code")
                    {
                        Notificador.Mostrar("Los Errores sin codigo asociado no son Solucionables");
                    }
                    else
                    {
                        RealizaPublicacion();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }

    }

    private void RealizaPublicacion()
    {
        int i = 0;
        CheckBox filaCheckBox = new CheckBox();
        List<string> skus = new List<string>();
        while (i < GRD_Errores.Rows.Count)
        {
            filaCheckBox = (CheckBox)GRD_Errores.Rows[i].FindControl("CHK_Seleccion");
            if (filaCheckBox.Checked)
            {
                string ean13 = filaCheckBox.Attributes["ID"].ToString();
                skus.Add(ean13);
            }
            i++;
        }

        //SimulateCallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.ErrorHandler.ToString(), string.Empty);
        CallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.ErrorHandler.ToString(), string.Empty);
        Notificador.Mostrar("Se ha registrado correctamente la solicitud. Una vez haya finalizado su tratamiento se le enviará un correo con el resultado.");
    }

    private void SimulateCallErrorHandler(List<string> skus, string typeProcess, string ExecManualNumber)
    {
        //llamada a proceso 
        //Parametros
        //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
        //ExecManualNumber                      1 
        //TypeReadOption                        BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
        //UpdateDataOptions                     GETINFORMATION = 0,UPDATEINFORMATION = 1
        //SellerID                              2
        //destinationID                         9
        //userID                                9
        //string list (eans) seleccionados      0033674403105

        string readAWSOption = "1";
        string updateAWSOption = "0";


        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            // Nombre de la tarea que ejecuta el proceso
            //name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockTask"],

            path = System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],


            // Argumentos pasados al proceso
            args =
                //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
                "\"" + typeProcess + "\" " +
                //ExecManualNumber                      1    Solo necesaria si el tipo de procesamiento es 1
                "\"" + ExecManualNumber + "\" " +
                //BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
                "\"" + readAWSOption + "\" " +
                //GETINFORMATION = 0,UPDATEINFORMATION = 1
                "\"" + updateAWSOption + "\" " +
                //SellerID                              2
                "\"" + _activeDestination.SellerID.ToString() + "\" " +
                //destinationID                         9
                "\"" + _activeDestination.Id.ToString() + "\" " +
                //userID                                9
                "\"" + _activeUser.Id.ToString() + "\" " +
                //se añade al final la lista de skus
                "\"" + string.Join("\" \"", skus.ToArray()) + "\" "
        };

        string strInfo = JsonConvert.SerializeObject(info);

        Utils.SimulateLaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"], strInfo, "/api/Process", typeProcess, ExecManualNumber, _activeDestination.SellerID, _activeDestination.Id, _activeUser.Id, skus,readAWSOption, updateAWSOption);
    }


    /// <summary>
    /// Lanza el proceso de tratamiento de errores mediante una petición HTTP al servicio REST de control
    /// </summary>
    /// <param name="skus"></param>
    /// <param name="typeProcess">Tipo de procesamiento a realizar:   ErrorHandler = 0;  public const int GenFeed = 1;   public const int GetProperties = 2;</param>
    /// <param name="ExecManualNumber">Id de ejecucion manual solo se utiliza si type process=GenFeed = 1</param>
    private void CallErrorHandler(List<string> skus, string typeProcess, string ExecManualNumber)
    {
        //llamada a proceso 
        //Parametros
        //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
        //ExecManualNumber                      1 
        //TypeReadOption                        BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
        //UpdateDataOptions                     GETINFORMATION = 0,UPDATEINFORMATION = 1
        //SellerID                              2
        //destinationID                         9
        //userID                                9
        //string list (eans) seleccionados      0033674403105

        string readAWSOption = "1";
        string updateAWSOption = "0";


        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            // Nombre de la tarea que ejecuta el proceso
            //name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockTask"],

            path = System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],


            // Argumentos pasados al proceso
            args =
                //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
                "\""+typeProcess + "\" " +
                //ExecManualNumber                      1    Solo necesaria si el tipo de procesamiento es 1
                "\"" + ExecManualNumber + "\" " +
                //BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
                "\"" + readAWSOption + "\" " +
                //GETINFORMATION = 0,UPDATEINFORMATION = 1
                "\"" + updateAWSOption + "\" " +
                //SellerID                              2
                "\"" + _activeDestination.SellerID.ToString() + "\" " +
                //destinationID                         9
                "\"" + _activeDestination.Id.ToString() + "\" " +
                //userID                                9
                "\"" + _activeUser.Id.ToString() + "\" " +
                //se añade al final la lista de skus
                "\"" + string.Join("\" \"", skus.ToArray())+ "\" "
        };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);

        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],strInfo, "/api/Process");
    }

 
    #endregion ErrorHandler
}

