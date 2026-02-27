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

public partial class datosCarriers : System.Web.UI.Page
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

            Buscar(string.Empty, this.pagina);

        }

    }

    private void CargarModalMercado(int sellerid,string selectedValue = null)
    {
        try
        {
            List<Destination> resultados = new List<Destination>();
            if (sellerid == -1)
            {
                List<Seller> sellers = new SellerBLL().List(false);
                foreach (Seller s in sellers)
                {
                    List<Destination> destinations = new DestinationBLL().List(s.Id, false);
                    resultados.AddRange(destinations);
                }

            }
            else
            {
                resultados.AddRange(new DestinationBLL().List(sellerid, false));
            }
            DDL_Mercado.Items.Clear();

            if (resultados != null && resultados.Count > 0)
            {
                DDL_Mercado.DataTextField = "name";
                DDL_Mercado.DataValueField = "Id";

                DDL_Mercado.DataSource = resultados;
                DDL_Mercado.DataBind();
            }
            SeleccionarOpcionEnDesplegable(ref DDL_Mercado, selectedValue);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los datos de paises. " + ex.Message);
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
            CarrierDTO product = (CarrierDTO)e.Row.DataItem;

            try
            {
                Label LNK_Cuenta = (Label)e.Row.FindControl("LNK_Cuenta");
                Label LBL_Mercado = (Label)e.Row.FindControl("LBL_Mercado");

                Label LBL_Empresa = (Label)e.Row.FindControl("LBL_Empresa");
                Label LBL_Nombre = (Label)e.Row.FindControl("LBL_Nombre");
                Label LBL_Metodo = (Label)e.Row.FindControl("LBL_Metodo");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("ID", product.carrierId.ToString());

                LNK_Cuenta.Text = new SellerBLL().GetSeller(product.SellerID).Name;
                LBL_Mercado.Text = new DestinationBLL().Get(product.DestinationID).Name;
                LBL_Empresa.Text = product.carrierName;
                LBL_Nombre.Text = product.Nombre;
                LBL_Metodo.Text = product.Metodo;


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
        CarrierBLL bll = new CarrierBLL();
        int idCarrier = (Int32)Session["CarrierId"];
        if (idCarrier == 0)
        {
            if ((!string.IsNullOrEmpty(DDL_Mercado.SelectedValue)))
            {
                Destination d = new DestinationBLL().Get(int.Parse(DDL_Mercado.SelectedValue));
                CarrierDTO carrier = new CarrierDTO();
                carrier.SellerID = d.SellerID;
                carrier.DestinationID =int.Parse(DDL_Mercado.SelectedValue);
                carrier.carrierName =TXT_Empresa.Text;
                carrier.Nombre =TXT_NombreEnvio.Text;
                carrier.Metodo =TXT_MetodoEnvio.Text;
                int idC = bll.New(carrier);
            }
            else
            {
                Notificador.Mostrar("El nombre es obligatorio");
            }
        }
        else
        {
            Destination d = new DestinationBLL().Get(int.Parse(DDL_Mercado.SelectedValue));
            CarrierDTO carrier = bll.Get(idCarrier);
            carrier.SellerID = d.SellerID;
            carrier.DestinationID = int.Parse(DDL_Mercado.SelectedValue);
            carrier.carrierName = TXT_Empresa.Text;
            carrier.Nombre = TXT_NombreEnvio.Text;
            carrier.Metodo = TXT_MetodoEnvio.Text;
            bll.Update(carrier);

        }
        // Se inicializa el formulario con la informacion de todos los productos Publicados
        Buscar(TXT_BuscadorCriterios.Text, this.pagina);

    }
    protected void BTN_addCategoria_Click(object sender, EventArgs e)
    {
        try
        {
            Session["CarrierId"] = 0;
            LBL_TituloModal.Text = "Añadir datos de nueva empresa";
            //CargarModalCuenta();
            DDL_Mercado.Enabled = true;
            CargarModalMercado(-1);
            // Se muestra la ventana modal con el listado de cuentas de vendedor
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
            //mostrar modal de creacion de registro
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected CarrierDTO getSeleccionado(GridView grid)
    {
        try
        {
            CarrierDTO result = null;
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;

            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string id = filaCheckBox.Attributes["ID"].ToString();

                    CarrierBLL alertBll = new CarrierBLL();
                    CarrierDTO alert = alertBll.Get(int.Parse(id));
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
            CarrierDTO carrier = getSeleccionado(GRD_Categoria);

            if (carrier != null)
            {
                Session["CarrierId"] = carrier.carrierId;
                LBL_TituloModal.Text = "Modificar datos de categoria";
                DDL_Mercado.Enabled = false;
                CargarModalMercado(carrier.SellerID, carrier.DestinationID.ToString());
                TXT_Empresa.Text = carrier.carrierName;
                TXT_NombreEnvio.Text = carrier.Nombre;
                TXT_MetodoEnvio.Text = carrier.Metodo;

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
 
    private static void deleteCarrier(CarrierBLL alertBll, CarrierDTO alert)
    {
        // se borra la alerta 
        alertBll.Delete(alert.carrierId);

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

                    CarrierBLL alertBll = new CarrierBLL();
                    CarrierDTO alert = alertBll.Get(int.Parse(id));
                    deleteCarrier(alertBll, alert);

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
        CarrierBLL  bll = new CarrierBLL();
        List<CarrierDTO> list= new List<CarrierDTO>();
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
            Notificador.Mostrar("No se han encontrado datos para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Categoria.DataSource = null;
            GRD_Categoria.DataBind();
        }
        else
        {

            List<CarrierDTO> resultados = new List<CarrierDTO>();

            try
            {
                resultados = list.OrderBy(o => o.carrierName).ToList(); ;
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
            CarrierBLL carrierBLL = new CarrierBLL();
            List<CarrierDTO> carriers = carrierBLL.List();
            List<Destination> pendientes = new List<Destination>();
            List<Seller> sellers = new SellerBLL().List(false);
            foreach (Seller s in sellers)
            {
                List<Destination> destinations = new DestinationBLL().List(s.Id, false);
                foreach (Destination d in destinations)
                {
                    List<CarrierDTO> existecarrier = carriers.Where(o => o.SellerID == s.Id && o.DestinationID == d.Id).ToList();

                    if (existecarrier!=null && existecarrier.Count>0)
                    {
                        pendientes.Add(d);
                    }
                }
            }
            if (pendientes.Count > 0)
            {
                LBL_Pendientes.Text="Existen mercados de envio sin configurar";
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