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

public partial class impuestoPaisCategoria : System.Web.UI.Page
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

            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }


            ConfigurarFormulario();

            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los paises de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            Buscar(string.Empty, string.Empty, this.pagina);
        }

    }
    private void ConfigurarFormulario()
    {
        CargarFiltroCategoria();
        CargarFiltroPais();
    }
    private string ObtenerPaisSeleccionado()
    {
        if (DDL_FiltroPais.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroPais.SelectedValue;
    }
    private string ObtenerCategoriaSeleccionado()
    {
        if (DDL_FiltroCategoria.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroCategoria.SelectedValue;
    }

    private void CargarFiltroPais()
    {
        try
        {
            List<ImpuestoPais> providers = new ImpuestoPaisBLL().List();
            DDL_FiltroPais.Items.Clear();

            if (providers != null && providers.Count > 0)
            {
                DDL_FiltroPais.DataTextField = "pais";
                DDL_FiltroPais.DataValueField = "impuestopaisId";

                DDL_FiltroPais.DataSource = providers.OrderBy(o => o.pais);
                DDL_FiltroPais.DataBind();
            }

            DDL_FiltroPais.Items.Insert(0, new ListItem("Todos los Paises", string.Empty));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }
    private void CargarFiltroCategoria()
    {
        try
        {
           List<Categoria> providers = new CategoriaBLL().List();

            SortedList<int, string> listaValores = new SortedList<int, string>();
            foreach (Categoria categoria in providers)
            {
                listaValores.Add(categoria.categoriaId, string.Format("{0}-({1})",categoria.Nombre,categoria.NombreIngles));
            }

            DDL_FiltroCategoria.Items.Clear();

            if (listaValores != null && listaValores.Count > 0)
            {
                DDL_FiltroCategoria.DataTextField = "Value";
                DDL_FiltroCategoria.DataValueField = "Key";

                DDL_FiltroCategoria.DataSource = listaValores;
                DDL_FiltroCategoria.DataBind();
            }

            DDL_FiltroCategoria.Items.Insert(0, new ListItem("Todos las categorias", string.Empty));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }
    private void CargarModalPais(string selectedValue=null)
    {
        try
        {
            List<ImpuestoPais> providers = new ImpuestoPaisBLL().List();
            DDL_Pais.Items.Clear();

            if (providers != null && providers.Count > 0)
            {
                DDL_Pais.DataTextField = "pais";
                DDL_Pais.DataValueField = "impuestopaisId";

                DDL_Pais.DataSource = providers.OrderBy(o => o.pais);
                DDL_Pais.DataBind();
            }
            SeleccionarOpcionEnDesplegable(ref DDL_Pais, selectedValue);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los datos de paises. " + ex.Message);
        }

    }
    private void CargarModalCategoria(string selectedValue = null)
    {
        try
        {
            List<Categoria> providers = new CategoriaBLL().List();
            SortedList<int, string> listaValores = new SortedList<int, string>();
            foreach (Categoria categoria in providers)
            {
                listaValores.Add(categoria.categoriaId, string.Format("{0}-({1})", categoria.Nombre, categoria.NombreIngles));
            }
            DDL_Categoria.Items.Clear();

            if (listaValores != null && listaValores.Count > 0)
            {
                DDL_Categoria.DataTextField = "Value";
                DDL_Categoria.DataValueField = "Key";

                DDL_Categoria.DataSource = listaValores;
                DDL_Categoria.DataBind();
            }

            SeleccionarOpcionEnDesplegable(ref DDL_Categoria, selectedValue);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }
    private void CargarModalTipoImpuesto(string selectedValue = null)
    {
        try
        {
            SortedList<string, string> listaValores = new SortedList<string, string>();
            listaValores.Add(Constants.CountryTaxType.standar, "Estandart");
            listaValores.Add(Constants.CountryTaxType.reducido1, "Reducido1");
            listaValores.Add(Constants.CountryTaxType.reducido2, "Reducido2");
            listaValores.Add(Constants.CountryTaxType.superReducido, "Super reducido");
            listaValores.Add(Constants.CountryTaxType.cero, "Cero");

            DDL_TipoImpuesto.Items.Clear();

                DDL_TipoImpuesto.DataTextField = "Value";
                DDL_TipoImpuesto.DataValueField = "Key";
            DDL_TipoImpuesto.DataSource = listaValores;
            DDL_TipoImpuesto.DataBind();

            SeleccionarOpcionEnDesplegable(ref DDL_TipoImpuesto, selectedValue);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los tipos de impuesto. " + ex.Message);
        }

    }
    protected static void SeleccionarOpcionEnDesplegable(ref DropDownList ddList, string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            ListItem item;
            item = ddList.Items.FindByValue(id.ToString());
            if (item != null)
            {
                item.Selected = true;
            }
        }
    }
    #region EVENTOS

    protected void GRD_ImpuestoPaisCategoria_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ImpuestoPaisCategoria product = (ImpuestoPaisCategoria)e.Row.DataItem;

            try
            {
                Label LNK_Pais = (Label)e.Row.FindControl("LNK_Pais");
                Label LBL_CodigoPais = (Label)e.Row.FindControl("LBL_CodigoPais");

                Label LBL_Categoria = (Label)e.Row.FindControl("LBL_Categoria");
                Label LBL_TipoImpuesto = (Label)e.Row.FindControl("LBL_TipoImpuesto");
                Label LBL_ImporteImpuesto = (Label)e.Row.FindControl("LBL_ImporteImpuesto");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("ID", product.impuestoPaisCategoriaId.ToString());

                ImpuestoPaisBLL paisBll = new ImpuestoPaisBLL();
                ImpuestoPais pais = paisBll.Get(product.impuestoPaisId);
                if (pais!=null)
                {
                    LNK_Pais.Text = pais.pais;
                    LBL_CodigoPais.Text = pais.codigoPais;
                    try
                    {
                        object value = pais.GetType().GetProperty(product.TipoImpuesto).GetValue(pais, null);
                        if (value != null)
                        {
                            LBL_ImporteImpuesto.Text = value.ToString();
                            LBL_ImporteImpuesto.CssClass = "label label-important";
                            LBL_ImporteImpuesto.ToolTip = "Valor configurado para el tipo de impuesto utilizado por esta categoria en el pais";
                        }
                    }
                    catch (Exception ex) { }
                }
                LBL_TipoImpuesto.Text = product.TipoImpuesto;
                CategoriaBLL categoriaBll = new CategoriaBLL();
                Categoria categoria = categoriaBll.Get(product.categoriaId);
                if (categoria != null)
                {
                    LBL_Categoria.Text = string.Format("{0}-({1})",categoria.Nombre, categoria.NombreIngles);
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
            string pais = ObtenerPaisSeleccionado();
            string categoria = ObtenerCategoriaSeleccionado();

            Buscar(pais,categoria, 0);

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
            string pais = ObtenerPaisSeleccionado();
            string categoria = ObtenerCategoriaSeleccionado();

            Buscar(pais, categoria, 0);


        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_Acept_Click(object sender, EventArgs e)
    {
        ImpuestoPaisCategoriaBLL bll = new ImpuestoPaisCategoriaBLL();
        int idPaisCategoria = (Int32)Session["paisCategoriaId"];
        if (idPaisCategoria == 0)
        {
            if ((!string.IsNullOrEmpty(DDL_Categoria.SelectedValue))
                && (!string.IsNullOrEmpty(DDL_Pais.SelectedValue))
                && (!string.IsNullOrEmpty(DDL_TipoImpuesto.SelectedValue)))
            {

                List<ImpuestoPaisCategoria>yaexiste= bll.List(DDL_Pais.SelectedValue, DDL_Categoria.SelectedValue);
                if ((yaexiste != null) && (yaexiste.Count > 0))
                {
                    Notificador.Mostrar("Ya existe configuración de impuesto para el pais y la categoria selecionados");
                }
                else
                {
                    ImpuestoPaisCategoria paisCategoria = new ImpuestoPaisCategoria();
                    paisCategoria.categoriaId = Convert.ToInt32(DDL_Categoria.SelectedValue);
                    paisCategoria.impuestoPaisId = Convert.ToInt32(DDL_Pais.SelectedValue);
                    paisCategoria.TipoImpuesto = DDL_TipoImpuesto.SelectedValue;
                    int idpais = bll.New(paisCategoria);
                }
            }
            else
            {
                Notificador.Mostrar("El pais, la categoria y el tipo de impuesto son obligatorios");
            }
        }
        else
        {
            ImpuestoPaisCategoria paisCategoria = bll.Get(idPaisCategoria);
            paisCategoria.categoriaId = Convert.ToInt32(DDL_Categoria.SelectedValue);
            paisCategoria.impuestoPaisId = Convert.ToInt32(DDL_Pais.SelectedValue);
            paisCategoria.TipoImpuesto = DDL_TipoImpuesto.SelectedValue;
            bll.Update(paisCategoria);

        }
        // Se inicializa el formulario con la informacion de todos los productos Publicados
        Buscar(string.Empty,string.Empty, this.pagina);

    }
    protected void BTN_addRelacion_Click(object sender, EventArgs e)
    {
        try
        {
            Session["paisCategoriaId"] = 0;
            LBL_TituloModal.Text = "Añadir datos de nuevo tipo de impuesto";
            CargarModalPais();
            CargarModalCategoria();
            CargarModalTipoImpuesto();
            // Se muestra la ventana modal con el listado de cuentas de vendedor
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            //mostrar modal de creacion de registro
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected ImpuestoPaisCategoria getSeleccionado(GridView grid)
    {
        try
        {
            ImpuestoPaisCategoria result = null;
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;

            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    ImpuestoPaisCategoriaBLL alertBll = new ImpuestoPaisCategoriaBLL();
                    ImpuestoPaisCategoria alert = alertBll.Get(int.Parse(id));
                    result = alert;

                    filasModificadas++;
                }
                i++;
            }
            if (filasModificadas == 1)
                return result;
            else
                return null;
        }
        catch (Exception ex)
        {
            return null;
        }

    }
    protected void BTN_ModificarRelacion_Click(object sender, EventArgs e)
    {
        try
        {
            ImpuestoPaisCategoria pais = getSeleccionado(GRD_ImpuestoPaisCategoria);

            if (pais != null)
            {
                Session["paisCategoriaId"] = pais.impuestoPaisCategoriaId;
                LBL_TituloModal.Text = "Modificar datos de relación";
                CargarModalPais(pais.impuestoPaisId.ToString());
                CargarModalCategoria(pais.categoriaId.ToString());
                CargarModalTipoImpuesto(pais.TipoImpuesto);

                // Se muestra la ventana modal con el listado de cuentas de vendedor
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            }
            else
            {
                Notificador.Mostrar("No es posible modificar mas de un registro cada vez");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_EliminarRelacion_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = BorrarFilasSeleccionadas(GRD_ImpuestoPaisCategoria);
            Buscar(string.Empty, string.Empty, 0);



            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se han eliminado " + filasModificadas + " correctamente.");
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
 
    private static void deleteRelacion(ImpuestoPaisCategoriaBLL alertBll, ImpuestoPaisCategoria alert)
    {
        // se borra la alerta 
        alertBll.Delete(alert.impuestoPaisCategoriaId);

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

                    ImpuestoPaisCategoriaBLL alertBll = new ImpuestoPaisCategoriaBLL();
                    ImpuestoPaisCategoria alert = alertBll.Get(int.Parse(id));
                    deleteRelacion(alertBll, alert);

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
 
    protected void GRD_ImpuestoPaisCategoria_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {

        }
    }

    protected void GRD_ImpuestoPaisCategoria_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_ImpuestoPaisCategoria.PageIndex = e.NewPageIndex;


        Buscar(string.Empty,string.Empty, e.NewPageIndex);
    }

    #endregion

    #region METODOS

 
     private void Buscar(string idPais,string idCategoria, int pagina)
    {

        ImpuestoPaisCategoriaBLL  bll = new ImpuestoPaisCategoriaBLL();
        List<ImpuestoPaisCategoria> list= new List<ImpuestoPaisCategoria>();
        list.AddRange(bll.List(idPais,idCategoria,pagina));

        int resultCount=list.Count;
        if (string.IsNullOrEmpty(idPais) && string.IsNullOrEmpty(idCategoria))
        {
            resultCount = bll.List().Count();
        }
        if (!string.IsNullOrEmpty(idPais)&& !string.IsNullOrEmpty(idCategoria))
        {
            resultCount = bll.List(idPais,idCategoria).Count();
        }
        if (!string.IsNullOrEmpty(idPais) && string.IsNullOrEmpty(idCategoria))
        {
            resultCount = bll.List(idPais, null).Count();
        }
        if (string.IsNullOrEmpty(idPais) && !string.IsNullOrEmpty(idCategoria))
        {
            resultCount = bll.List(null, idCategoria).Count();
        }

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado relaciones para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_ImpuestoPaisCategoria.DataSource = null;
            GRD_ImpuestoPaisCategoria.DataBind();
        }
        else
        {

            List<ImpuestoPaisCategoria> resultados = new List<ImpuestoPaisCategoria>();

            try
            {
                resultados = list.OrderBy(o => o.impuestoPaisId).ToList(); ;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de datos. Detalle: <" + ex.Message + ">");
            }

            GRD_ImpuestoPaisCategoria.DataSource = resultados;
            GRD_ImpuestoPaisCategoria.DataBind();

            MakeAccessible(GRD_ImpuestoPaisCategoria);
            ActivarCheckBoxSeleccionarFilas(GRD_ImpuestoPaisCategoria);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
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

            Buscar(string.Empty, string.Empty, pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion
}