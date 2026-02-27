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

public partial class ViewExecution : System.Web.UI.Page
{
    private int executionID;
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
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx", true);
            }

            if (Request["id"] == null)
            {
                Response.Redirect("ListExecutions.aspx", true);
            }

            if (!int.TryParse(Request["id"].ToString(), out executionID))
            {
                Notificador.Mostrar("La ejecucion a la que intenta acceder no existe en el sistema. <a href='ListExecutions.aspx'>Volver al listado de ejecuciones</a>");
            }
            

            ConfigurarFormulario();

            Buscar(string.Empty, 1, pagina);
        }
        else
        {
            if (!int.TryParse(Request["id"].ToString(), out executionID))
            {
                Notificador.Mostrar("La ejecucion a la que intenta acceder no existe en el sistema. <a href='ListExecutions.aspx'>Volver al listado de ejecuciones</a>");
            }
        }
    }

    #region METODOS

    private void ConfigurarFormulario()
    {
        CargarFiltroEstado();

        ExecutionBLL bll = new ExecutionBLL();

        Execution execution = bll.Get(executionID);

        if (execution != null)
        {
            LBL_RequestDate.Text = execution.RequestDate.Value.ToShortDateString() + " " + execution.RequestDate.Value.ToShortTimeString();
            LBL_ResponseDate.Text = execution.ResponseDate.Value.ToShortDateString() + " " + execution.ResponseDate.Value.ToShortTimeString();

            LBL_AmazonResponseId.Text = execution.AmazonResponseId;

            switch (execution.RequestType)
            {
                case Constants.ExecutionTypes.PRODUCT:
                    {
                        LBL_RequestType.Text = "PRODUCTOS";
                        break;
                    }
                case Constants.ExecutionTypes.IMAGE:
                    {
                        LBL_RequestType.Text = "IMAGENES";
                        break;
                    }
                case Constants.ExecutionTypes.INVENTORY:
                    {
                        LBL_RequestType.Text = "INVENTARIO";
                        break;
                    }
                case Constants.ExecutionTypes.PRICE:
                    {
                        LBL_RequestType.Text = "PRECIO";
                        break;
                    }
            }
        }
    }

    private void CargarFiltroEstado()
    {
        ListItem estadoItem;
        DDL_FiltroEstado.Items.Clear();

        estadoItem = new ListItem("Todos los estados", "-1");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("OK", Constants.ExecutionItemStates.PROCESSED.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("ERROR", Constants.ExecutionItemStates.ERROR.ToString());
        DDL_FiltroEstado.Items.Add(estadoItem);
    }

    //private void CargarListado()
    //{
    //    ExecutionItemBLL bll = new ExecutionItemBLL();

    //    List<ExecutionItem> resultados = bll.List(executionID);


    //    if (resultados != null && resultados.Count == 0)
    //    {
    //        Notificador.Mostrar(HttpContext.GetGlobalResourceObject("NotifierMessagesResource", "ListProducts_NoResults").ToString());
    //        ActualizarResumenTotales(new List<ExecutionItem>());
    //        GRD_Libros.DataSource = null;
    //        GRD_Libros.DataBind();
    //    }
    //    else
    //    {
    //        GRD_Libros.DataSource = resultados;
    //        GRD_Libros.DataBind();

    //        MakeAccessible(GRD_Libros);
    //        ActivarCheckBoxSeleccionarFilas(GRD_Libros);

    //        ActualizarResumenTotales(resultados);
    //    }
    //}

    private void Buscar(string criterios, int? estado, int pagina)
    {
        ExecutionItemBLL bll = new ExecutionItemBLL();

        int resultCount = bll.SearchResultCount(criterios, ObtenerEstadoSeleccionado(), executionID);

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado resultados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {

            List<ExecutionItem> resultados = bll.Search(criterios, estado, executionID, pagina);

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
        LBL_ResumenPedidosTotal.Text = resultados.ToString();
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

    private int? ObtenerEstadoSeleccionado()
    {
        if (DDL_FiltroEstado.SelectedValue == "-1")
            return null;
        else
            return int.Parse(DDL_FiltroEstado.SelectedValue);
    }

    #endregion

    #region EVENTOS

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ExecutionItem item = (ExecutionItem)e.Row.DataItem;

            try
            {
                Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                Label LBL_Estado = (Label)e.Row.FindControl("LBL_Estado");
                Label LBL_ResponseText = (Label)e.Row.FindControl("LBL_ResponseText");
                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                LBL_ResponseText.Text = item.ResponseText;
                
                LBL_Sku.Text = item.Sku;

                CHK_Seleccion.Attributes.Add("ID", item.Id.ToString());

                

                switch(item.State)
                {
                    case Constants.ExecutionItemStates.PROCESSED:
                        {
                            LBL_Estado.Text = "OK";
                            break;
                        }
                    case Constants.ExecutionItemStates.ERROR:
                        {
                            LBL_Estado.Text = "ERROR";
                            break;
                        }
                }
                
            }
            catch (Exception ex)
            { }
        }
    }

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), 0);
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
            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), 0);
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
            Notificador.Mostrar("La opcion de borrar no esta disponible");
            return;

            int filasModificadas = BorrarFilasSeleccionadas(GRD_Libros);

            if (filasModificadas > 0)
            {
                //CargarListado();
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

    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion

    #region PAGINADOR

    public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    {
        try
        {
            pagina = p.page;

            Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion

}
