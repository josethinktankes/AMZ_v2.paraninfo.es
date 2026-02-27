using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class categoria : System.Web.UI.Page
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



            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los paises de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            if (Session["categorias"] == null)
            {
                ProductDetailBLL bll = new ProductDetailBLL();
                List<string> l = bll.ObtenerListaDistinctCategoria();
                Session["categorias"] = l;
            }
            Buscar(string.Empty, this.pagina);

        }

    }
 
    private void CargarModalNombre(string selectedValue=null)
    {
        try
        {
            List<string> resultados = (List<string>)Session["categorias"];

            DDL_Nombre.Items.Clear();

            if (resultados != null && resultados.Count > 0)
            {
                //DDL_Nombre.DataTextField = "pais";
                //DDL_Nombre.DataValueField = "impuestopaisId";

                DDL_Nombre.DataSource = resultados;
                DDL_Nombre.DataBind();
            }
            SeleccionarOpcionEnDesplegable(ref DDL_Nombre, selectedValue);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los datos de paises. " + ex.Message);
        }

    }
    private void CargarModalNombreIngles(string selectedValue = null)
    {
        try
        {
            List<string> resultados = (List<string>)Session["categorias"];
            DDL_NombreIngles.Items.Clear();

            if (resultados != null && resultados.Count > 0)
            {
                //DDL_NombreIngles.DataTextField = "Value";
                //DDL_NombreIngles.DataValueField = "Key";

                DDL_NombreIngles.DataSource = resultados;
                DDL_NombreIngles.DataBind();
            }

            SeleccionarOpcionEnDesplegable(ref DDL_NombreIngles, selectedValue);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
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
    protected void GRD_pendientes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string product = (string)e.Row.DataItem;

            try
            {
                Label LBL_Pendiente = (Label)e.Row.FindControl("LBL_Pendiente");
                LBL_Pendiente.Text = product;

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    protected void GRD_Categoria_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Categoria product = (Categoria)e.Row.DataItem;

            try
            {
                Label LNK_Nombre = (Label)e.Row.FindControl("LNK_Nombre");
                Label LBL_NombreIngles = (Label)e.Row.FindControl("LBL_NombreIngles");

                Label LBL_Codigo = (Label)e.Row.FindControl("LBL_Codigo");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("ID", product.categoriaId.ToString());

                LNK_Nombre.Text = product.Nombre;
                LBL_NombreIngles.Text = product.NombreIngles;
                LBL_Codigo.Text = product.Codigo;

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

            Buscar(TXT_BuscadorCriterios.Text, 0);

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
            if (TXT_BuscadorCriterios.Text.Trim().Length < 3)
            {
                Notificador.Mostrar("Introduce algún criterio de búsqueda para acotar los resultados. ");
                return;
            }

            Buscar(TXT_BuscadorCriterios.Text, 0);


        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_Acept_Click(object sender, EventArgs e)
    {
        CategoriaBLL bll = new CategoriaBLL();
        int idCategoria = (Int32)Session["categoriaId"];
        if (idCategoria == 0)
        {
            if ((!string.IsNullOrEmpty(DDL_Nombre.SelectedValue)))
            {

                    Categoria categoria = new Categoria();
                categoria.Nombre = DDL_Nombre.SelectedValue;
                categoria.NombreIngles = DDL_NombreIngles.SelectedValue;
                categoria.Codigo = DDL_Codigo.Text;
                    int idpais = bll.New(categoria);
            }
            else
            {
                Notificador.Mostrar("El nombre es obligatorio");
            }
        }
        else
        {
            Categoria categoria =bll.Get(idCategoria);
            categoria.Nombre = DDL_Nombre.SelectedValue;
            categoria.NombreIngles = DDL_NombreIngles.SelectedValue;
            categoria.Codigo = DDL_Codigo.Text;
            bll.Update(categoria);

        }
        // Se inicializa el formulario con la informacion de todos los productos Publicados
        Buscar(TXT_BuscadorCriterios.Text, this.pagina);

    }
    protected void BTN_addCategoria_Click(object sender, EventArgs e)
    {
        try
        {
            Session["categoriaId"] = 0;
            LBL_TituloModal.Text = "Añadir datos de nueva categoria";
            CargarModalNombre();
            CargarModalNombreIngles();
            // Se muestra la ventana modal con el listado de cuentas de vendedor
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            //mostrar modal de creacion de registro
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected Categoria getSeleccionado(GridView grid)
    {
        try
        {
            Categoria result = null;
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;

            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    CategoriaBLL alertBll = new CategoriaBLL();
                    Categoria alert = alertBll.Get(int.Parse(id));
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
    protected void BTN_ModificarCategoria_Click(object sender, EventArgs e)
    {
        try
        {
            Categoria pais = getSeleccionado(GRD_Categoria);

            if (pais != null)
            {
                Session["categoriaId"] = pais.categoriaId;
                LBL_TituloModal.Text = "Modificar datos de categoria";
                CargarModalNombre(pais.Nombre.ToString());
                CargarModalNombreIngles(pais.NombreIngles.ToString());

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
    protected void BTN_EliminarCategoria_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = BorrarFilasSeleccionadas(GRD_Categoria);
            Buscar(TXT_BuscadorCriterios.Text, 0);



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
 
    private static void deleteCategoria(CategoriaBLL alertBll, Categoria alert)
    {
        // se borra la alerta 
        alertBll.Delete(alert.categoriaId);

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

                    CategoriaBLL alertBll = new CategoriaBLL();
                    Categoria alert = alertBll.Get(int.Parse(id));
                    deleteCategoria(alertBll, alert);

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
 
    protected void GRD_Categoria_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {

        }
    }

    protected void GRD_Categoria_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_Categoria.PageIndex = e.NewPageIndex;


        Buscar(TXT_BuscadorCriterios.Text, e.NewPageIndex);
    }

    #endregion

    #region METODOS

 
     private void Buscar(string criterios, int pagina)
    {
        ActualizaPendientes();
        CategoriaBLL  bll = new CategoriaBLL();
        List<Categoria> list= new List<Categoria>();
        if (string.IsNullOrEmpty(criterios))
        {
            list.AddRange(bll.List(pagina));
        }
        else
        {
            list.AddRange(bll.List(criterios, pagina));
        }

        int resultCount = list.Count;
        if (string.IsNullOrEmpty(criterios))
        {
            resultCount = bll.List().Count();
        }
        if (!string.IsNullOrEmpty(criterios))
        {
            resultCount = bll.List(criterios).Count();
        }

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado categorias para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Categoria.DataSource = null;
            GRD_Categoria.DataBind();
        }
        else
        {

            List<Categoria> resultados = new List<Categoria>();

            try
            {
                resultados = list.OrderBy(o => o.categoriaId).ToList(); ;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de datos. Detalle: <" + ex.Message + ">");
            }

            GRD_Categoria.DataSource = resultados;
            GRD_Categoria.DataBind();

            MakeAccessible(GRD_Categoria);
            ActivarCheckBoxSeleccionarFilas(GRD_Categoria);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    private void ActualizaPendientes()
    {

        try
        {
            CategoriaBLL bll = new CategoriaBLL();
            List<Categoria> listado = bll.List();
            List<string> resultados = (List<string>)Session["categorias"];
            List<string> pendientes = new List<string>();
            foreach (string categoria in resultados)
            {
                if (!string.IsNullOrEmpty(categoria))
                {
                    bool enNombre = Regex.IsMatch(String.Join(", ", listado.Select(o => o.Nombre).ToArray()), Regex.Escape(categoria), RegexOptions.IgnoreCase);
                    bool enNombreIngles = Regex.IsMatch(String.Join(", ", listado.Select(o => o.NombreIngles).ToArray()), Regex.Escape(categoria), RegexOptions.IgnoreCase);
                    if (!enNombre && !enNombreIngles)
                        pendientes.Add(categoria);
                }
            }
            if (pendientes.Count > 0)
            {
                LBL_Pendientes.Text="Existen categorias de productos sin configurar";
                LBL_Pendientes.ToolTip = string.Join(", ", pendientes.ToArray());
                LBL_Pendientes.CssClass = "label label-important";

            }

            //GRD_pendientes.DataSource = pendientes;
            //GRD_pendientes.DataBind();
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(string.Format("Error pendientes: {0}",ex.Message));
        }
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

            Buscar(TXT_BuscadorCriterios.Text, pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion
}