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

public partial class impuestoPais : System.Web.UI.Page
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
            Buscar(string.Empty, this.pagina);
        }

    }

    #region EVENTOS

    protected void GRD_ImpuestoPais_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ImpuestoPais product = (ImpuestoPais)e.Row.DataItem;

            try
            {
                Label LNK_Pais = (Label)e.Row.FindControl("LNK_Pais");
                Label LBL_CodigoPais = (Label)e.Row.FindControl("LBL_CodigoPais");

                Label LBL_Estandar = (Label)e.Row.FindControl("LBL_Estandar");
                Label LBL_Reducido1 = (Label)e.Row.FindControl("LBL_Reducido1");
                Label LBL_Reducido2 = (Label)e.Row.FindControl("LBL_Reducido2");
                Label LBL_SuperReducido = (Label)e.Row.FindControl("LBL_SuperReducido");
                Label LBL_Cero = (Label)e.Row.FindControl("LBL_Cero");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("ID", product.impuestoPaisId.ToString());

                LNK_Pais.Text = product.pais;
                LBL_CodigoPais.Text = product.codigoPais;
                LBL_Estandar.Text =  product.standar.ToString();
                LBL_Reducido1.Text = product.reducido1.ToString();
                LBL_Reducido2.Text = product.reducido2.ToString();
                LBL_SuperReducido.Text = product.superReducido.ToString();
                LBL_Cero.Text = product.cero.ToString();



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

            if ((string.IsNullOrEmpty(TXT_BuscadorCriterios.Text)))
            {
                Notificador.Mostrar("Es necesario agregar un dato a buscar");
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
        ImpuestoPaisBLL bll = new ImpuestoPaisBLL();
        int idPais = (Int32)Session["paisId"];
        if (idPais == 0)
        {
            if ((!string.IsNullOrEmpty(TXT_Pais.Text))&& (!string.IsNullOrEmpty(TXT_CodigoPais.Text)))
            {

                ImpuestoPais pais = new ImpuestoPais();
                pais.pais = TXT_Pais.Text;
                pais.codigoPais = TXT_CodigoPais.Text;
                pais.standar = string.IsNullOrEmpty(TXT_Standar.Text) ? 0 : Convert.ToDecimal(TXT_Standar.Text);
                pais.reducido1 = string.IsNullOrEmpty(TXT_Reducido1.Text) ? 0 : Convert.ToDecimal(TXT_Reducido1.Text);
                pais.reducido2 = string.IsNullOrEmpty(TXT_Reducido2.Text) ? 0 : Convert.ToDecimal(TXT_Reducido2.Text);
                pais.superReducido = string.IsNullOrEmpty(TXT_SuperReducido.Text) ? 0 : Convert.ToDecimal(TXT_SuperReducido.Text);
                pais.cero = string.IsNullOrEmpty(TXT_Cero.Text) ? 0 : Convert.ToDecimal(TXT_Cero.Text);
                int idpais = bll.New(pais);
            }
            else
            {
                Notificador.Mostrar("El nombre del pais y el codigo no puede ser vacio");
            }
        }
        else
        {
            ImpuestoPais pais= bll.Get(idPais);
            pais.pais = TXT_Pais.Text;
            pais.codigoPais = TXT_CodigoPais.Text;
            pais.standar = string.IsNullOrEmpty(TXT_Standar.Text) ? 0 : Convert.ToDecimal(TXT_Standar.Text);
            pais.reducido1 = string.IsNullOrEmpty(TXT_Reducido1.Text) ? 0 : Convert.ToDecimal(TXT_Reducido1.Text);
            pais.reducido2 = string.IsNullOrEmpty(TXT_Reducido2.Text) ? 0 : Convert.ToDecimal(TXT_Reducido2.Text);
            pais.superReducido = string.IsNullOrEmpty(TXT_SuperReducido.Text) ? 0 : Convert.ToDecimal(TXT_SuperReducido.Text);
            pais.cero = string.IsNullOrEmpty(TXT_Cero.Text) ? 0 : Convert.ToDecimal(TXT_Cero.Text);
            bll.Update(pais);

        }
        // Se inicializa el formulario con la informacion de todos los productos Publicados
        Buscar(string.Empty, this.pagina);

    }
    protected void BTN_addPais_Click(object sender, EventArgs e)
    {
        try
        {
            Session["paisId"] = 0;
            LBL_TituloModal.Text = "Añadir datos de nuevo pais";
            TXT_Pais.Text = string.Empty;
            TXT_CodigoPais.Text = string.Empty;
            TXT_Standar.Text = string.Empty;
            TXT_Reducido1.Text = string.Empty;
            TXT_Reducido2.Text = string.Empty;
            TXT_SuperReducido.Text = string.Empty;
            TXT_Cero.Text = string.Empty;
            // Se muestra la ventana modal con el listado de cuentas de vendedor
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            //mostrar modal de creacion de registro
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected ImpuestoPais getSeleccionado(GridView grid)
    {
        try
        {
            ImpuestoPais result = null;
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;

            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    ImpuestoPaisBLL alertBll = new ImpuestoPaisBLL();
                    ImpuestoPais alert = alertBll.Get(int.Parse(id));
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
    protected void BTN_ModificarPais_Click(object sender, EventArgs e)
    {
        try
        {
            ImpuestoPais pais = getSeleccionado(GRD_ImpuestoPais);

            if (pais != null)
            {
                Session["paisId"] = pais.impuestoPaisId;
                LBL_TituloModal.Text = "Modificar datos de " + pais.pais;
                TXT_Pais.Text = pais.pais;
                TXT_CodigoPais.Text = pais.codigoPais;
                TXT_Standar.Text = pais.standar.ToString();
                TXT_Reducido1.Text = pais.reducido1.ToString();
                TXT_Reducido2.Text = pais.reducido2.ToString();
                TXT_SuperReducido.Text = pais.superReducido.ToString();
                TXT_Cero.Text = pais.cero.ToString();


                // Se muestra la ventana modal con el listado de cuentas de vendedor
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            }
            else
            {
                Notificador.Mostrar("Para modificar debe seleccionar un solo registro, puede que no haya ninguno o que varios estén sellecionados");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    protected void BTN_EliminarPais_Click(object sender, EventArgs e)
    {
        try
        {

            int filasModificadas = BorrarFilasSeleccionadas(GRD_ImpuestoPais);
            Buscar(TXT_BuscadorCriterios.Text, 0);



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
 
    private static void deletePais(ImpuestoPaisBLL alertBll, ImpuestoPais alert)
    {
        // se borra la alerta 
        alertBll.Delete(alert.impuestoPaisId);

    }

    private static void AceptIva(ImpuestoPaisBLL alertBll, ImpuestoPais alert)
    {
         alertBll.Delete(alert.impuestoPaisId);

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

                    ImpuestoPaisBLL alertBll = new ImpuestoPaisBLL();
                    ImpuestoPais alert = alertBll.Get(int.Parse(id));
                    deletePais(alertBll, alert);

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
 
    protected void GRD_ImpuestoPais_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {

        }
    }

    protected void GRD_ImpuestoPais_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_ImpuestoPais.PageIndex = e.NewPageIndex;


        Buscar(TXT_BuscadorCriterios.Text, e.NewPageIndex);
    }

    #endregion

    #region METODOS

    private void ConfigurarFormulario()
    {

        TXT_BuscadorCriterios.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + BTN_Filtrar.UniqueID + "','')");
    }

     private void Buscar(string criterios, int pagina)
    {

        ImpuestoPaisBLL  bll = new ImpuestoPaisBLL();
        List<ImpuestoPais> list= new List<ImpuestoPais>();
        if (string.IsNullOrEmpty(criterios))
        {
                list.AddRange(bll.List(pagina));
        }
        else
        {
                list.AddRange(bll.List(criterios,pagina));
        }

        int resultCount=list.Count;
        if (string.IsNullOrEmpty(criterios) )
        {
            resultCount = bll.List().Count();
        }
        if (!string.IsNullOrEmpty(criterios))
        {
            resultCount = bll.List(criterios).Count();
        }
        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado paises para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_ImpuestoPais.DataSource = null;
            GRD_ImpuestoPais.DataBind();
        }
        else
        {

            List<ImpuestoPais> resultados = new List<ImpuestoPais>();

            try
            {
                resultados = list.OrderBy(o => o.pais).ToList(); ;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de alertas. Detalle: <" + ex.Message + ">");
            }

            GRD_ImpuestoPais.DataSource = resultados;
            GRD_ImpuestoPais.DataBind();

            MakeAccessible(GRD_ImpuestoPais);
            ActivarCheckBoxSeleccionarFilas(GRD_ImpuestoPais);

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

            Buscar(TXT_BuscadorCriterios.Text, pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion
}