using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class reviseStockSincronize : System.Web.UI.Page
{
    static int maxRetry = 100;
    static int SleepTimeMS = 10000;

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
      //  PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

        if (!Page.IsPostBack)
        {
            if (_activeUser == null)
            {
                Response.Redirect("/Default.aspx");
            }
            Session["counterrors"] = 0;
            Session["porcent"] = 0;
            Session["message"] = "A través del buscador se ejecutan llamadas MWS para comprobar la sincronización entre nuestros productos y Seller Central (Proceso costoso en tiempo)";
            refreshProgress();


            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }


            ConfigurarFormulario();

            Notificador.Mostrar("Utilice el buscador para localizar el/los mercados de su interés");


        }

    }
    protected void TMrefresh_Tick(object sender, EventArgs e)
    {
        refreshProgress();
    }
    private void refreshProgress()
    {
        int porcent = Convert.ToInt32( Session["porcent"]); //string.IsNullOrEmpty(LIT_progress.Text) ? 0 : Convert.ToInt32(LIT_progress.Text.Replace('%', ' ').Trim());
        if ((porcent>=0)&& (porcent <= 100))
        {
            DIV_PRogress.Style.Clear();
            DIV_PRogress.Attributes.Add("aria-valuenow", string.Format("{0}", porcent));
            DIV_PRogress.Style.Add("width", string.Format("{0}%", porcent));
            LIT_progress.Text = Session["porcent"] + "%";
            LBL_ProgressHelp.Text = Session["message"].ToString();
        }
        else
        {
            UpdatePanel2.Visible = false;
        }
    }
    private void loadListAndProgress(int porcent, string message)
    {
        Session["porcent"] = porcent;
        Session["message"] = message;
    }

    #region EVENTOS
    private ProductDetail CompleteProductWithProviderDefaultInfo(ProductDetail productDetail, Provider providerInFileSeller)
    {
        if (productDetail.Quantity == -1)
        {
            if (providerInFileSeller.DefaultQuantity != null)
            {
                productDetail.Quantity = providerInFileSeller.DefaultQuantity.Value;
            }
        }

        if (productDetail.LowPriceLimitPercent == null)
        {
            if (providerInFileSeller.DefaultLowPriceLimitPercent != null)
            {
                productDetail.LowPriceLimitPercent = providerInFileSeller.DefaultLowPriceLimitPercent;
            }
        }

        return productDetail;
    }
    public bool IsProviderProductComplete(ProductLocal product, out string causaError)
    {
        ProductDetailBLL productDetailBLL = new ProductDetailBLL();
        ProductDetail productDetail = productDetailBLL.Get(product.sellerId, product.Sku);
        if (productDetail == null)
        {
            causaError = "Sku no localizado";
            return false;

        }
        ListaNegraBLL listanegraBLL = new ListaNegraBLL();
        ListaNegra listaNegra = listanegraBLL.Get(productDetail.Sku);
        if (listaNegra != null)
        {
            causaError = "Producto en lista negra";
            return false;
        }

        Provider providerInFileDestination;
        providerInFileDestination = new ProviderBLL().Get(productDetail.Provider, product.sellerId);
        if ((providerInFileDestination == null) || (providerInFileDestination.Blocked))
        {
            causaError= "El proveedor no existe ó esta bloqueado en el sistema";
            return false;
        }

        productDetail = CompleteProductWithProviderDefaultInfo(productDetail, providerInFileDestination);


        if (productDetail.Quantity != -1 && productDetail.Price.HasValue && productDetail.Price.Value > 0 && productDetail.Tax.HasValue && productDetail.Tax.Value > 0 && productDetail.LowPriceLimitPercent.HasValue && productDetail.LowPriceLimitPercent.Value > 0 && productDetail.Sku != string.Empty && productDetail.Name != string.Empty)
        {
            if (productDetail.Price.Value < providerInFileDestination.MinimumPrice)
            {
                causaError = Constants.IncompleteProductsErros.MINIMOPROVEEDOR + providerInFileDestination.Name;
                return false;
            }
            else if (providerInFileDestination.MinimumQuantity.HasValue && (productDetail.Quantity < providerInFileDestination.MinimumQuantity) && productDetail.Quantity > 0)
            {
                causaError = Constants.IncompleteProductsErros.STOCKPROVEEDOR + providerInFileDestination.Name;
                return false;
            }

            // El producto cumple las condiciones minimas para estar en el sistema
            causaError = string.Empty;
            return true;
        }
        else
        {
            causaError = "Unknow";

            if (!productDetail.Price.HasValue || productDetail.Price.Value <= 0)
            {
                causaError = Constants.IncompleteProductsErros.PRECIO;
            }
            if (!productDetail.Tax.HasValue || productDetail.Tax.Value <= 0)
            {
                causaError = Constants.IncompleteProductsErros.IMPUESTO;
            }
            if (!productDetail.LowPriceLimitPercent.HasValue || productDetail.LowPriceLimitPercent.Value <= 0)
            {
                causaError = Constants.IncompleteProductsErros.LOWLIMIT;
            }
            if (string.IsNullOrEmpty(productDetail.Name))
            {
                causaError = Constants.IncompleteProductsErros.NAME;
            }
            if (string.IsNullOrEmpty(productDetail.Sku))
            {
                causaError = Constants.IncompleteProductsErros.SKU;
            }
            if (productDetail.Quantity == -1)
            {
                causaError = Constants.IncompleteProductsErros.INVALIDQUANTITY;
            }
        }
        return false;
    }

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductLocal product = (ProductLocal)e.Row.DataItem;

            try
            {
                if (product != null)
                {
                    Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                    Label LBL_Proveedor = (Label)e.Row.FindControl("LBL_Proveedor");
                    Label LBL_stockLocal = (Label)e.Row.FindControl("LBL_stockLocal");
                    Label LBL_stockSellerCentral = (Label)e.Row.FindControl("LBL_stockSellerCentral");
                    Label LBL_LastUpdate = (Label)e.Row.FindControl("LBL_LastUpdate");
                    Label LBL_UpdateOK = (Label)e.Row.FindControl("LBL_UpdateOK");

                    //LBL_LastUpdate.Text = product.CreationDate.ToString();
                    LBL_Sku.Text = product.Sku;
                    LBL_Proveedor.Text = product.Provider;
                    LBL_stockLocal.Text = product.stockLocal.ToString();
                    LBL_stockLocal.Attributes.Add("class", "label label-warning");
                    LBL_stockSellerCentral.Text = product.stockSellercentral.ToString();
                    LBL_LastUpdate.Text = product.LastUpdate.Value.ToString("dd/MM/yyyy HH:mm:ss");

                    string causaError = string.Empty;
                    bool productOK = IsProviderProductComplete(product, out causaError);
                    if (!productOK)
                    {
                        LBL_UpdateOK.Text = causaError;
                    }
                    else
                    {
                        LBL_UpdateOK.Text = "Producto Pendiente Actualización";
                        LBL_UpdateOK.Attributes.Add("class", "label label-danger");
                        Session["counterrors"] = Convert.ToInt32(Session["counterrors"]) + 1;
                    }

                }
                //CHK_Seleccion.Attributes.Add("ID", product.Sku);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("GRD_Libros_RowDataBound: " + ex.ToString());
                return;
            }
        }
    }
    
    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            string proveedor = ObtenerProveedorSeleccionado();
            if ((!string.IsNullOrEmpty(proveedor)))
            {
                Notificador.Mostrar("Introduce algún criterio de búsqueda para acotar los resultados. ");
                return;
            }

            Buscar( proveedor, 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("BTN_Buscar_Click: "+ex.Message);
        }
    }

    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {
            string proveedor = ObtenerProveedorSeleccionado();
            Buscar(proveedor, 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("BTN_Filtrar_Click: " + ex.Message);
        }
    }

    protected void BTN_Marcar_Click(object sender, EventArgs e)
    {
        try
        {
            int numBorrados = 0;
            if (Session["listadoErrores"] != null)
            {
                List<ProductLocal> list = (List<ProductLocal>)Session["listadoErrores"];
                ProviderLastStatusBLL lastBll = new ProviderLastStatusBLL();
                foreach (ProductLocal p in list)
                {
                    lastBll.DeleteSkuProvider(p.Provider, p.Sku);
                    numBorrados++;
                }
                Notificador.Mostrar(string.Format("Eliminado el historico de procesados de {0} productos", numBorrados));
            }
            else {
                Notificador.Mostrar(string.Format("No existen productos a eliminar"));

            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("BTN_Marcar_Click: " + ex.Message);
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

        Buscar(ObtenerProveedorSeleccionado(), e.NewPageIndex);
    }

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {
        CargarFiltroSeller();
        int idseller = Convert.ToInt32(DDL_FiltroSeller.SelectedValue);
        CargarFiltroDestination(idseller);
        CargarFiltroProveedor();

    }


    private void CargarFiltroSeller()
    {
        try
        {
            List<Seller> enabledSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id);
            DDL_FiltroSeller.Items.Clear();

            if (enabledSellers != null && enabledSellers.Count > 0)
            {
                DDL_FiltroSeller.DataTextField = "Name";
                DDL_FiltroSeller.DataValueField = "Id";

                DDL_FiltroSeller.DataSource = enabledSellers.Where(o=>o.Blocked==false).OrderBy(o => o.Name);
                DDL_FiltroSeller.DataBind();
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los sellers. " + ex.Message);
        }

    }
    protected void DDL_FiltroSeller_IndexChanged(object sender, EventArgs e)
    {
        int idSeller = Convert.ToInt32(this.DDL_FiltroSeller.SelectedItem.Value);

        CargarFiltroDestination(idSeller);
        ActualizarResumenTotales(0);
        GRD_Libros.DataSource = null;
        GRD_Libros.DataBind();
        Session["listadoErrores"] = null;
        Session["porcent"] = 0;
        Session["message"] = "A través del buscador se ejecutan llamadas MWS para comprobar la sincronización entre nuestros productos y Seller Central (Proceso costoso en tiempo)";
        refreshProgress();
    }
    private void CargarFiltroDestination(int idSeller)
    {
        try
        {
            List<Destination> enabledDestinations = new DestinationBLL().List(idSeller,false);
            DDL_FiltroDestination.Items.Clear();

            if (enabledDestinations != null && enabledDestinations.Count > 0)
            {
                DDL_FiltroDestination.DataTextField = "Name";
                DDL_FiltroDestination.DataValueField = "Id";

                DDL_FiltroDestination.DataSource = enabledDestinations.OrderBy(o => o.Name);
                DDL_FiltroDestination.DataBind();
            }

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los destinations. " + ex.Message);
        }

    }
    protected void DDL_FiltroDestination_IndexChanged(object sender, EventArgs e)
    {
        ActualizarResumenTotales(0);
        GRD_Libros.DataSource = null;
        GRD_Libros.DataBind();
        Session["listadoErrores"] = null;
        Session["porcent"] = 0;
        Session["message"] = "A través del buscador se ejecutan llamadas MWS para comprobar la sincronización entre nuestros productos y Seller Central (Proceso costoso en tiempo)";
        refreshProgress();
    }
 

    private void CargarFiltroProveedor()
    {
        try
        {
            List<serverFilesProvider> providers = findProviderNames();


            DDL_FiltroProveedor.Items.Clear();

            if (providers != null && providers.Count > 0)
            {
                DDL_FiltroProveedor.DataTextField = "Name";
                DDL_FiltroProveedor.DataValueField = "Name";

                DDL_FiltroProveedor.DataSource = providers.OrderBy(o => o.Name);
                DDL_FiltroProveedor.DataBind();
            }

            DDL_FiltroProveedor.Items.Insert(0, new ListItem("Todos los proveedores", "-1"));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }

    //private List<ProductLocal> findProviderProducts(string providerName, Seller _Seller, Destination _Destination)
    //{
    //    //System.IO.DriveInfo di = new System.IO.DriveInfo(@"C:\inetpub\wwwroot\amz.paraninfo.es\Uploads\processed");
    //    string reportsPath = Configuration.GetValue("RutaReports").ToString();

    //    DateTime dateTo = DateTime.Now;
    //    DateTime dateFrom = DateTime.Now.AddDays(-1);
    //    System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo(reportsPath);
    //    System.IO.FileInfo[] fileNames = dirInfo.GetFiles("*.*").Where(o => o.CreationTime > dateFrom && o.CreationTime < dateTo).ToArray();

    //    List<ProductLocal> products = new List<ProductLocal>();
    //    bool enc = false;
    //    foreach (System.IO.FileInfo fi in fileNames)
    //    {
    //        if (fi.Name.Contains("FLAT_FILE_OPEN_LISTINGS_DATA"))
    //        {
    //            enc = true;
    //            SortedList<string, int> listadoSellerCentral = new SortedList<string, int>();
    //            CsvObject csv = null;
    //            csv = CsvObject.ReadCSV(AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_FLAT_FILE_OPEN_LISTINGS_DATA_, fi.FullName, '\t', 1);
    //            int intLines = csv.Data.Count();
    //            if (csv != null)
    //            {
    //                int numcolumn = csv.GetPosition("sku");
    //                int numcolumnQuantity = csv.GetPosition("quantity");
    //                if (numcolumn == -1)
    //                    numcolumn = 0;
    //                ProductBLL productBLL = new ProductBLL(_Seller, _Destination);
    //                System.Threading.Tasks.Parallel.ForEach(csv.Data, new System.Threading.Tasks.ParallelOptions
    //                { MaxDegreeOfParallelism = 40 }, row =>
    //                //foreach (var row in csv.Data)
    //                {
    //                    try
    //                    {
    //                        intLines--;
    //                        string SKU = row[numcolumn];
    //                        int quantity = 0;
    //                        int.TryParse(row[numcolumnQuantity], out quantity);
    //                        //string ItemCondition = row[csv.GetPosition("item-condition")];
    //                        if (!string.IsNullOrEmpty(SKU))
    //                        {
    //                            //listadoSellerCentral.Add(SKU, quantity);
    //                            Product product = productBLL.Get(SKU);
    //                            if((product!=null)&& 
    //                            (product.State==AmazonRepricingClasses.Utils.Constants.ProductStates.ACTIVE)&&
    //                            (product.Detail.Quantity!=quantity))
    //                            {
    //                                ProductLocal local = new ProductLocal();
    //                                local.Sku = SKU;
    //                                local.Provider = product.Detail.Provider;
    //                                local.LastUpdate = product.LastProcessingDate.Value;
    //                                local.stockLocal = product.Detail.Quantity;
    //                                local.stockSellercentral = quantity;
    //                                products.Add(local);
    //                            }

    //                        }
    //                    }
    //                    catch (Exception ex) { }
    //                });
    //                //se recorren todos los productos de AMZ, si estan activos tienen stock y no estan en la lista de skus, se añade al feed de productos.
    //            }
    //        }


    //    }
    //    if (!enc)
    //    {
    //        Notificador.Mostrar("No se ha encontrado fichero de SellerCentral, comprobar descargas.");
    //    }
    //    return products;
    //}
    private CsvObject GetCsvReport( Destination destination, Seller seller, string reportType, string reportsPath)
    {
        CsvObject csv = null;
        //string reportType = AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DEFECT_DATA_;
        try
        {
            mwsReport Report = new mwsReport(maxRetry, SleepTimeMS, destination, seller);
            loadListAndProgress(10, string.Format("Informe {0} -{1} descargado", AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, destination.Name));
            refreshProgress();
            string csvReport = Report.GetReport(reportsPath, reportType);
            if (string.IsNullOrEmpty(csvReport))
                return csv;
            loadListAndProgress(15, string.Format("Leyendo informe {0} - {1} descargado", AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, destination.Name));
            refreshProgress();
            csv = CsvObject.ReadCSV(maxRetry,SleepTimeMS, reportType, csvReport, '\t', 1);
        }
        catch (Exception ex)
        {
            throw ex;
          //  Notificador.Mostrar( "Tratamiento  de Report [" + reportType + "] para destination [" + destination.Name + "] "+ex);
        }
        return csv;
    }
    private List<ProductLocal> findProviderProducts(Seller _Seller, Destination _Destination)
    {
        int valorDiferenciaSincronize = Convert.ToInt32(Configuration.GetValue("SincronizeDiff"));

        //System.IO.DriveInfo di = new System.IO.DriveInfo(@"C:\inetpub\wwwroot\amz.paraninfo.es\Uploads\processed");
        string reportsPath = Configuration.GetValue("RutaReports").ToString();
        List<ProductLocal> products = new List<ProductLocal>();

        CsvObject csv = null;
        if ((Session["reports"] != null) && (((SortedList<string, List<ProductLocal>>)Session["reports"])).Keys.Contains(_Seller.Id.ToString() + _Destination.Id.ToString()))
        {
            loadListAndProgress(60, string.Format("Ya existe consulta de products de informe {0} -{1} ", AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, _Destination.Name));
            products = ((SortedList<string, List<ProductLocal>>)Session["reports"])[_Seller.Id.ToString() + _Destination.Id.ToString()];

            return products;
        }
        else
        {
            loadListAndProgress(10, string.Format("Ejecutando llamada MWS para descargar informe {0} -{1}", AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, _Destination.Name));
            csv = GetCsvReport(_Destination, _Seller, AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, reportsPath);
            SortedList<string, int> listadoSellerCentral = new SortedList<string, int>();
            if (csv != null)
            {
                int intLines = csv.Data.Count();
                loadListAndProgress(15, string.Format("Tratando {0} lineas de informe {1} - {2}", intLines, AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, _Destination.Name));
                int numcolumn = csv.GetPosition("seller-sku");
                int numcolumnQuantity = csv.GetPosition("quantity");
                if (numcolumn == -1)
                    numcolumn = 0;
                foreach (var row in csv.Data)
                {
                    try
                    {
                        string SKU = row[numcolumn];
                        int quantity = 0;
                        int.TryParse(row[numcolumnQuantity], out quantity);
                        //string ItemCondition = row[csv.GetPosition("item-condition")];
                        if (!string.IsNullOrEmpty(SKU))
                        {
                            listadoSellerCentral.Add(SKU, quantity);
                        }
                    }
                    catch (Exception ex) { }
                }
                ProductBLL productBLL = new ProductBLL(_Seller, _Destination);
                int page = 0;
                int numRowsPage = 5000;
                List<Product> listproducts = new List<Product>();
                listproducts.Add(productBLL.Get("8420707088477"));
                //List<Product> listproducts = productBLL.ListAllToRefresh(Constants.ProductStates.ACTIVE, page, numRowsPage);
                while (listproducts.Count() > 0)
                {
                    int countRow = 0;
                    //se procesa la lista obtenida
                    int progress = 15 + page <= 95 ? 15 + page : 95;
                    loadListAndProgress(progress, string.Format("Tratando pagina {0} Productos por pagina {1} totales {2} - {3}", page, listproducts.Count(), listproducts.Count() * page, _Destination.Name));
                    System.Threading.Tasks.Parallel.ForEach(listproducts, new System.Threading.Tasks.ParallelOptions
                    { MaxDegreeOfParallelism = 25 }, p =>
                    //foreach (Product p in listproducts)
                    {
                        try
                        {
                            countRow++;
                            if ((!listadoSellerCentral.Keys.Contains(p.Sku) && (p.Detail.Quantity > valorDiferenciaSincronize))
                                ||
                                ((listadoSellerCentral.Keys.Contains(p.Sku))
                                &&
                                (Math.Abs(listadoSellerCentral[p.Sku]- p.Detail.Quantity)>valorDiferenciaSincronize)
                                &&
                                //(p.LastProcessingDate.Value < DateTime.Now.AddDays(-1))
                                //&&
                                (p.State == AmazonRepricingClasses.Utils.Constants.ProductStates.ACTIVE)))
                            {
                                ProductLocal local = new ProductLocal();
                                local.Sku = p.Sku;
                                local.Provider = p.Detail.Provider;
                                local.LastUpdate = p.LastProcessingDate.Value;
                                local.stockLocal = p.Detail.Quantity;
                                local.sellerId = _Seller.Id;
                                local.destinationId = _Destination.Id;
                                local.stockSellercentral = listadoSellerCentral.Keys.Contains(p.Sku) ? listadoSellerCentral[p.Sku] : 0;
                                products.Add(local);
                                //if (products.Count() == 2)
                                //    return products;
                            }
                        }
                        catch (Exception ex) { }
                    });
                    //se obtiene la siguiente lista
                    page++;
                    listproducts = productBLL.ListAll(Constants.ProductStates.ACTIVE, page, numRowsPage);
                }

                //se recorren todos los productos de AMZ, si estan activos tienen stock y no estan en la lista de skus, se añade al feed de productos.
            }
            loadListAndProgress(95, string.Format("Fin tratamiento products de informe {0} - {1}", AmazonRepricingClasses.Utils.Constants.APIFeed_ListingReport_Type._GET_MERCHANT_LISTINGS_DATA_LITER_, _Destination.Name));

            if (Session["reports"] == null)
                Session["reports"] = new SortedList<string, List<ProductLocal>>();

            ((SortedList<string, List<ProductLocal>>)Session["reports"]).Add(_Seller.Id.ToString() + _Destination.Id.ToString(), products);
            return products;
        }
    }


    private static List<serverFilesProvider> findProviderNames()
        {
        List<serverFilesProvider> providers = new List<serverFilesProvider>();
        SellerBLL sellerBll = new SellerBLL();
        List<Seller> sellers = sellerBll.List(false);
        foreach (Seller seller in sellers)
        {
            List<Provider> listproviders = new ProviderBLL().List(seller.Id).Where(o=>o.Blocked==false).ToList();
            foreach (Provider p in listproviders)
            {
                serverFilesProvider provider = new serverFilesProvider();
                provider.Name = p.Name;
                if ((!providers.Any(o => o.Name == p.Name)))
                    providers.Add(provider);
            }
        }



        return providers;
    }

    private void Buscar(string proveedor, int pagina)
    {
        List<ProductLocal> list = new List<ProductLocal>();
        //de momento solo amazon.es
        Seller seller = new SellerBLL().GetSeller(Convert.ToInt32(DDL_FiltroSeller.SelectedValue));
        Destination dest = new DestinationBLL().Get(Convert.ToInt32(DDL_FiltroDestination.SelectedValue));
        if ((dest != null) && (dest != null))
        {
            LBL_ProgressHelp.Text = string.Format("Ejecutando llamada mws {0}", dest.Name);

            if (!string.IsNullOrWhiteSpace(proveedor))
            {
                List<ProductLocal> listbuscados = findProviderProducts(seller, dest).Where(o => o != null && o.Provider == proveedor).ToList();
                list.AddRange(listbuscados);
            }
            else
            {
                list.AddRange(findProviderProducts(seller, dest));
            }
            int resultCount = list.Count;
            loadListAndProgress(100, string.Format("Mostando Datos Obtenidos para - {0}", dest.Name));

            if (resultCount == 0)
            {
                Notificador.Mostrar("No se han encontrado productos para los proveedores seleccionados.");
                ActualizarResumenTotales(0);
                Session["listadoErrores"] = null;
                GRD_Libros.DataSource = null;
                GRD_Libros.DataBind();
            }
            else
            {


                GRD_Libros.DataSource = list.Where(o=>o!=null).OrderByDescending(o=>o.Sku).ToList();
                Session["listadoErrores"] = list;
                GRD_Libros.DataBind();


                ActualizarResumenTotales(resultCount);
            }

            ////PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);
        }
        else {
            try
            {
                Notificador.Mostrar("Buscar " + proveedor + " seller= " + DDL_FiltroSeller.SelectedValue + " Dest: " + DDL_FiltroDestination.SelectedValue);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Buscar " + proveedor );
            }

        }
    }

    private void ActualizarResumenTotales(int resultados)
    {
        if (resultados<=0)
        {
            Session["counterrors"] = 0;
        }
        LBL_ResumenContadorResultados.Text = resultados.ToString();
        LBL_ResumenContadorErrores.Text = Session["counterrors"].ToString();
    }

 
    private string ObtenerProveedorSeleccionado()
    {
        try
        {
            if (DDL_FiltroProveedor.SelectedValue == "-1")
                return string.Empty;
            else
                return DDL_FiltroProveedor.SelectedValue;
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("ObtenerProveedorSeleccionado ex:" + ex.Message);
            return string.Empty;
        }
    }

 
    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion


}