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
using System.Xml;

public partial class ListExecutions : System.Web.UI.Page
{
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
        if (!Page.IsPostBack)
        {
            InitializeDateFilter();
            List();
        }
    }

    private void InitializeDateFilter()
    {
        TXT_Periodo.Text = DateTime.Now.AddDays(-1).ToShortDateString() + " - " + DateTime.Now.ToShortDateString();
    }


    private void List()
    {
        DateTime? initDate;
        DateTime? endDate;

        GetSelectedDateRange(TXT_Periodo.Text, out initDate, out endDate);

        ProductLoadBLL productLoadBLL = new ProductLoadBLL();

        List<ProductLoad> productLoads = productLoadBLL.List(_activeUser.Seller.Id, null, initDate, endDate);

        

        productLoads = productLoads.OrderByDescending(p => p.RequestDate).ToList();

        if (productLoads != null && productLoads.Count > 0)
        {
            GRD_ProductLoads.DataSource = productLoads;
            GRD_ProductLoads.DataBind();
        }
        else
        {
            Notificador.Mostrar("No existen cargas de datos solicitadas en el sistema");
        }


        
    }

    protected void GRD_ProductLoads_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        int productLoadID = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "ListExecutions")
        {
            try
            {
                ExecutionBLL bll = new ExecutionBLL();

                List<Execution> results = bll.ListByProductLoad(_activeUser.Seller.Id, productLoadID);


                if (results == null || results.Count == 0)
                {
                    Notificador.Mostrar("La carga de datos seleccionada no ha provocado ninguna comunicación directa con los mercados de Amazon. Por ejemplo, una carga de pesos no provoca una comunicacion sino que simplemente actualiza la información de la herramienta.");
                }
                else
                {
                    GRD_Executions.DataSource = results;
                    GRD_Executions.DataBind();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
                }
                
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_ProductLoads_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductLoad productLoad = (ProductLoad)e.Row.DataItem;

            HyperLink HPL_ErrorFile = (HyperLink)e.Row.FindControl("HPL_ErrorFile");
            Label LBL_RequestDate = (Label)e.Row.FindControl("LBL_RequestDate");
            Label LBL_RequestUser = (Label)e.Row.FindControl("LBL_RequestUser");
            Label LBL_RequestStatus = (Label)e.Row.FindControl("LBL_RequestStatus");
            HyperLink HPL_FileName = (HyperLink)e.Row.FindControl("HPL_FileName");
            Label LBL_NumberOfProductsOnFile = (Label)e.Row.FindControl("LBL_NumberOfProductsOnFile");
            Label LBL_NumberOfErrorsOnFile = (Label)e.Row.FindControl("LBL_NumberOfErrorsOnFile");
            Label LBL_ProductLoadType = (Label)e.Row.FindControl("LBL_ProductLoadType");
            Label LBL_ProviderName = (Label)e.Row.FindControl("LBL_ProviderName");


            LBL_ProductLoadType.Text = productLoad.ProductLoadType == Constants.ProductLoadTypes.ResetAndReplace ? "RESET&REPLACE" : "REPLACE";

            if (productLoad.NumberOfErrorsOnFile != null)
            {
                LBL_NumberOfErrorsOnFile.Text = productLoad.NumberOfErrorsOnFile + " producto/s erroneos";
            }

            if (productLoad.NumberOfProductsOnFile != null)
            {
                LBL_NumberOfProductsOnFile.Text = productLoad.NumberOfProductsOnFile + " producto/s procesados";
            }

            LBL_RequestDate.Text = productLoad.RequestDate.ToString("dd/MM/yyyy HH:mm:ss");
            HPL_FileName.Text = productLoad.FileName;
            //if (productLoad.FileName == "products_CF_1_29_10122020073108.xml")
            //{
            //    string a = "";
            //}


                if (productLoad.ErrorFileName != string.Empty)
            {
                HPL_ErrorFile.Text = productLoad.ErrorFileName;
                HPL_ErrorFile.NavigateUrl = Configuration.GetValue("errorUrl") + productLoad.ErrorFileName;
            }


            if (productLoad.ProviderID.HasValue)
            {
                Provider provider = new ProviderBLL().Get(productLoad.ProviderID.Value);

                if (provider != null)
                {
                    LBL_ProviderName.Text = provider.Name;
                }
            }

            User user = new UserBLL().GetUser(productLoad.UserID);

            if (user != null)
            {
                LBL_RequestUser.Text = user.Email;
            }

            int State = productLoad.Status;
            if ((productLoad.Status == Constants.ProductLoadStatus.PROCESSING))
            {
                ExecutionBLL bll = new ExecutionBLL();
                List<Execution> results = bll.ListByProductLoad(_activeUser.Seller.Id, productLoad.ID);
                if ( (results.Count > 0) &&
                    (results.Where(o => o.State == Constants.ExecutionStates.RESPONSEPROCESSED).ToList().Count() == results.Count))
                        State = Constants.ProductLoadStatus.PROCESSED;
            }
            switch (State)
            {
                case Constants.ProductLoadStatus.ERROR:
                    {
                        LBL_RequestStatus.Text = "ERROR";

                        HPL_FileName.NavigateUrl = Configuration.GetValue("processedUrl") + productLoad.FileName;
                        LBL_NumberOfErrorsOnFile.Text = productLoad.ErrorMessage;
                        LBL_NumberOfErrorsOnFile.CssClass = "label label-important";
                        HPL_ErrorFile.Visible = false;

                        break;
                    }
                case Constants.ProductLoadStatus.PENDING:
                    {
                        LBL_RequestStatus.Text = "PENDIENTE";
                        HPL_FileName.NavigateUrl = Configuration.GetValue("pendingUrl") + productLoad.FileName;
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSED:
                    {
                        LBL_RequestStatus.Text = "PROCESADO";
                        HPL_FileName.NavigateUrl = Configuration.GetValue("processedUrl") + productLoad.FileName;
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSEDWITHERRORS:
                    {
                        LBL_RequestStatus.Text = "PROCESADO CON ERRORES";
                        HPL_FileName.NavigateUrl = Configuration.GetValue("processedUrl") + productLoad.FileName;
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSING:
                    {
                        LBL_RequestStatus.Text = "PROCESANDO...";
                        HPL_FileName.NavigateUrl = Configuration.GetValue("processedUrl") + productLoad.FileName;
                        break;
                    }
            }
        }
    }

    protected void GRD_Executions_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Execution execution = (Execution)e.Row.DataItem;

            Label LBL_RequestDate = (Label)e.Row.FindControl("LBL_RequestDate");
            Label LBL_DestinationName = (Label)e.Row.FindControl("LBL_DestinationName");
            Label LBL_State = (Label)e.Row.FindControl("LBL_State");
            Label LBL_FileName = (Label)e.Row.FindControl("LBL_FileName");
            
            

            Destination destination  = new DestinationBLL().Get(execution.DestinationID);
            LBL_DestinationName.Text = destination.Name;

            LBL_RequestDate.Text = execution.RequestDate.Value.ToShortDateString() + " " + execution.RequestDate.Value.ToShortTimeString();

            switch (execution.RequestType)
            {
                case Constants.ExecutionTypes.PRODUCT:
                    {
                        LBL_FileName.Text = "PRODUCTOS";
                        break;
                    }
                case Constants.ExecutionTypes.IMAGE:
                    {
                        LBL_FileName.Text = "IMAGENES";
                        break;
                    }
                case Constants.ExecutionTypes.INVENTORY:
                    {
                        LBL_FileName.Text = "INVENTARIO";
                        break;
                    }
                case Constants.ExecutionTypes.PRICE:
                    {
                        LBL_FileName.Text = "PRECIO";
                        break;
                    }
            }

            LBL_FileName.ToolTip = execution.FileName;

            string executionStatus = string.Empty;
            string cssClass = string.Empty;
            string explanation = string.Empty;

            GetExecutionStatusExplanation(execution, out executionStatus, out explanation, out cssClass);

            LBL_State.Text = executionStatus;
            LBL_State.CssClass = cssClass;
            LBL_State.ToolTip = explanation;

        }
    }


    private void GetExecutionStatusExplanation(Execution execution, out string status, out string explanation, out string cssClass)
    {
        switch (execution.State)
        {
            case Constants.ExecutionStates.PENDING:
                {
                    status = "Feed no enviado";
                    explanation = "El feed aun no ha sido recogido por Amazon";
                    cssClass = "label label-important";
                    break;
                }
            case Constants.ExecutionStates.PROCESSING:
                {
                    status = "Feed procesando";
                    explanation = "El feed esta siendo procesado por Amazon";
                    cssClass = "label label-important";
                    break;
                }
            case Constants.ExecutionStates.PROCESSED:
                {
                    status = "Feed procesado";
                    explanation = "El feed ha sido procesado por Amazon. Esperando respuesta...";
                    cssClass = "label label-important";
                    break;
                }
            case Constants.ExecutionStates.ERROR:
                {
                    status = "Feed ERROR";
                    explanation = "Ha ocurrido un error";
                    cssClass = "label label-danger";
                    break;
                }
            case Constants.ExecutionStates.RESPONSEPROCESSED:
                {
                    status = "Respuesta Amazon procesada. Fin procesamiento";
                    explanation = "La respuesta de Amazon se ha procesado a las " + execution.ResponseDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    cssClass = "label label-success";
                    break;
                }
            default:
                {
                    status = string.Empty;
                    explanation = string.Empty;
                    cssClass = string.Empty;
                    break;                }
        }
    }


    protected void GRD_Executions_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        int executionID = int.Parse(e.CommandArgument.ToString());

        ExecutionBLL executionBLL = new ExecutionBLL();

        Execution execution = executionBLL.Get(executionID);

        if (e.CommandName == "UpdateState")
        {
            

            try
            {
                

                if(execution != null)
                {
                    // Se comprueba si el fichero ya fue recogido por AMTU

                    if (File.Exists(_activeDestination.AMTUOutgoingPath + "\\" + execution.FileName))
                    {
                        // El fichero aun no se envio a Amazon
                        execution.State = Constants.ExecutionStates.PENDING;
                    }
                    else
                    { 
                        // Se obtiene el AmazonResponseID de la carpeta de enviados de AMTU
                        string[] sentFiles = Directory.GetFiles(_activeDestination.AMTUSentReportsPath);

                        foreach (string sentFile in sentFiles)
                        {
                            string fileName = sentFile.Substring(sentFile.LastIndexOf("\\") + 1);
                            
                            if (fileName.StartsWith(execution.FileName))
                            {
                                execution.State = Constants.ExecutionStates.PROCESSING;
                                execution.AmazonResponseId = fileName.Substring(execution.FileName.Length + 1);
                                break;
                            }
                        }

                        // Se comprueba si hay respuesta de AMTU
                        if(File.Exists(_activeDestination.AMTUProcessingReportsPath + "\\PROCESSING" + execution.AmazonResponseId + ".xml"))
                        {
                            execution.State = Constants.ExecutionStates.PROCESSED;
                            execution.ResponseDate = DateTime.Now;
                        }

                        executionBLL.Update(execution);
                        List();
                    }

                    

                    
                }
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
        else if (e.CommandName == "AnalizeResponse")
        {
            try
            {
                string aux = string.Empty;
                if (execution != null)
                {
                    if (File.Exists(_activeDestination.AMTUProcessingReportsPath + "\\PROCESSING" + execution.AmazonResponseId + ".xml"))
                    {
                        XmlDocument doc = new XmlDocument();
                        doc.Load(_activeDestination.AMTUProcessingReportsPath + "\\PROCESSING" + execution.AmazonResponseId + ".xml");

                        
                        XmlNodeList messages = doc.GetElementsByTagName("Result");

                        string sku = string.Empty;
                        ExecutionItemBLL executionItemBLL = new ExecutionItemBLL();

                        foreach (XmlNode message in messages)
                        {
                            string responseText;
                            
                            int status = new AmazonResponsesBLL().GetResponse(message, out responseText, out sku);

                            if (status == 0)
                            {
                                
                                ExecutionItem executionItem = executionItemBLL.Get(sku, executionID);

                                if (executionItem != null)
                                {
                                    executionItem.ResponseText = responseText;
                                    executionItem.State = Constants.ExecutionItemStates.ERROR;

                                    executionItemBLL.Update(executionItem);
                                }
                            }
                        }

                        execution.State = Constants.ExecutionStates.RESPONSEPROCESSED;
                        executionBLL.Update(execution);

                        // Se actualiza el estado de los productos
                        if (execution.RequestType == Constants.ExecutionTypes.PRODUCT)
                        {
                            List<ExecutionItem> items = executionItemBLL.List(execution.Id);

                            ProductBLL productBLL = new ProductBLL(_activeUser.Seller, _activeDestination);

                            foreach (ExecutionItem item in items)
                            {
                                Product product = productBLL.Get(item.Sku);

                                if (product != null)
                                {
                                    if (item.State == Constants.ExecutionItemStates.ERROR)
                                    {
                                        product.State = Constants.ProductStates.INACTIVE;
                                    }
                                    else
                                    {
                                        product.State = Constants.ProductStates.ACTIVE;
                                    }
                                }

                                productBLL.UpdateState(product.Sku, product.State);
                            }
                        }

                        List();
                        Notificador.Mostrar("El procesado de la respuesta ha finalizado correctamente");
                        
                    }
                }

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }


        }
        else if (e.CommandName == "ViewDetail")
        {
            Response.Redirect("ViewExecution.aspx?id=" + executionID, true);
        }
    }

    public override void VerifyRenderingInServerForm(Control control) { }

    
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

    /// <summary>
    /// Desmonta una cadena de texto con formato dd/mm/yyyy - dd/mm/yyyy para obetner dos objetos datetime que definen un rango
    /// </summary>
    /// <param name="dateRange"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    private void GetSelectedDateRange(string periodo, out DateTime? fechaInicio, out DateTime? fechaFin)
    {
        try
        {
            if (periodo.Trim() == string.Empty)
            {
                fechaInicio = null;
                fechaFin = null;
            }
            else
            {
                if (periodo.IndexOf('-') != -1)
                {
                    // Rango con dos fechas    
                    fechaInicio = DateTime.Parse(TXT_Periodo.Text.Substring(0, TXT_Periodo.Text.IndexOf('-')));
                    fechaFin = DateTime.Parse(TXT_Periodo.Text.Substring(TXT_Periodo.Text.IndexOf('-') + 2)).AddDays(1);
                }
                else
                {
                    // Solo fecha de inicio
                    fechaInicio = DateTime.Parse(periodo);
                    fechaFin = fechaInicio.Value.AddDays(1);
                }
            }
        }
        catch (Exception ex)
        {
            fechaInicio = null;
            fechaFin = null;
        }
    }

    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {
            DateTime? startDate;
            DateTime? endDate;

            GetSelectedDateRange(TXT_Periodo.Text, out startDate, out endDate);

            List();

            //Buscar(startDate, endDate, DDL_FiltroEstado.SelectedValue, string.Empty);

            //ProductBLL bll = new ProductBLL(_activeUser.Seller, _activeDestination);

            //if (DDL_FiltroEstado.SelectedValue == "-1")
            //{
            //    CargarListado(0);
            //    return;
            //}

            //List<Product> resultados = bll.ListAll(int.Parse(DDL_FiltroEstado.SelectedValue));


            //if (resultados == null || resultados.Count == 0)
            //{
            //    Notificador.Mostrar("No existe ningún Libro para el filtro seleccionado");
            //}
            //else
            //{
            //    GRD_Libros.DataSource = resultados;
            //    GRD_Libros.DataBind();

            //    MakeAccessible(GRD_Libros);
            //    ActivarCheckBoxSeleccionarFilas(GRD_Libros);

            //    ActualizarResumenTotales(resultados);
            //}
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
}
