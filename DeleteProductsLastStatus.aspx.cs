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

public partial class DeleteProductsLastStatus : System.Web.UI.Page
{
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


            //Notificador.Mostrar("Utilice el buscador y/o los filtros para localizar el/los producto de su interés");

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            Buscar(this.pagina);
        }

    }

    private void Buscar(int pagina)
    {

        ProviderLastStatusBLL bll = new ProviderLastStatusBLL();
        List<KeyValuePair<string,Int32>> resultados = new List<KeyValuePair<string, Int32>>();

        int resultCount = bll.ListGroupProvider().Count;
            try
            {
            resultados = bll.ListGroupProvider(pagina);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de proveedores. Detalle: <" + ex.Message + ">");
            }

            GRD_Proveedores.DataSource = resultados;
            GRD_Proveedores.DataBind();

            MakeAccessible(GRD_Proveedores);
            ActivarCheckBoxSeleccionarFilas(GRD_Proveedores);

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }

    protected void BTN_Eliminar_Click(object sender, EventArgs e)
    {
        try
        {
            int filasModificadas = BorrarFilasSeleccionadas(GRD_Proveedores);
            Buscar(0);

            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se han eliminado " + filasModificadas + " Proveedor/s correctamente.");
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
                    string PROVIDERNAME = filaCheckBox.Attributes["PROVIDERNAME"].ToString();

                    ProviderLastStatusBLL bll = new ProviderLastStatusBLL();
                    bll.DeleteProvider(PROVIDERNAME);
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

    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, Int32> provider = (KeyValuePair<string, Int32>)e.Row.DataItem;

            try
            {
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_NumProductos = (Label)e.Row.FindControl("LBL_NumProductos");
                Label LBL_LastUpdate = (Label)e.Row.FindControl("LBL_LastUpdate");
                Label LBL_FirstUpdate = (Label)e.Row.FindControl("LBL_FirstUpdate");

                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("PROVIDERNAME", provider.Key.ToString());

                LBL_Provider.Text = provider.Key.ToString();
                LBL_NumProductos.Text = provider.Value.ToString();
                ProviderLastStatusBLL bll = new ProviderLastStatusBLL();
                LBL_LastUpdate.Text = bll.GetLast(provider.Key.ToString()).ToString();
                LBL_FirstUpdate.Text = bll.GetFirst(provider.Key.ToString()).ToString();

                //CHK_Seleccion.Attributes.Add("ID", product.Sku);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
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

    protected void GRD_Proveedores_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();

        if (e.CommandName == "Simulate")
        {

        }
    }
    #region PAGINADOR

    public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    {
        try
        {
            pagina = p.page;

            Buscar(pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion


}