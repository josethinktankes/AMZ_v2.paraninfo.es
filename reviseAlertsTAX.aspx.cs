using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class reviseAlertsTAX : System.Web.UI.Page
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
        PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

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

            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los producto de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            Buscar(string.Empty, string.Empty, this.pagina);
        }

    }

    #region EVENTOS

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductTaxAlert product = (ProductTaxAlert)e.Row.DataItem;

            try
            {
                HyperLink LNK_Sku = (HyperLink)e.Row.FindControl("LNK_Sku");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");

                Label LBL_Iva = (Label)e.Row.FindControl("LBL_Iva");
                Label LBL_Nombre = (Label)e.Row.FindControl("LBL_Nombre");
                Label LBL_NuevoIva = (Label)e.Row.FindControl("LBL_NuevoIva");
                Label LBL_LastUpdate = (Label)e.Row.FindControl("LBL_LastUpdate");
                Label LBL_Fichero = (Label)e.Row.FindControl("LBL_Fichero");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("ID", product.ID.ToString());

                    LBL_Provider.Text = product.Provider;
                    LBL_Fichero.Text = product.File;
                    LBL_NuevoIva.Text =  product.Tax.ToString();

                ProductTaxBLL productBll = new ProductTaxBLL();
                ProductTax p = productBll.Get(product.Seller_destination_tax_ID);

                if (p != null)
                {
                    LBL_Iva.Text = p.TaxOK.ToString();
                    LBL_LastUpdate.Text = p.UpdateDate.ToString();
                    LNK_Sku.Text = p.SKU;

                    if (!string.IsNullOrEmpty(p.Name))
                    {
                        LBL_Nombre.Text = Functions.CutString(p.Name, 50, true);
                        LNK_Sku.NavigateUrl = "ProductCost.aspx?sku=" + p.SKU;
                        LNK_Sku.ToolTip = "Pulse para acceder al conjunto de proveedores de este libro";
                    }
                    else
                    {
                        ProductBLL productNamebll = new ProductBLL(new SellerBLL().GetSeller(p.SellerID), new DestinationBLL().Get(p.DestinationID));
                        Product pName = productNamebll.Get(p.SKU);
                        if (pName != null)
                        {
                            LBL_Nombre.Text = Functions.CutString(pName.Detail.Name, 50, true);
                            LNK_Sku.NavigateUrl = "ProductCost.aspx?sku=" + p.SKU;
                            LNK_Sku.ToolTip = "Pulse para acceder al conjunto de proveedores de este libro";
                        }
                        else
                        {
                            if (esIncompleto(p, e))
                            {
                                LNK_Sku.NavigateUrl = "ListIncompleteProducts.aspx";
                                LNK_Sku.ToolTip = "Pulse para buscar el producto entre los incompletos";
                            }
                        }
                    }
                }//CHK_Seleccion.Attributes.Add("ID", product.Sku);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    private bool esIncompleto(ProductTax product, GridViewRowEventArgs e)
    {
        #region Incompleto
        Label LBL_Incompleto = (Label)e.Row.FindControl("LBL_Incompleto");
        ProductIncompleteDetailBLL bll = new ProductIncompleteDetailBLL();
        List<ProductIncompleteDetail> resultados = bll.Search(product.SKU, "", product.SellerID);
        if ((resultados != null) && (resultados.Count > 0))
        {
            LBL_Incompleto.Visible = true;
            string strProviders = String.Join(", ", resultados.Select(o => o.Provider).Distinct().ToArray());
            LBL_Incompleto.Text = "Incompleto en " + strProviders;
            LBL_Incompleto.CssClass = "label label-important";
            LBL_Incompleto.ToolTip = "El producto se encuentra Incompleto para los siguientes proveedores: " + strProviders;
            return true;
        }
        else
        {
            LBL_Incompleto.Visible = false;
            return false;
        }
        #endregion Incompleto
    }

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            string proveedor = ObtenerProveedorSeleccionado();
            if ((TXT_BuscadorCriterios.Text.Trim().Length < 3)&&(!string.IsNullOrEmpty(proveedor)))
            {
                Notificador.Mostrar("Introduce algún criterio de búsqueda para acotar los resultados. ");
                return;
            }

            Buscar(TXT_BuscadorCriterios.Text, proveedor, 0);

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
            if ((!string.IsNullOrEmpty(TXT_BuscadorCriterios.Text)) && (string.IsNullOrEmpty(proveedor)))
            {
                Notificador.Mostrar("Es necesario seleccionar un proveedor");
                return;
            }
            Buscar(TXT_BuscadorCriterios.Text, proveedor, 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_Limpiar_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = LimpiarAlertas(null);
            Buscar(string.Empty, string.Empty, this.pagina);



            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se han eliminado " + filasModificadas + " Alerta/s correctamente.");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_aceptarIvaNuevo_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = AceptarIvaNuevo(GRD_Libros);

            Buscar(string.Empty, string.Empty, this.pagina);
            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar(string.Format("Se han aceptado {0} Iva/s correctamente ", filasModificadas));
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    private int AceptarIvaNuevo(GridView grid)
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
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    ProductTaxAlertBLL alertBll = new ProductTaxAlertBLL();
                    ProductTaxAlert alert = alertBll.Get(int.Parse(id));
                    AceptIva(alertBll, alert);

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


    protected void BTN_LimpiarProveedor_Click(object sender, EventArgs e)
    {
        try
        {

            string proveedor = ObtenerProveedorSeleccionado();
            if (string.IsNullOrEmpty(proveedor))
            {
                Notificador.Mostrar("Es necesario seleccionar un proveedor");
                return;
            }
            int filasModificadas = AceptarIvaNuevo(GRD_Libros);

            Buscar(string.Empty, string.Empty, this.pagina);
            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar(string.Format("Se han eliminado {0} Alerta/s correctamente para el proveedor {1}", filasModificadas, proveedor));
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void BTN_Eliminar_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = BorrarFilasSeleccionadas(GRD_Libros);
            Buscar(TXT_BuscadorCriterios.Text, ObtenerProveedorSeleccionado(), 0);



            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se han eliminado " + filasModificadas + " Alerta/s correctamente.");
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
    private int LimpiarAlertas(string proveedor)
    {
        try
        {
            int i = 0;
            int filasModificadas = 0;
            ProductTaxAlertBLL alertBll = new ProductTaxAlertBLL();
            List<ProductTaxAlert> listalerts = null;
            if (string.IsNullOrEmpty(proveedor))
                listalerts = alertBll.List();
            else
                listalerts = alertBll.List(proveedor);

            foreach (ProductTaxAlert alert in listalerts)
            {
                deleteAlert(alertBll, alert);
                //bll.EliminarPorEan13(ean13);

                filasModificadas++;
            }

            return filasModificadas;
        }
        catch (Exception ex)
        {
            return 0;
        }

    }

    private static void deleteAlert(ProductTaxAlertBLL alertBll, ProductTaxAlert alert)
    {
        // se borra la alerta 
        alertBll.Delete(alert.ID);

    }

    private static void AceptIva(ProductTaxAlertBLL alertBll, ProductTaxAlert alert)
    {
        // se borra la alerta 
         alertBll.AceptIva(alert);
        //string  a=string.Format("Pendiente aceptacion IVA: {0}",alert.ID);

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
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    ProductTaxAlertBLL alertBll = new ProductTaxAlertBLL();
                    ProductTaxAlert alert = alertBll.Get(int.Parse(id));
                    deleteAlert(alertBll, alert);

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
 
    protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {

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

        Buscar(TXT_BuscadorCriterios.Text, ObtenerProveedorSeleccionado(), e.NewPageIndex);
    }

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {
        //CargarFiltroEstado();
        CargarFiltroProveedor();

        // Se anula la seccion de resumenes hasta que se analice la manera de evitar Timeout de base de datos
        // debido al creciente volumen de información.
        //CargarResumenTotales();

        TXT_BuscadorCriterios.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + BTN_Filtrar.UniqueID + "','')");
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
        //ListItem estadoItem;
        //DDL_FiltroEstado.Items.Clear();

        //estadoItem = new ListItem("Todos los estados", "-1");
        //DDL_FiltroEstado.Items.Add(estadoItem);

        //estadoItem = new ListItem("Publicado", Constants.ProductStates.ACTIVE.ToString());
        //DDL_FiltroEstado.Items.Add(estadoItem);

        //estadoItem = new ListItem("No publicado", Constants.ProductStates.INACTIVE.ToString());
        //DDL_FiltroEstado.Items.Add(estadoItem);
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

    private void Buscar(string criterios, string proveedor, int pagina)
    {

        ProductTaxAlertBLL  bll = new ProductTaxAlertBLL();
        List<ProductTaxAlert> list= new List<ProductTaxAlert>();
        if (string.IsNullOrEmpty(criterios))
        {
            if (!string.IsNullOrEmpty(proveedor))
                list.AddRange(bll.List(proveedor, pagina));
            else
                list.AddRange(bll.List(pagina));
        }
        else
        {
            if (!string.IsNullOrEmpty(proveedor))
                list.AddRange(bll.List(proveedor, criterios, pagina));
            else
                list.AddRange(bll.List(pagina));
        }

        int resultCount=list.Count;
        if (string.IsNullOrEmpty(criterios) && string.IsNullOrEmpty(proveedor))
        {
            resultCount = bll.List().Count();
        }
        if (string.IsNullOrEmpty(criterios) && !string.IsNullOrEmpty(proveedor))
        {
            resultCount = bll.List(proveedor).Count();
        }
        if (!string.IsNullOrEmpty(criterios) && !string.IsNullOrEmpty(proveedor))
        {
            resultCount = bll.List(proveedor, criterios).Count();
        }


        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado alertas para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {

            List<ProductTaxAlert> resultados = new List<ProductTaxAlert>();

            try
            {
                resultados = list; //.OrderBy(o => o.Provider).ToList(); ;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de alertas. Detalle: <" + ex.Message + ">");
            }

            GRD_Libros.DataSource = resultados;
            GRD_Libros.DataBind();

            MakeAccessible(GRD_Libros);
            ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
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

            Buscar(TXT_BuscadorCriterios.Text, ObtenerProveedorSeleccionado(), pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion
}