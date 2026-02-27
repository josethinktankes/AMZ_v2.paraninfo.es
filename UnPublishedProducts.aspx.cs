using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Collections.Specialized;
using System.Collections;

public partial class UnPublishedProducts : System.Web.UI.Page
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
        // Paginador
        PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

        if (!Page.IsPostBack)
        {

            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            // Se inicializa el formulario con la informacion de todos los productos Publicados
            Buscar(string.Empty, Constants.ProductStates.INACTIVE, this.pagina);
        }
    }

    #region METODOS

    private void Buscar(string criterios, int? estado, int pagina)
    {
        ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);

        int resultCount = bll.SearchResultPages(criterios, estado, string.Empty);

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado productos No publicados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {

            List<Product> resultados = bll.Search(criterios, estado, string.Empty, pagina);

            GRD_Libros.DataSource = resultados;
            GRD_Libros.DataBind();

            MakeAccessible(GRD_Libros);
            ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            ActualizarResumenTotales(resultCount);
        }

        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);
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

    private void ActualizarResumenTotales(int resultados)
    {
        LBL_ResumenProductosTotal.Text = resultados.ToString();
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

    #endregion
    

    protected void BTN_BorrarSeleccionado_Click(object sender, EventArgs e)
    {
        try
        {
            Notificador.Mostrar("La opción de borrado de productos no esta disponible.");
            return;


            int filasModificadas = BorrarFilasSeleccionadas(GRD_Libros);

            if (filasModificadas > 0)
            {
                //CargarListado(0);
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

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            Buscar(TXT_BuscadorCriterios.Text, Constants.ProductStates.INACTIVE, 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Product product = (Product)e.Row.DataItem;

            try
            {
                Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");
                Label LBL_FechaUltimaActividad = (Label)e.Row.FindControl("LBL_FechaUltimaActividad");
                Label LBL_AmazonResponse = (Label)e.Row.FindControl("LBL_AmazonResponse");
                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                LBL_Name.Text = product.Detail.Name;

                LBL_Sku.Text = product.Sku;

                LBL_AmazonResponse.Text = product.AmazonResponseError;
                LBL_FechaUltimaActividad.Text = product.LastProcessingDate.Value.ToShortDateString() + " " + product.LastProcessingDate.Value.ToShortTimeString();

                //Execution lastProductExecution = new ExecutionBLL().GetLastExecution(Constants.ExecutionTypes.PRODUCT, product.Sku);

                //if (lastProductExecution != null)
                //{
                //    LBL_FechaUltimaActividad.Text = lastProductExecution.ResponseDate.Value.ToShortDateString() + " " + lastProductExecution.ResponseDate.Value.ToShortTimeString();

                //    string responseText = new ExecutionItemBLL().Get(product.Sku, lastProductExecution.Id).ResponseText;
                //    LBL_AmazonResponse.Text = responseText.Substring(0, responseText.Length < 50 ? responseText.Length : 50);
                //    LBL_AmazonResponse.ToolTip = responseText;
                //}
                //else
                //{
                //    LBL_AmazonResponse.Text = "El producto no aparece en ningún log de ejecucion de producto.";
                //}


                CHK_Seleccion.Attributes.Add("ID", product.Sku);

            }
            catch (Exception ex)
            { }
        }
    }



   

    #region PAGINADOR

    public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    {
        try
        {
            pagina = p.page;

            Buscar(TXT_BuscadorCriterios.Text, Constants.ProductStates.INACTIVE, pagina);
        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion
}