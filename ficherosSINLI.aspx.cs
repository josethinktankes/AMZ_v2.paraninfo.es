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

public partial class ficherosSINLI : System.Web.UI.Page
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



            Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los pedidos de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            if (Session["ficherosSinli"] == null)
            {
                FicheroSinliPedidoBLL bll = new FicheroSinliPedidoBLL();
                List<FicheroSinliPedido> l = bll.List(0);
                Session["ficherosSinli"] = l;
            }
            Buscar(string.Empty, this.pagina);

        }

    }
 
    #region EVENTOS
 
 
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
            if ((TXT_BuscadorCriterios.Text.Trim().Length>0)&&(TXT_BuscadorCriterios.Text.Trim().Length < 3))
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

    protected void GRD_Detalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            FicheroSinliPedidoDetalle product = (FicheroSinliPedidoDetalle)e.Row.DataItem;

            try
            {
                Label LBL_Isbn = (Label)e.Row.FindControl("LBL_Isbn");
                Label LBL_cantidad = (Label)e.Row.FindControl("LBL_cantidad");

                LBL_Isbn.Text = string.Format("{0}", product.isbn);
                LBL_cantidad.Text = string.Format("{0}", product.cantidad);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }



    protected void GRD_Sinli_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            FicheroSinliPedido product = (FicheroSinliPedido)e.Row.DataItem;

            try
            {
                Label LBL_CodPedido = (Label)e.Row.FindControl("LBL_CodPedido");
                Label LBL_NumTransaccion = (Label)e.Row.FindControl("LBL_NumTransaccion");

                Label LBL_CifProveedor = (Label)e.Row.FindControl("LBL_CifProveedor");
                HyperLink LBL_NombreFichero = (HyperLink)e.Row.FindControl("LBL_NombreFichero");
                Label LBL_Fecha = (Label)e.Row.FindControl("LBL_Fecha");
                Label LBL_NumProductos = (Label)e.Row.FindControl("LBL_NumProductos");

                //CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                //CHK_Seleccion.Attributes.Add("ID", product.categoriaId.ToString());

                LBL_CodPedido.Text = string.Format("PED{0:0000000}", product.codPedido);
                LBL_NumTransaccion.Text = string.Format("{0:0000000}", product.numTransaccion);

                int sellerID = 1;// ((User)Session["ActiveUser"]).Seller.Id;
                string providerName = string.Empty;
                try
                {
                    ProviderBLL bllprovider = new ProviderBLL();
                    Provider p = bllprovider.GetByCIF(product.CIFProveedor, sellerID);
                    if (p != null)
                        providerName = p.Name;
                }
                catch (Exception ex) { }

                LBL_CifProveedor.Text = product.CIFProveedor+" "+providerName;

                LBL_NombreFichero.Text = product.fichero;
                LBL_NombreFichero.NavigateUrl = "Uploads/temp/" + product.fichero;
                LBL_NombreFichero.ToolTip = "Pulse para acceder al fichero generado";
                LBL_Fecha.Text = product.fecha.ToShortDateString();
                FicheroSinliPedidoDetalleBLL bll = new FicheroSinliPedidoDetalleBLL();
                List<FicheroSinliPedidoDetalle> detalle = bll.GetPedido(product.idFicheroSinliPedido);
                LBL_NumProductos.Text = string.Format("{0}", detalle.Count);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    protected void GRD_Sinli_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string idFicheroSinliPedido = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {
            //se cargan los datos del modal
            FicheroSinliPedidoBLL bllPedido = new FicheroSinliPedidoBLL();
            FicheroSinliPedido pedido = bllPedido.Get(Convert.ToInt32(idFicheroSinliPedido));
            LBL_TituloModal.Text= string.Format("PED{0:0000000} Proveedor: {1} Fecha:{2}", pedido.codPedido,pedido.CIFProveedor,pedido.fecha.ToShortDateString());

            FicheroSinliPedidoDetalleBLL bll = new FicheroSinliPedidoDetalleBLL();
            List<FicheroSinliPedidoDetalle> detalle = bll.GetPedido(Convert.ToInt32(idFicheroSinliPedido));
            GRD_Detalle.DataSource = detalle;
            GRD_Detalle.DataBind();

            // Se lanza la ventana modal html
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);

        }
    }

    protected void GRD_Sinli_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_Sinli.PageIndex = e.NewPageIndex;


        Buscar(TXT_BuscadorCriterios.Text, e.NewPageIndex);
    }

    #endregion

    #region METODOS

 
     private void Buscar(string criterios, int pagina)
    {
        FicheroSinliPedidoBLL  bll = new FicheroSinliPedidoBLL();
        List<FicheroSinliPedido> list= new List<FicheroSinliPedido>();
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
            Notificador.Mostrar("No se han encontrado pedidos para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Sinli.DataSource = null;
            GRD_Sinli.DataBind();
        }
        else
        {

            List<FicheroSinliPedido> resultados = new List<FicheroSinliPedido>();

            try
            {
                resultados = list.ToList(); 
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de datos. Detalle: <" + ex.Message + ">");
            }

            GRD_Sinli.DataSource = resultados;
            GRD_Sinli.DataBind();

            MakeAccessible(GRD_Sinli);
           // ActivarCheckBoxSeleccionarFilas(GRD_Sinli);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }


    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenContadorResultados.Text = resultados.ToString();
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