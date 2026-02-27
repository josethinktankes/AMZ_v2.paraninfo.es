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

public partial class reviseImports : System.Web.UI.Page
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
      //  PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

        if (!Page.IsPostBack)
        {

            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            //if (_activeDestination == null)
            //{
            //    Response.Redirect("ListDestinations.aspx");
            //    Response.End();
            //}

            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }


            ConfigurarFormulario();

            Notificador.Mostrar("Utilice el buscador para localizar el/los proveedores de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            Buscar(string.Empty, string.Empty, this.pagina);
        }

    }

    #region EVENTOS

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            serverFilesProvider product = (serverFilesProvider)e.Row.DataItem;

            try
            {
                HyperLink LNK_Provider = (HyperLink)e.Row.FindControl("LNK_Provider");
                HyperLink LNK_ProviderErrors = (HyperLink)e.Row.FindControl("LNK_ProviderErrors");
                Label LBL_FechaSolicitud = (Label)e.Row.FindControl("LBL_FechaSolicitud");
                Label LBL_LastUpdate = (Label)e.Row.FindControl("LBL_LastUpdate");
                Label LBL_Tamanio = (Label)e.Row.FindControl("LBL_Tamanio");
                Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");
                Label LBL_Situacion = (Label)e.Row.FindControl("LBL_Situacion");
                Label LBL_Pendientes = (Label)e.Row.FindControl("LBL_Pendientes");
                Label LBL_NumberOfProductsOnFile = (Label)e.Row.FindControl("LBL_NumberOfProductsOnFile");

                string name = Path.GetFileNameWithoutExtension(product.Name);
                name = name.Substring(name.Length - 4, 4);
                if (Regex.Match(name, @"\d{4}$").Success)
                {
                    LNK_Provider.Attributes.Add("class", "label label-warning");
                    LNK_Provider.Attributes.Add("title", "El fichero es posible que se haya generado de forma automática");
                }
                LNK_Provider.Text = product.Name;
                LNK_Provider.ToolTip = "Fichero cargado en la herramienta";



                ProductLoadBLL loadBll = new ProductLoadBLL();
                ProductLoad load = loadBll.Get(product.Name);
                if (load != null)
                {
                    int State = load.Status;
                    //if ((load.Status == Constants.ProductLoadStatus.PROCESSING))
                    //{
                    //    ExecutionBLL bll = new ExecutionBLL();
                    //    List<Execution> results = bll.ListByProductLoad(_activeUser.Seller.Id, load.ID);
                    //    if ((results.Count > 0) &&
                    //        (results.Where(o => o.State == Constants.ExecutionStates.RESPONSEPROCESSED).ToList().Count() == results.Count))
                    //        State = Constants.ProductLoadStatus.PROCESSED;
                    //}

                    if (State == Constants.ProductLoadStatus.PROCESSEDWITHERRORS)
                    {
                        LNK_ProviderErrors.Attributes.Add("class", "label label-warning");
                        LNK_ProviderErrors.Attributes.Add("title", "Errores localizados en el fichero");
                        LNK_ProviderErrors.Text = product.Name;
                        LNK_ProviderErrors.NavigateUrl = Configuration.GetValue("errorUrl") + load.FileName;
                    }
                    else
                        LNK_ProviderErrors.Visible = false;



                    switch (State)
                    {
                        case Constants.ProductLoadStatus.ERROR:
                            {
                                LBL_Situacion.Text = "FINALIZADO";
                                LBL_Pendientes.Visible = false;
                                LBL_Estado.Text = "ERROR";
                                LBL_NumberOfProductsOnFile.Text = load.ErrorMessage;
                                LBL_NumberOfProductsOnFile.CssClass = "label label-important";

                                LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;

                                break;
                            }
                        case Constants.ProductLoadStatus.PENDING:
                            {
                                LBL_Estado.Text = "PENDIENTE";
                                //LNK_Provider.NavigateUrl = Configuration.GetValue("pendingUrl") + load.FileName;
                                break;
                            }
                        case Constants.ProductLoadStatus.PROCESSED:
                            {
                                LBL_Situacion.Text = "FINALIZADO";
                                LBL_Pendientes.Visible = false;
                                LBL_Estado.Text = "PROCESADO";
                                LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;
                                break;
                            }
                        case Constants.ProductLoadStatus.PROCESSEDWITHERRORS:
                            {
                                LBL_Situacion.Text = "FINALIZADO";
                                LBL_Pendientes.Visible = false;
                                LBL_Estado.Text = "PROCESADO CON ERRORES";
                                LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;
                                break;
                            }
                        case Constants.ProductLoadStatus.PROCESSING:
                            {
                                LBL_Estado.Text = "PROCESANDO...";
                                LBL_Estado.Attributes.Add("class", "label label-warning");
                                //LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;

                                //se añade informacion adicional de la situacion de la importacion
                                //LBL_Situacion.Visible = true;
                                //se buscan los datos de la carga
                                string txt_situacion = string.Empty;

                                ProductLoadProviderBLL relBll = new ProductLoadProviderBLL();
                                List<ProductLoadProvider> list = relBll.List(load.ID);

                                //se añaden los procesados
                                foreach (ProductLoadProvider plp in list)
                                {
                                    Destination destination = new DestinationBLL().Get(plp.destinationID);
                                    Seller seller = new SellerBLL().GetSeller(plp.sellerID);
                                    txt_situacion = string.Format(string.IsNullOrEmpty(txt_situacion) ? "<b>Finalizados:</b><br>{1}" : "{0}<br>{1}", txt_situacion, seller.Name + " - " + destination.Name);
                                }
                                //se añade text
                                LBL_Situacion.Text = txt_situacion;
                                LBL_Situacion.Attributes.Add("class", "label label-success");
                                LBL_Situacion.Attributes.Add("style", "line-height: 1.8;font-size: 100%;");
                                //se añaden los pendientes
                                if (load.ProviderID.HasValue)
                                {
                                    ProviderBLL pbll = new ProviderBLL();
                                    Provider p = pbll.Get(load.ProviderID.Value);

                                    List<int> listSellers = new ProviderBLL().GetProviderSellersIDs(p.Name);
                                    // Guardar todos los (SellerID, DestinationID) de activeDestinations
                                    var activeSellerDestinations = new List<Tuple<int, int>>();
                                    foreach (int sellerID in listSellers)
                                    {
                                        var activeDestinations = new DestinationBLL().List(sellerID, false);
                                        foreach (var destination in activeDestinations)
                                        {
                                            activeSellerDestinations.Add(Tuple.Create(sellerID, destination.Id));
                                        }
                                    }
                                    // Filtrar solo los que NO están en list
                                    var notInList = activeSellerDestinations
                                        .Where(sd => !list.Any(plp => plp.sellerID == sd.Item1 && plp.destinationID == sd.Item2))
                                        .ToList();

                                    // Mostrar o construir el texto
                                    string txt_pendiente = string.Empty;
                                    foreach (var sd in notInList)
                                    {
                                        var seller = new SellerBLL().GetSeller(sd.Item1);
                                        var destination = new DestinationBLL().Get(sd.Item2);

                                        txt_pendiente = string.Format(
                                            string.IsNullOrEmpty(txt_pendiente) ? "<b>Pendientes:</b><br>{1}" : "{0}<br>{1}",
                                            txt_pendiente,
                                            seller.Name + " - " + destination.Name
                                        );
                                    }
                                    //se añade text
                                    LBL_Pendientes.Text = txt_pendiente;
                                    LBL_Pendientes.Attributes.Add("class", "label label-important");
                                    LBL_Pendientes.Attributes.Add("style", "line-height: 1.8;font-size: 100%;");
                                }


                                break;
                            }
                    }
                    LBL_FechaSolicitud.Text = load.RequestDate.ToString();
                    LBL_LastUpdate.Text = load.ResponseDate.ToString();
                    //LNK_Provider.NavigateUrl = "LoadInformation.aspx?id=" + load.ID;
                    //LNK_Provider.ToolTip = "Pulse para acceder a la informacion de carga de este fichero";
                    if (load.Status != Constants.ProductLoadStatus.ERROR)
                    {
                        if (load.NumberOfProductsOnFile != null)
                        {
                            LBL_NumberOfProductsOnFile.Text = load.NumberOfProductsOnFile + " producto/s";
                        }
                        if (load.NumberOfProductsOnFileToUpdate != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.NumberOfProductsOnFileToUpdate + " a actualizar";
                        }
                        if (load.NumberOfErrorsOnFile != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.NumberOfErrorsOnFile + " erroneos";
                        }
                        if (load.numWarnings != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.numWarnings + " warnings";
                        }
                        if (load.numPriceAlerts != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.numPriceAlerts + " alertas de precio";
                        }
                        if (load.numDuplicates != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.numDuplicates + " repetidos";
                        }
                        if (load.numPendings != null)
                        {
                            LBL_NumberOfProductsOnFile.Text += " " + load.numPendings + " pendientes    ";
                        }
                    }
                }
                else
                {
                    LNK_Provider.Attributes.Add("class", "label label-warning");
                    LNK_Provider.ToolTip = "No existe informacion asociada a este fichero";
                }
                //LBL_LastUpdate.Text = product.CreationDate.ToString();
                LBL_Tamanio.Text = product.Length.ToString();


                //CHK_Seleccion.Attributes.Add("ID", product.Sku);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }
    protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        int productLoadID = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "ListDetalle")
        {
            try
            {

                ProductLoadBLL loadBll = new ProductLoadBLL();
                ProductLoad load = loadBll.Get(productLoadID);
                if (load != null)
                {
                    //LNK_ViewInformation.NavigateUrl = "LoadInformation.aspx?id=" + productLoadID;
                    Session["idLoad"] = productLoadID;
                    this.Page.Response.Redirect(string.Format("LoadInformation.aspx?id={0}", productLoadID));
                }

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
            string proveedor = ObtenerProveedorSeleccionado();
            string status = ObtenerStatusSeleccionado();
            if ((!string.IsNullOrEmpty(proveedor)))
            {
                Notificador.Mostrar("Introduce algún criterio de búsqueda para acotar los resultados. ");
                return;
            }

            Buscar( proveedor,status, 0);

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

            string proveedor = ObtenerProveedorSeleccionado();
            string status = ObtenerStatusSeleccionado();
            Buscar(proveedor,status, 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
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

        Buscar(ObtenerProveedorSeleccionado(),ObtenerStatusSeleccionado(), e.NewPageIndex);
    }

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {
        //CargarFiltroEstado();
        CargarFiltroProveedor();
        CargarFiltroStatus();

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
    private void CargarFiltroStatus()
    {
        try
        {
            SortedList<string, int> status = new SortedList<string, int>();
            status.Add("PENDIENTE",Constants.ProductLoadStatus.PENDING);
            status.Add("PROCESANDO",Constants.ProductLoadStatus.PROCESSING);
            status.Add("PROCESADO", Constants.ProductLoadStatus.PROCESSED);
            status.Add("PROCESADO CON ERRORES",Constants.ProductLoadStatus.PROCESSEDWITHERRORS);
            status.Add("ERROR",Constants.ProductLoadStatus.ERROR);
            status.Add("PROCESADO CON WARNINGS",Constants.ProductLoadStatus.PROCESSEDWITHWARNINGS);


            DDL_FiltroStatus.Items.Clear();

            if (status != null && status.Count > 0)
            {
                DDL_FiltroStatus.DataTextField = "Key";
                DDL_FiltroStatus.DataValueField = "Value";

                DDL_FiltroStatus.DataSource = status;
                DDL_FiltroStatus.DataBind();
            }

            DDL_FiltroStatus.Items.Insert(0, new ListItem("Todos los estados", "-1"));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los estados. " + ex.Message);
        }

    }

    private static List<serverFilesProvider> findProviderFiles(string providerName, string status, DateTime dateFrom, DateTime dateTo)
    {
        //System.IO.DriveInfo di = new System.IO.DriveInfo(@"C:\inetpub\wwwroot\amz.paraninfo.es\Uploads\processed");
        string path = Configuration.GetValue("processedPath");// @"C:\temp\amz.paraninfo.es\procesed";
        string pendingpath = Configuration.GetValue("pendingWatcherPath");

        //Busqueda en los ficheros procesados
        System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo(path);
        System.IO.FileInfo[] fileNames = dirInfo.GetFiles("*.*").Where(o => o.CreationTime > dateFrom && o.CreationTime < dateTo).ToArray();

        List<serverFilesProvider> providers = new List<serverFilesProvider>();
        foreach (System.IO.FileInfo fi in fileNames)
        {

            serverFilesProvider provider = new serverFilesProvider();
            ProductLoad load = getLoad(fi.Name);
            if ((load != null) && (load.RequestDate > dateFrom) && (load.RequestDate < dateTo))
            {
                if (!(string.IsNullOrEmpty(status))&&(int.Parse(status) != -1) && (load.Status != int.Parse(status)))
                    continue;
                provider.idLoad = load.ID;
                provider.Name = fi.Name;
                provider.CreationDate = load.RequestDate;// fi.CreationTime;
                provider.Length = fi.Length;
                if (((string.IsNullOrEmpty(status))|| (load.Status==int.Parse(status)))&&((fi.Name.ToUpper().Contains(providerName.ToUpper())) || (fi.Name.ToUpper().Contains(providerName.ToUpper().Replace(' ', '_'))) || (string.IsNullOrEmpty(providerName))))
                    providers.Add(provider);
            }
        }

        //Busqueda en los ficheros pendientes de procesando
        System.IO.DirectoryInfo dirInfoPendin = new System.IO.DirectoryInfo(pendingpath);
        System.IO.FileInfo[] fileNamesPending = dirInfoPendin.GetFiles("*.*",SearchOption.AllDirectories).Where(o => (o.LastWriteTime > dateFrom || o.CreationTime > dateFrom) && o.CreationTime < dateTo).ToArray();

        foreach (System.IO.FileInfo fi in fileNamesPending)
        {
            //LoggerTxt.AddEvent("Pendiente: '" +fi.Name);
            serverFilesProvider provider = new serverFilesProvider();
            ProductLoad load = getLoad(fi.Name);
            if ((load != null)&&(load.RequestDate> dateFrom)&&(load.RequestDate< dateTo))
            {
                if ((!string.IsNullOrEmpty(status))&&(int.Parse(status) != -1) && (load.Status != int.Parse(status)))
                    continue;
                provider.idLoad =load.ID;
                provider.Name = fi.Name;
                provider.CreationDate = load.RequestDate;//fi.CreationTime;
                provider.Length = fi.Length;
                if (((string.IsNullOrEmpty(status)) || (load.Status == int.Parse(status))) && (((fi.Name.ToUpper().Contains(providerName.ToUpper())) || (fi.Name.ToUpper().Contains(providerName.ToUpper().Replace(' ', '_'))) || (string.IsNullOrEmpty(providerName)))))
                    providers.Add(provider);
            }
        }
            return providers;
    }

    private static ProductLoad getLoad(string name)
    {
        ProductLoadBLL loadBll = new ProductLoadBLL();
        ProductLoad load = loadBll.Get(name);
        if (load != null)
        {
            return load;
        }
        return null;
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
    /// <summary>
    /// Obtiene un rango de fechas de un string con el formato "{fecha_desde} - {fecha_hasta}"
    /// </summary>
    /// <param name="dateRangeSource"></param>
    /// <returns></returns>
    public Tuple<DateTime, DateTime> ToDateRange(string dateRangeSource)
    {
        const string pattern = @"(.*) *\- *(.*)";

        if (!Regex.IsMatch(dateRangeSource, pattern))
            throw new ArgumentException();

        var match = Regex.Match(dateRangeSource, pattern);

        var from = DateTime.Parse(match.Groups[1].Value);
        var to = DateTime.Parse(match.Groups[2].Value).AddHours(23).AddMinutes(59).AddSeconds(59);

        return from.Date == to.Date ?
            Tuple.Create(from, DateTime.Now) :
            Tuple.Create(from, to);
    }

    private void Buscar(string proveedor, string status, int pagina)
    {
        List<serverFilesProvider> list = new List<serverFilesProvider>();
        int numDias = int.Parse(Configuration.GetValue("processedPathDays"));
        DateTime DateFrom= DateTime.Now.AddDays(-numDias);
        DateTime DateTo = DateTime.Now;
        if (TXT_DateRange.Text.Trim() != "")
        {
            var range = ToDateRange(TXT_DateRange.Text.Trim());
             DateFrom = new DateTime(range.Item1.Ticks);
             DateTo = new DateTime(range.Item2.Ticks);

        }
        HDN_DateFrom.Value = DateFrom.ToString("dd/MM/yyyy");
        HDN_DateTo.Value = DateTo.ToString("dd/MM/yyyy");
        list.AddRange(findProviderFiles(proveedor,status, DateFrom, DateTo));

        int resultCount =list.Count;
        //LoggerTxt.AddEvent("Listado localizado: '" + proveedor+ " " + list.Count);

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado ficheros para los proveedores seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {

            List<serverFilesProvider> resultados = new List<serverFilesProvider>();

            try
            {
                resultados = list.OrderByDescending(o => o.CreationDate).ToList(); 
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de alertas. Detalle: <" + ex.Message + ">");
            }

            GRD_Libros.DataSource = resultados;
            GRD_Libros.DataBind();

 
            ActualizarResumenTotales(resultCount);
        }

        //PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString()+" ("+ HDN_DateFrom.Value + " - "+ HDN_DateTo.Value + ") ";
    }

 
    private string ObtenerProveedorSeleccionado()
    {
        if (DDL_FiltroProveedor.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroProveedor.SelectedValue;
    }

    private string ObtenerStatusSeleccionado()
    {
        if (DDL_FiltroStatus.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroStatus.SelectedValue;
    }

    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion


    //#region PAGINADOR

    //public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    //{
    //    try
    //    {
    //        pagina = p.page;

    //        Buscar(ObtenerProveedorSeleccionado(), pagina);
    //    }
    //    catch (Exception Ex)
    //    {
    //        Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
    //    }
    //}

    //#endregion
}