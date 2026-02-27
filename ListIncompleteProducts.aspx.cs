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
using System.Collections.Specialized;

public partial class ListIncompleteProducts : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ConfigurarFormulario();
            
            // Se inicializa el formulario con la informacion de todos los productos Publicados
            //Buscar(string.Empty, string.Empty);
            Notificador.Mostrar("Utilice el buscador para localizar el/los productos de su interes");
        }
    }

    #region EVENTOS

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductIncompleteDetail product = (ProductIncompleteDetail)e.Row.DataItem;

            try
            {
                HyperLink LNK_Sku = (HyperLink)e.Row.FindControl("LNK_Sku");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_CausaError = (Label)e.Row.FindControl("LBL_CausaError");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                Label LBL_Name = (Label)e.Row.FindControl("LBL_Name");
                Label LBL_PrecioOriginal = (Label)e.Row.FindControl("LBL_PrecioOriginal");
                Label LBL_Tax = (Label)e.Row.FindControl("LBL_Tax");                
                Label LBL_LowPriceLimitPercent = (Label)e.Row.FindControl("LBL_LowPriceLimitPercent");
                Label LBL_CreationDate = (Label)e.Row.FindControl("LBL_CreationDate");
                HyperLink HPL_Competitor = (HyperLink)e.Row.FindControl("HPL_Competitor");




                if (!string.IsNullOrEmpty(product.Name))
                {
                    LBL_Name.Text = Functions.CutString(product.Name, 25, true);
                    LBL_Name.ToolTip = product.Name;
                }
                else
                {
                    LBL_Name.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No existe NOMBRE para el producto\">Pendiente Nombre</span>");
                }
                LBL_Provider.Text = product.Provider;
                if (!string.IsNullOrEmpty(product.CausaError))
                {
                    LBL_CausaError.Text = string.Format("&nbsp;<span class=\"label label-warning\" title=\"{0}\">{0}</span>", product.CausaError);
                }
                else
                {
                    LBL_CausaError.Text = string.Format("&nbsp;<span class=\"label label-danger\" title=\"{0}\">{0}</span>", product.CausaError);

                }
                LBL_Quantity.Text = product.Quantity.ToString();
                LBL_CreationDate.Text = product.CreationDate.ToString("dd/MM/yyyy HH:mm:ss");
                if (!string.IsNullOrEmpty(product.LowPriceLimitPercent.ToString()))
                {
                    LBL_LowPriceLimitPercent.Text = product.LowPriceLimitPercent.ToString();
                }
                else
                {
                    LBL_LowPriceLimitPercent.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No existe Margen Comercial para el producto\">Pendiente Margen Comercial</span>");

                }

                if (product.Price.HasValue)
                {
                    LBL_PrecioOriginal.Text = product.Price.ToString() + " " + _activeUser.Seller.Currency;
                }
                else
                {
                    LBL_PrecioOriginal.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No existe PRECIO para el producto\">Pendiente Precio</span>");

                }

                if (product.Tax.HasValue)
                {
                    LBL_Tax.Text = product.Tax.ToString() + " %";
                }
                else
                {
                    LBL_Tax.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No existe Impuesto para el producto\">Pendiente Impuestos</span>");

                }

                LNK_Sku.Text = product.Sku;
                //LNK_Sku.NavigateUrl = "ProductData.aspx?sku=" + product.Sku;
                //LNK_Sku.ToolTip = "Pulse para acceder al historico de actualizaciones de precios de este producto";

                if (product.Weight != null)
                {
                    LBL_Weight.Text = product.Weight.ToString();
                }

                // Competencia
                ProductDetailBLL bll = new ProductDetailBLL();
                ProductDetail existingProduct = bll.Get(_activeUser.Seller.Id, product.Sku);

                if (existingProduct != null)
                {
                    HPL_Competitor.Text = existingProduct.Provider;
                    HPL_Competitor.Attributes.Add("data-original-title", existingProduct.Sku);
                    HPL_Competitor.Attributes.Add("data-content", string.Format("<table><tr><td>Precio:</td><th>{0} {1}</th></tr><tr><td>IVA: </td><th>{2} %</th></tr><tr><td>Margen: </td><th>{3} %</th></tr><tr><td>Peso: </td><th>{4} kg.</th></tr><tr><td>Stock: </td><th>{5} ud.</th></tr></table>", existingProduct.Price, _activeUser.Seller.Currency, existingProduct.Tax, existingProduct.LowPriceLimitPercent, existingProduct.Weight, existingProduct.Quantity));
                }
                
                // Condiciones especiales de proveedor para la publicacion

                Provider provider = new ProviderBLL().Get(product.ProviderID.Value);

                if (provider.MinimumPrice.HasValue && product.Price < provider.MinimumPrice.Value)
                {
                    LBL_PrecioOriginal.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No cumple el mínimo configurado para el proveedor {1}\">Mínimo {0}</span>", provider.MinimumPrice.Value.ToString(), provider.Name);
                }

                if (provider.MinimumQuantity.HasValue && product.Quantity < provider.MinimumQuantity)
                {
                    LBL_Quantity.Text += string.Format("&nbsp;<span class=\"label label-info\" title=\"No cumple el mínimo configurado para el proveedor {1}\">Mínimo {0}</span>", provider.MinimumQuantity.Value.ToString(), provider.Name);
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
            Buscar(TXT_BuscadorCriterios.Text, ObtenerProveedorSeleccionado());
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
            Buscar(TXT_BuscadorCriterios.Text, ObtenerProveedorSeleccionado());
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


    protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string sku = e.CommandArgument.ToString();
        
        if (e.CommandName == "Simulate")
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    
    #endregion

    #region METODOS
    

    private void ConfigurarFormulario()
    {
        CargarFiltroProveedor();

        CargarResumenTotales();

        TXT_BuscadorCriterios.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + BTN_Buscar.UniqueID + "','')");
    }

    private void CargarResumenTotales()
    {
        ProductIncompleteDetailBLL bll = new ProductIncompleteDetailBLL();
        
        int countProducts = bll.GetNumberOfIncompleteProducts(_activeUser.Seller.Id);
        
        LBL_ResumenContadorTotal.Text = countProducts.ToString();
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

                DDL_FiltroProveedor.DataSource = providers;
                DDL_FiltroProveedor.DataBind();
            }

            DDL_FiltroProveedor.Items.Insert(0, new ListItem("Todos los proveedores", "-1"));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }

    private void Buscar(string criterios, string proveedor)
    {

        ProductIncompleteDetailBLL bll = new ProductIncompleteDetailBLL();

        int resultCount = bll.SearchResultCount(criterios, proveedor, _activeUser.Seller.Id);

        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado productos para los criterios seleccionados.");
            ActualizarResumenTotales(0);
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {

            List<ProductIncompleteDetail> resultados = new List<ProductIncompleteDetail>();

            try
            {
                resultados = bll.Search(criterios, proveedor, _activeUser.Seller.Id);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Error al cargar el listado de productos incompletos. Detalle: <" + ex.Message + ">");
            }

            GRD_Libros.DataSource = resultados;
            GRD_Libros.DataBind();

            MakeAccessible(GRD_Libros);
            //ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            ActualizarResumenTotales(resultCount);
        }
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

    public override void VerifyRenderingInServerForm(Control control) { }

    #endregion
}
