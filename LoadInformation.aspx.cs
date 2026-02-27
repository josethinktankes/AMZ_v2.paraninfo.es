using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Data;

public partial class LoadInformation : System.Web.UI.Page
{
    private int totalMejorPrecio;
    private string modalType = string.Empty;
    private int pagina = 0;
    private int _activeLoad
    {
        get { return (int)Session["idLoad"]; }
    }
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
     int idLoad = 0;
     //  PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);

        if (!Page.IsPostBack)
        {


            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }

            if (!(Request["id"] != null && int.TryParse(Request["id"], out idLoad)))
            {
                Notificador.Mostrar("Error al obtener la informacion de la carga");
            }
            else
            {
                Session["idLoad"] = idLoad;
                ProductLoadBLL loadBll = new ProductLoadBLL();
                ProductLoad load = loadBll.Get(idLoad);
                if (load != null)
                {
                    ProductLoadProviderBLL relBll = new ProductLoadProviderBLL();
                    List<ProductLoadProvider> list = relBll.List(load.ID);
                    if (list != null && list.Count > 0)
                    {
                        RPT_Graficas.DataSource = list;
                        RPT_Graficas.DataBind();
                    }
                    else
                    {
                        RPT_Graficas.Visible = false;
                        DIV_distribucion.Visible = false;
                    }

                    LIT_Titulo.Text = string.Format("Informacion asociada a la carga del fichero: {0}", load.FileName);
                    LIT_Fecha.Text = load.RequestDate.ToString();
                    LIT_Products.Text = load.NumberOfProductsOnFile!=null?load.NumberOfProductsOnFile.ToString():"0";
                    LIT_Errores.Text = load.numErrors != null ? load.numErrors.ToString() : "0" ;
                    if (LIT_Errores.Text == "0")
                        LinkButtonErrores.Visible = false;
                    LIT_Pendings.Text = load.numPendings!=null?load.numPendings.ToString():"0";
                    if (LIT_Pendings.Text == "0")
                        LinkButtonPending.Visible = false;
                    LIT_PriceAlerts.Text = load.numPriceAlerts!=null?load.numPriceAlerts.ToString():"0";
                    if (LIT_PriceAlerts.Text == "0")
                        LinkButtonPrice.Visible = false;
                    LIT_TaxAlerts.Text = load.numPriceAlertsTax != null ? load.numPriceAlertsTax.ToString() : "0";
                    if (LIT_TaxAlerts.Text == "0")
                        LinkButtonTax.Visible = false;
                    LIT_Update.Text = load.NumberOfProductsOnFileToUpdate!=null?load.NumberOfProductsOnFileToUpdate.ToString():"0";
                    LIT_Duplicados.Text = load.numDuplicates != null ? load.numDuplicates.ToString() : "0";
                    if (LIT_Duplicados.Text == "0")
                        LinkButtonDuplicados.Visible = false;
                    LIT_Warnings.Text = load.numWarnings!= null ? load.numWarnings.ToString() : "0";
                    if (LIT_Warnings.Text == "0")
                        LinkButtonWarning.Visible = false;

                    loadModal();
                }
                else
                {
                    Notificador.Mostrar("Error al obtener la informacion de la carga, no existe carga asociada al id "+idLoad);
                }

            }



        }

    }

    private void loadModal()
    {
        if (!string.IsNullOrEmpty(modalType)&&(_activeLoad > 0))
        {
            LIT_titulomodal.Text = string.Format("Datos almacenados para el tipo de informacion seleccionado ({0})", modalType);
            ProductLoadErrorsBLL bll = new ProductLoadErrorsBLL();
            List<ProductLoadErrors> list = bll.List(_activeLoad, modalType);
            int numDatos = 200;
            if (list.Count > numDatos)
            {
                LIT_titulomodal.Text = string.Format("Datos almacenados para el tipo de informacion seleccionado ({0}) se muestran {1} datos de un total de {2}", modalType, numDatos, list.Count);
                list = list.GetRange(0, numDatos);
            }
            GRD_Datos.DataSource = list;
            GRD_Datos.DataBind();
            modalType = string.Empty;
        }
    }


    #region EVENTOS
     public void LinkButtonErrores_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.ERROR;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }
    public void LinkButtonDuplicados_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.DUPLICATE;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }
    public void LinkButtonWarning_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.WARNING;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }
    public void LinkButtonPending_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.PENDING;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }
    public void LinkButtonPrice_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.PRICE;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }

    public void LinkButtonTax_Click(Object sender, EventArgs e)
    {
        modalType = AmazonRepricingClasses.Utils.Constants.ProductLoadErrors.TAX;
        loadModal();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }


    #endregion

    #region METODOS

    protected void GRD_Datos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductLoadErrors error = (ProductLoadErrors)e.Row.DataItem;

            Literal LIT_descripcion = (Literal)e.Row.FindControl("LIT_descripcion");

            LIT_descripcion.Text = error.Descripcion;
        }
    }

    protected void GRD_Datos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GRD_Datos.PageIndex = e.NewPageIndex;
        GRD_Datos.DataBind();
        // ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
    }

    protected void RPT_Graficas_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            ProductLoadProvider loadProvider = (ProductLoadProvider)e.Item.DataItem;

            try
            {

                Label LBL_Name = (Label)e.Item.FindControl("LBL_Name");
                Label LBL_add = (Label)e.Item.FindControl("LBL_add");
                Label LBL_update = (Label)e.Item.FindControl("LBL_update");
                Label LBL_remove = (Label)e.Item.FindControl("LBL_remove");
                // Chart ChartFiles = (Chart)e.Item.FindControl("ChartFiles");

                Destination destination = new DestinationBLL().Get(loadProvider.destinationID);
                Seller seller = new SellerBLL().GetSeller(loadProvider.sellerID);
                LBL_Name.Text = seller.Name + " - " + destination.Name;
                LBL_add.Text = loadProvider.numProductsAdd.ToString();
                LBL_update.Text = loadProvider.numStocks.ToString();
                LBL_remove.Text = loadProvider.numProductsDel.ToString();
                //loadChart(loadProvider, ChartFiles);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }
    private void loadChart(ProductLoadProvider resultados, Chart ChartFiles)
    {
        if (resultados == null)
        {
            ChartFiles.Visible = false;
            return;
        }
        int t = 0;
        string titleLegend = "Legend1";
        string titleChartArea = "ChartArea1";
        ChartFiles.Series.Add(t.ToString());
        ChartFiles.ChartAreas.Add(titleChartArea);
        //ChartFiles.Series[t].ChartArea = titleChartArea;
        SeriesChartType enumTipoGrafico = SeriesChartType.Pie;
        ChartFiles.Series[t].ChartType = enumTipoGrafico;
        //ChartFiles.Series[t].BorderWidth = 2;
        ChartFiles.Series[t].ToolTip = "(#VALX, #VALY)";
        //ChartFiles.ChartAreas[titleChartArea].AxisX.Title = "Productos";
        //ChartFiles.ChartAreas[titleChartArea].AxisY.Title = "Productos";
        ChartFiles.Legends.Add(titleChartArea);
        ChartFiles.Legends[titleChartArea].Docking = Docking.Bottom;
        ChartFiles.Series[t].Label = "(#VALX, #VALY)";
        ChartFiles.Legends[titleChartArea].Title = "Productos";
        ChartFiles.Legends[titleChartArea].Enabled = true;
        ChartFiles.ChartAreas[titleChartArea].Area3DStyle.Enable3D = true;

        ChartFiles.Series[t].Points.AddXY("Añadidos", resultados.numProductsAdd);
            ChartFiles.Series[t].Points.AddXY("Borrados", resultados.numProductsDel);
            ChartFiles.Series[t].Points.AddXY("Actualizados", resultados.numStocks);

        ChartFiles.Palette = ChartColorPalette.EarthTones;
        ChartFiles.BackColor = System.Drawing.Color.Transparent;

    }

    #endregion





}