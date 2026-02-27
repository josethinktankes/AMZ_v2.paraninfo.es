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
using System.Web.UI.DataVisualization.Charting;
using System.Data;
using System.Configuration;

public partial class reviseImportsProviders : System.Web.UI.Page
{
    private List<serverFilesProvider> _resultados
    {
        get { return (List<serverFilesProvider>)Session["resultados"]; }

    }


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
            Buscar(string.Empty, this.pagina);


        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        // Add Fake Delay to simulate long running process.
        System.Threading.Thread.Sleep(10000);
        //Buscar(string.Empty, this.pagina);
    }
    #region EVENTOS

    //protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        serverFilesProvider product = (serverFilesProvider)e.Row.DataItem;

    //        try
    //        {
    //            HyperLink LNK_Provider = (HyperLink)e.Row.FindControl("LNK_Provider");
    //            Label LBL_FechaSolicitud = (Label)e.Row.FindControl("LBL_FechaSolicitud");
    //            Label LBL_LastUpdate = (Label)e.Row.FindControl("LBL_LastUpdate");
    //            Label LBL_Tamanio = (Label)e.Row.FindControl("LBL_Tamanio");
    //            Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");
    //            Label LBL_NumberOfProductsOnFile = (Label)e.Row.FindControl("LBL_NumberOfProductsOnFile");

    //            string name = Path.GetFileNameWithoutExtension(product.Name);
    //            name = name.Substring(name.Length - 4, 4);
    //            if (Regex.Match(name, @"\d{4}$").Success)
    //            {
    //                LNK_Provider.Attributes.Add("class", "label label-warning");
    //                LNK_Provider.Attributes.Add("title", "El fichero es posible que se haya generado de forma automática");
    //            }
    //            LNK_Provider.Text = product.Name;
    //            ProductLoadBLL loadBll = new ProductLoadBLL();
    //            ProductLoad load = loadBll.Get(product.Name);
    //            if (load != null)
    //            {
    //                int State = load.Status;
    //                if ((load.Status == Constants.ProductLoadStatus.PROCESSING))
    //                {
    //                    ExecutionBLL bll = new ExecutionBLL();
    //                    List<Execution> results = bll.ListByProductLoad(_activeUser.Seller.Id, load.ID);
    //                    if ((results.Count > 0) &&
    //                        (results.Where(o => o.State == Constants.ExecutionStates.RESPONSEPROCESSED).ToList().Count() == results.Count))
    //                        State = Constants.ProductLoadStatus.PROCESSED;
    //                }
    //                switch (State)
    //                {
    //                    case Constants.ProductLoadStatus.ERROR:
    //                        {
    //                            LBL_Estado.Text = "ERROR";
    //                            LBL_NumberOfProductsOnFile.Text = load.ErrorMessage;
    //                            LBL_NumberOfProductsOnFile.CssClass = "label label-important";

    //                            LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;

    //                            break;
    //                        }
    //                    case Constants.ProductLoadStatus.PENDING:
    //                        {
    //                            LBL_Estado.Text = "PENDIENTE";
    //                            LNK_Provider.NavigateUrl = Configuration.GetValue("pendingUrl") + load.FileName;
    //                            break;
    //                        }
    //                    case Constants.ProductLoadStatus.PROCESSED:
    //                        {
    //                            LBL_Estado.Text = "PROCESADO";
    //                            LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;
    //                            break;
    //                        }
    //                    case Constants.ProductLoadStatus.PROCESSEDWITHERRORS:
    //                        {
    //                            LBL_Estado.Text = "PROCESADO CON ERRORES";
    //                            LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;
    //                            break;
    //                        }
    //                    case Constants.ProductLoadStatus.PROCESSING:
    //                        {
    //                            LBL_Estado.Text = "PROCESANDO...";
    //                            LNK_Provider.NavigateUrl = Configuration.GetValue("processedUrl") + load.FileName;
    //                            break;
    //                        }
    //                }
    //                LBL_FechaSolicitud.Text = load.RequestDate.ToString();
    //                LBL_LastUpdate.Text = load.ResponseDate.ToString();
    //                //LNK_Provider.NavigateUrl = "LoadInformation.aspx?id=" + load.ID;
    //                //LNK_Provider.ToolTip = "Pulse para acceder a la informacion de carga de este fichero";
    //                if (load.Status != Constants.ProductLoadStatus.ERROR)
    //                {
    //                    if (load.NumberOfProductsOnFile != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text = load.NumberOfProductsOnFile + " producto/s";
    //                    }
    //                    if (load.NumberOfProductsOnFileToUpdate != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.NumberOfProductsOnFileToUpdate + " a actualizar";
    //                    }
    //                    if (load.NumberOfErrorsOnFile != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.NumberOfErrorsOnFile + " erroneos";
    //                    }
    //                    if (load.numWarnings != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.numWarnings + " warnings";
    //                    }
    //                    if (load.numPriceAlerts != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.numPriceAlerts + " alertas de precio";
    //                    }
    //                    if (load.numDuplicates != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.numDuplicates + " repetidos";
    //                    }
    //                    if (load.numPendings != null)
    //                    {
    //                        LBL_NumberOfProductsOnFile.Text += " " + load.numPendings + " pendientes    ";
    //                    }
    //                }
    //            }
    //            else
    //            {
    //                LNK_Provider.Attributes.Add("class", "label label-warning");
    //                LNK_Provider.ToolTip = "No existe informacion asociada a este fichero";
    //            }
    //            //LBL_LastUpdate.Text = product.CreationDate.ToString();
    //            LBL_Tamanio.Text = product.Length.ToString();


    //            //CHK_Seleccion.Attributes.Add("ID", product.Sku);
    //        }
    //        catch (Exception ex)
    //        {
    //            Notificador.Mostrar(ex.ToString());
    //            return;
    //        }
    //    }
    //}
    //protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    //{
    //    int productLoadID = int.Parse(e.CommandArgument.ToString());

    //    if (e.CommandName == "ListDetalle")
    //    {
    //        try
    //        {

    //            ProductLoadBLL loadBll = new ProductLoadBLL();
    //            ProductLoad load = loadBll.Get(productLoadID);
    //            if (load != null)
    //            {
    //                //LNK_ViewInformation.NavigateUrl = "LoadInformation.aspx?id=" + productLoadID;
    //                Session["idLoad"] = productLoadID;
    //                this.Page.Response.Redirect(string.Format("LoadInformation.aspx?id={0}", productLoadID));
    //            }

    //        }
    //        catch (Exception ex)
    //        {
    //            Notificador.Mostrar(ex.Message);
    //        }
    //    }
    //}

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
            Notificador.Mostrar(ex.Message);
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
            Notificador.Mostrar(ex.Message);
        }
    }



    //protected void GRD_Libros_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{

    //    GRD_Libros.PageIndex = e.NewPageIndex;

    //    //int startRowIndex = 100;

    //    //if (e.NewPageIndex != 0)
    //    //{
    //    //    startRowIndex = e.NewPageIndex * 100;
    //    //}

    //    //CargarListado(startRowIndex);
    //    ////BindData();

    //    Buscar(ObtenerProveedorSeleccionado(), e.NewPageIndex);
    //}

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {
        //CargarFiltroEstado();
        CargarFiltroProveedor();
        cargarListadoSeries();
    }

    private void cargarListadoSeries()
    {
        ListItem itemProductos = new ListItem(" Procesados");
        chkListSeries.Items.Add(itemProductos);
        chkListSeries.Items.Add(new ListItem(" Actualizados"));
        chkListSeries.Items.Add(new ListItem(" En error"));
        chkListSeries.Items.Add(new ListItem(" En warning"));
        chkListSeries.Items.Add(new ListItem(" Duplicados"));
        chkListSeries.Items.Add(new ListItem(" En alerta de precio"));
        chkListSeries.Items.Add(new ListItem(" Con stock pendientes"));
        foreach (ListItem item in chkListSeries.Items)
        {
            item.Selected = true;
        }
    }

    protected void chkCheckedChanged(object sender, EventArgs e)
    {
        loadChart(_resultados);

        loadChart2(_resultados);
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

    private static List<serverFilesProvider> findProviderFiles(string providerName, DateTime dateFrom, DateTime dateTo)
    {
        //System.IO.DriveInfo di = new System.IO.DriveInfo(@"C:\inetpub\wwwroot\amz.paraninfo.es\Uploads\processed");
        string path = AmazonRepricingClasses.Utils.Configuration.GetValue("processedPath");// @"C:\temp\amz.paraninfo.es\procesed";

        System.IO.DirectoryInfo dirInfo = new System.IO.DirectoryInfo(path);
        System.IO.FileInfo[] fileNames = dirInfo.GetFiles("*.*").Where(o => o.CreationTime > dateFrom && o.CreationTime < dateTo).ToArray();

        List<serverFilesProvider> providers = new List<serverFilesProvider>();
        foreach (System.IO.FileInfo fi in fileNames)
        {

            serverFilesProvider provider = new serverFilesProvider();
            provider.idLoad = getLoadId(fi.Name);
            provider.Name = fi.Name;
            provider.CreationDate = fi.CreationTime;
            provider.Length = fi.Length;
            if ((fi.Name.ToUpper().Contains(providerName.ToUpper()))|| (fi.Name.ToUpper().Contains(providerName.ToUpper().Replace(' ','_'))) || (string.IsNullOrEmpty(providerName)))
                providers.Add(provider);
        }

        return providers;
    }

    private static int getLoadId(string name)
    {
        ProductLoadBLL loadBll = new ProductLoadBLL();
        ProductLoad load = loadBll.Get(name);
        if (load != null)
        {
            return load.ID;
        }
        return 0;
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

    private void Buscar(string proveedor, int pagina)
    {
        List<serverFilesProvider> list = new List<serverFilesProvider>();
        int numDias = int.Parse(AmazonRepricingClasses.Utils.Configuration.GetValue("processedPathDays"));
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
        list.AddRange(findProviderFiles(proveedor, DateFrom, DateTo));

        int resultCount =list.Count;

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado ficheros para los proveedores seleccionados.");
            ActualizarResumenTotales(0);
            loadChart(null);
            loadChart2(null);
        }
        else
        {


            try
            {
                Session["resultados"] = list.OrderByDescending(o => o.CreationDate).ToList(); 
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de alertas. Detalle: <" + ex.Message + ">");
            }

            loadChart(_resultados);
            loadChart2(_resultados);

            ActualizarResumenTotales(resultCount);
            mostrarDatosGrid(proveedor, DateFrom, DateTo);

        }

        //PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void mostrarDatosGrid(string proveedor, DateTime dateFrom, DateTime dateTo)
    {
        List<statusProviderLocal> listadoProveedores = new List<statusProviderLocal>();
        SellerBLL sellerBll = new SellerBLL();
        List<Seller> sellers = sellerBll.List(false);
        ProviderBLL providerBll = new ProviderBLL();
        List<Provider> listProvidersComplete = new List<Provider>();
        foreach (Seller seller in sellers)
        {
            List<Provider> listProviders = providerBll.List(seller.Id);
            foreach (Provider provider in listProviders)
            {
                if ((!provider.Blocked)&&(!listProvidersComplete.Select(o => o.Name).ToList().Contains(provider.Name)))
                    listProvidersComplete.Add(provider);
            }
        }
        if (!string.IsNullOrEmpty(proveedor))
        {
            listProvidersComplete=listProvidersComplete.Where(o => o.Name == proveedor).ToList();
        }
        foreach (Provider provider in listProvidersComplete)
        {
            statusProviderLocal local = new statusProviderLocal();
            local.Name = provider.Name;
            StatusProviderBLL bll = new StatusProviderBLL();
            StatusProvider status = bll.Get(provider.Name);
            if (status != null)
            {
                local.statusProvider = status;
            }
            else
                local.statusProvider = new StatusProvider();
            listadoProveedores.Add(local);
        }

        GRD_Proveedores.DataSource = listadoProveedores.OrderBy(o=>o.Name);
        GRD_Proveedores.DataBind();

    }

    private void loadChart2(List<serverFilesProvider> resultados)
    {
        if (resultados == null)
        {
            ChartFiles.Visible = false;
            return;
        }
        string titleChartArea = "ChartArea1";
        ChartLoads.ChartAreas.Add(titleChartArea);
        SeriesChartType enumTipoGraficoChart2 =  SeriesChartType.Column;
        ChartLoads.ChartAreas[titleChartArea].AxisX.Title = "Fecha";
        ChartLoads.ChartAreas[titleChartArea].AxisX.LabelStyle.Font= new System.Drawing.Font("Arial", 8);
        ChartLoads.ChartAreas[titleChartArea].AxisX.Enabled = AxisEnabled.False;
        ChartLoads.ChartAreas[titleChartArea].AxisY.Title = "Numero Productos";
        ChartLoads.ChartAreas[titleChartArea].AxisY.LabelStyle.Font = new System.Drawing.Font("Arial", 8,System.Drawing.FontStyle.Regular);
        //ChartLoads.ChartAreas[titleChartArea].AxisY.LabelStyle.ForeColor = System.Drawing.Color.Red;
        ChartLoads.Legends.Add(titleChartArea);
        ChartLoads.Legends[titleChartArea].Docking = Docking.Bottom;

        ChartLoads.Legends[titleChartArea].Title = "Series";
        ChartLoads.Legends[titleChartArea].Enabled = true;

        string numProductsSerie = "Productos procesados";
        ChartLoads.Series.Add(numProductsSerie.ToString());
        ChartLoads.Series[numProductsSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numProductsSerie].ToolTip = "(#VALX, #VALY productos)";
        string numUpdatesSerie = "Productos actualizados";
        ChartLoads.Series.Add(numUpdatesSerie.ToString());
        ChartLoads.Series[numUpdatesSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numUpdatesSerie].ToolTip = "(#VALX, #VALY actualizados)";
        string numErrorsSerie = "Productos erroneos";
        ChartLoads.Series.Add(numErrorsSerie.ToString());
        ChartLoads.Series[numErrorsSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numErrorsSerie].ToolTip = "(#VALX, #VALY errores)";
        string numDuplicatesSerie = "Productos duplicados";
        ChartLoads.Series.Add(numDuplicatesSerie.ToString());
        ChartLoads.Series[numDuplicatesSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numDuplicatesSerie].ToolTip = "(#VALX, #VALY duplicados)";
        string numPendingsSerie = "Productos pendientes";
        ChartLoads.Series.Add(numPendingsSerie.ToString());
        ChartLoads.Series[numPendingsSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numPendingsSerie].ToolTip = "(#VALX, #VALY no aparecen en la ultima carga)";
        string numPriceAlertsSerie = "Productos en alerta de precio";
        ChartLoads.Series.Add(numPriceAlertsSerie.ToString());
        ChartLoads.Series[numPriceAlertsSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numPriceAlertsSerie].ToolTip = "(#VALX, #VALY alertas)";
        string numWarningsSerie = "Productos con warning";
        ChartLoads.Series.Add(numWarningsSerie.ToString());
        ChartLoads.Series[numWarningsSerie].ChartType = enumTipoGraficoChart2;
        ChartLoads.Series[numWarningsSerie].ToolTip = "(#VALX, #VALY warnings)";

        DateTime from = DateTime.Parse(HDN_DateFrom.Value);// = DateFrom.ToString("dd/MM/yyyy");
        DateTime to = DateTime.Parse(HDN_DateTo.Value);// = DateTo.ToString("dd/MM/yyyy");
        var numberOfDays = (to - from).TotalDays;

        ProductLoadBLL loadBll = new ProductLoadBLL();
        for (int i = 0; i <= numberOfDays; i++)
        {
            int numProducts = 0;
            int numUpdates = 0;
            int numErrors = 0;
            int numDuplicates = 0;
            int numPendings = 0;
            int numPriceAlerts = 0;
            int numWarnings = 0;

            DateTime fecha = from.AddDays(i);
            List<serverFilesProvider> day= resultados.Where(o => o.CreationDate >= from.AddDays(i)&& o.CreationDate < from.AddDays(i+1)).ToList();
            foreach(serverFilesProvider file in day)
            {
                ProductLoad load = loadBll.Get(file.idLoad);
                if (load != null)
                {
                    numProducts += load.NumberOfProductsOnFile.HasValue?load.NumberOfProductsOnFile.Value:0;
                    numUpdates += load.NumberOfProductsOnFileToUpdate.HasValue ? load.NumberOfProductsOnFileToUpdate.Value : 0;
                    numErrors += load.numErrors.HasValue ? load.numErrors.Value : 0;
                    numDuplicates += load.numDuplicates.HasValue ? load.numDuplicates.Value : 0;
                    numPendings += load.numPendings.HasValue ? load.numPendings.Value : 0;
                    numPriceAlerts += load.numPriceAlerts.HasValue ? load.numPriceAlerts.Value : 0;
                    numWarnings += load.numWarnings.HasValue ? load.numWarnings.Value : 0;
                }

            }


            if (chkListSeries.Items[0].Selected)
                ChartLoads.Series[numProductsSerie].Points.AddXY(from.AddDays(i), numProducts);
            if (chkListSeries.Items[1].Selected)
                ChartLoads.Series[numUpdatesSerie].Points.AddXY(from.AddDays(i), numUpdates);
            if (chkListSeries.Items[2].Selected)
                ChartLoads.Series[numErrorsSerie].Points.AddXY(from.AddDays(i), numErrors);
            if (chkListSeries.Items[3].Selected)
                ChartLoads.Series[numWarningsSerie].Points.AddXY(from.AddDays(i), numWarnings);
            if (chkListSeries.Items[4].Selected)
                ChartLoads.Series[numDuplicatesSerie].Points.AddXY(from.AddDays(i), numDuplicates);
            if (chkListSeries.Items[5].Selected)
                ChartLoads.Series[numPriceAlertsSerie].Points.AddXY(from.AddDays(i), numPriceAlerts);
            if (chkListSeries.Items[6].Selected)
                ChartLoads.Series[numPendingsSerie].Points.AddXY(from.AddDays(i), numPendings);
        }
        //Title tt = new Title();
        //tt.Name = "ChartArea1";
        //Title l1 = new Title();
        //l1.Name = "Legend1";
        //ChartLoads.Titles.Add(tt);
        //ChartLoads.Titles[tt.Name].Text = "Productos de proveedor: " + DDL_FiltroProveedor.SelectedItem.Text;
        //ChartLoads.Titles[tt.Name].DockedToChartArea = tt.Name;
        //ChartLoads.Titles[tt.Name].IsDockedInsideChartArea = false;
        //ChartLoads.Titles[tt.Name].Font = new System.Drawing.Font("Arial", 10);
        //ChartLoads.Titles[tt.Name].ForeColor = System.Drawing.Color.Black;
        ChartLoads.Palette = ChartColorPalette.Excel;
        ChartLoads.BackColor = System.Drawing.Color.Transparent;

    }
    private void loadChart(List<serverFilesProvider> resultados)
    {
        if (resultados == null)
        {
            ChartFiles.Visible = false;
            return;
        }
        int t = 0;
        string titleLegend = "Legend1";
        string titleChartArea = "ChartArea1";
        ChartFiles.Series.Add(t.ToString());
        ChartFiles.ChartAreas.Add(titleChartArea);
        //ChartFiles.Series[t].ChartArea = titleChartArea;
        SeriesChartType enumTipoGrafico = SeriesChartType.Pie;
        ChartFiles.Series[t].ChartType = enumTipoGrafico;
        //ChartFiles.Series[t].BorderWidth = 2;
        ChartFiles.Series[t].ToolTip = "(#VALX, #VALY cargas)";
        ChartFiles.ChartAreas[titleChartArea].AxisX.Title = "Fecha";
        ChartFiles.ChartAreas[titleChartArea].AxisY.Title = "Ficheros cargados";
        ChartFiles.Legends.Add(titleChartArea);
        ChartFiles.Legends[titleChartArea].Docking = Docking.Bottom;
        //ChartFiles.Legends[titleChartArea].Alignment = System.Drawing.StringAlignment.Center;
        //ChartFiles.Legends[titleChartArea].DockedToChartArea = titleChartArea ;
        ChartFiles.Series[t].Label = "(#VALX, #VALY cargas)";
        ChartFiles.Legends[titleChartArea].Title = "Fecha cargas";
        ChartFiles.Legends[titleChartArea].Enabled = true;
        ChartFiles.ChartAreas[titleChartArea].Area3DStyle.Enable3D = true;

        DateTime from = DateTime.Parse(HDN_DateFrom.Value);// = DateFrom.ToString("dd/MM/yyyy");
        DateTime to = DateTime.Parse(HDN_DateTo.Value);// = DateTo.ToString("dd/MM/yyyy");
        var numberOfDays = (to - from).TotalDays;

        for (int i = 0; i <= numberOfDays; i++)
        {
            DateTime fecha = from.AddDays(i);
            List<serverFilesProvider> day = resultados.Where(o => o.CreationDate >= from.AddDays(i) && o.CreationDate < from.AddDays(i + 1)).ToList();
            ChartFiles.Series[t].Points.AddXY(from.AddDays(i), day.Count);
        }
        //Title tt = new Title();
        //tt.Name = "ChartArea1";
        //Title l1 = new Title();
        //l1.Name = "Legend1";
        //ChartFiles.Titles.Add(tt);
        //ChartFiles.Titles[tt.Name].Text = "Cargas de proveedor: " + DDL_FiltroProveedor.SelectedItem.Text;
        //ChartFiles.Titles[tt.Name].DockedToChartArea = tt.Name;
        //ChartFiles.Titles[tt.Name].IsDockedInsideChartArea = false;
        //ChartFiles.Titles[tt.Name].Font = new System.Drawing.Font("Arial", 13);
        //ChartFiles.Titles[tt.Name].ForeColor = System.Drawing.Color.Black;
        ChartFiles.Palette = ChartColorPalette.EarthTones;
        ChartFiles.BackColor = System.Drawing.Color.Transparent;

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

 
    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion

    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            statusProviderLocal status = (statusProviderLocal)e.Row.DataItem;

            try
            {
              //  HyperLink LNK_Provider = (HyperLink)e.Row.FindControl("LNK_Provider");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_FechaCarga = (Label)e.Row.FindControl("LBL_FechaCarga");
                Label LBL_SiguienteFechaCarga = (Label)e.Row.FindControl("LBL_SiguienteFechaCarga");
                LinkButton LNK_blockProvider = (LinkButton)e.Row.FindControl("LNK_blockProvider");

                //LNK_Provider.Text = status.Name;
                LBL_Provider.Text = status.Name;
                LNK_blockProvider.Visible = false;
                if (status.statusProvider != null)
                {
                    if (status.statusProvider.RequestDate.HasValue)
                    {
                        LBL_FechaCarga.Text = status.statusProvider.RequestDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        if (status.statusProvider.RequestDate.Value < DateTime.Now.AddDays(-1))
                        {
                            LNK_blockProvider.Visible = true;
                            LBL_FechaCarga.Attributes.Add("class", "label label-danger");
                            LBL_FechaCarga.ToolTip = "Mas de 1 dia sin recibir fichero";
                        }
                    }
                    else
                    {
                        LBL_FechaCarga.Text = "sin informacion";
                        LBL_FechaCarga.Attributes.Add("class", "label label-info");
                        LBL_FechaCarga.ToolTip = "No existe una ultima carga registrada desde la activacion de la herramienta (26/02/2021)";

                    }
                    if (status.statusProvider.NextRequestDate.HasValue)
                    {
                        LBL_SiguienteFechaCarga.Text = status.statusProvider.NextRequestDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        if (status.statusProvider.NextRequestDate.Value < DateTime.Now)
                        {
                            LBL_SiguienteFechaCarga.Attributes.Add("class", "label label-warning");
                            LBL_SiguienteFechaCarga.ToolTip = "Se deberia haber recibido ya un nuevo fichero";
                        }
                    }
                    else
                    {
                        LBL_SiguienteFechaCarga.Text = "sin información";
                        LBL_SiguienteFechaCarga.Attributes.Add("class", "label label-info");
                        LBL_SiguienteFechaCarga.ToolTip = "No existe una estimacion de siguiente carga";

                    }
                }
                else {
                    LBL_FechaCarga.Text = "No existen datos de cargas registrados";
                    LBL_FechaCarga.Attributes.Add("class", "label label-warning");
                    LBL_FechaCarga.ToolTip = "Mas de 1 dia sin recibir fichero";
                    LBL_SiguienteFechaCarga.Text = "No existen datos de cargas registrados";
                    LBL_SiguienteFechaCarga.Attributes.Add("class", "label label-warning");
                    LBL_SiguienteFechaCarga.ToolTip = "No existe una estimacion de siguiente carga";

                }


                //CHK_Seleccion.Attributes.Add("ID", product.Sku);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }
    protected void GRD_Proveedores_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string providerName = e.CommandArgument.ToString();

        if (e.CommandName == "procesarFichero")
        {
            try
            {
                this.Page.Response.Redirect(string.Format("ImportProductsForAllDestinations.aspx?Provider={0}", providerName));
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
        if (e.CommandName == "bloquearProveedor")
        {
            try
            {
                this.Page.Response.Redirect(string.Format("ListProvidersGlobal.aspx?Provider={0}", providerName));
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }





}