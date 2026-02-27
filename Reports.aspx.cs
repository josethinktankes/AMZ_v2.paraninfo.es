using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Xml;
using System.Configuration;
using Newtonsoft.Json;

public partial class Reports : System.Web.UI.Page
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
            ListRequests();
        }
    }

    protected void LNK_RefreshPage_Click(object sender, EventArgs e)
    {
        ListRequests();
    }

    private void ListRequests()
    {
        ReportRequestBLL bll = new ReportRequestBLL();

        List<ReportRequest> requests = bll.List(_activeUser.Seller.Id, null);

        if (requests != null && requests.Count > 0)
        {
            GRD_ReportRequest.DataSource = requests;
            GRD_ReportRequest.DataBind();
        }
        else
        {
            GRD_ReportRequest.DataSource = null;
            GRD_ReportRequest.DataBind();
        }

    }

    protected void LNK_GetFullProductReport_Click(object sender, EventArgs e)
    {
        try
        {
            // Se crea la solicitud de informe

            ReportRequest reportRequest = new ReportRequest();

            reportRequest.RequestDate = DateTime.Now;
            reportRequest.SellerID = _activeUser.Seller.Id;
            reportRequest.DestinationID = _activeDestination.Id;
            reportRequest.UserID = _activeUser.Id;
            reportRequest.ReportType = 0; // FullProductsReport

            new ReportRequestBLL().New(reportRequest);
            //se lanza el proceso de informes
            try
            {
                CallReportWatcher();
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
                throw ex;
            }
            Notificador.Mostrar("Se ha registrado correctamente la solicitud de informe. Podra descargarlo desde el listado de solicitudes de la parte inferior una vez haya finalizado su generación.");

            // Se recargan las solicitudes
            ListRequests();

            //HttpContext context = HttpContext.Current;
            //context.Response.Clear();
            

            //ReportBuilderBLL reportBuilder = new ReportBuilderBLL();

            //Response.Write(reportBuilder.GetFullProductReport(_activeUser.Seller.Id, _activeDestination.Id));
            //context.Response.ContentType = "text/csv";
            //context.Response.AddHeader("Content-Disposition", "attachment; filename=FullProductReport" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + ".csv");
            //Response.End();

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }


    //protected void LNK_GetNonPublishedProductReport_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        HttpContext context = HttpContext.Current;
    //        context.Response.Clear();
    //        context.Response.ContentType = "text/csv";
    //        context.Response.AddHeader("Content-Disposition", "attachment; filename=FullNonPublishedProductReport" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + ".csv");

    //        ReportBuilderBLL reportBuilder = new ReportBuilderBLL();

    //        Response.Write(reportBuilder.GetNonPublishedReport(_activeUser.Seller, _activeDestination));
    //        Response.End();

            
    //    }
    //    catch (Exception ex)
    //    {
    //        Notificador.Mostrar(ex.Message);
    //    }
    //}


    protected void GRD_ReportRequest_RowDeleting(Object sender, GridViewDeleteEventArgs e)
    {
        e.Cancel = true;
    }

    protected void GRD_ReportRequest_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        int id = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "Delete")
        {
            try
            {
                new ReportRequestBLL().Delete(id, ConfigurationManager.AppSettings["ReportFilesPath"]);

                Notificador.Mostrar("La solicitud y su informe asociado se han eliminado correctamente");

                // Se recargan las solicitudes
                ListRequests();
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Ha ocurrido un error al eliminar la solicitud: " + ex.Message);
            }
        }
    }


    protected void GRD_ReportRequest_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ReportRequest reportRequest = (ReportRequest)e.Row.DataItem;

            Label LBL_RequestDate = (Label)e.Row.FindControl("LBL_RequestDate");
            Label LBL_ResponseDate = (Label)e.Row.FindControl("LBL_ResponseDate");
            Label LBL_RequestUser = (Label)e.Row.FindControl("LBL_RequestUser");
            Label LBL_RequestStatus = (Label)e.Row.FindControl("LBL_RequestStatus");
            HyperLink HPL_FileName = (HyperLink)e.Row.FindControl("HPL_FileName");
            Label LBL_RequestType = (Label)e.Row.FindControl("LBL_RequestType");


            LBL_RequestType.Text = reportRequest.ReportType == Constants.ReportTypes.FullProduct ? "FullProducts" : "---";


            LBL_RequestDate.Text = reportRequest.RequestDate.ToString("dd/MM/yyyy HH:mm:ss");
            HPL_FileName.Text = reportRequest.ReportFileName;

            User user = new UserBLL().GetUser(reportRequest.UserID);

            if (user != null)
            {
                LBL_RequestUser.Text = user.Email;
            }

            switch (reportRequest.Status)
            {
                case Constants.ReportRequestStatus.ERROR:
                    {
                        LBL_RequestStatus.Text = "ERROR";
                        LBL_RequestStatus.CssClass = "label label-danger";
                        LBL_RequestStatus.ToolTip = reportRequest.ErrorMessage;


                        if (reportRequest.ResponseDate.HasValue)
                        {
                            LBL_ResponseDate.Text = reportRequest.ResponseDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                            
                        }

                        break;
                    }
                case Constants.ProductLoadStatus.PENDING:
                    {
                        LBL_RequestStatus.Text = "PENDIENTE";
                        LBL_RequestStatus.CssClass = "label label-info";
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSED:
                    {
                        LBL_RequestStatus.Text = "PROCESADO";
                        LBL_RequestStatus.CssClass = "label label-success";

                        HPL_FileName.NavigateUrl = ConfigurationManager.AppSettings["ReportFilesUrl"] + reportRequest.ReportFileName;
                        
                        if (reportRequest.ResponseDate.HasValue)
                        {
                            LBL_ResponseDate.Text = reportRequest.ResponseDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        }
                        
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSEDWITHERRORS:
                    {
                        LBL_RequestStatus.Text = "PROCESADO CON ERRORES";
                        
                        HPL_FileName.NavigateUrl = ConfigurationManager.AppSettings["ReportFilesUrl"] + reportRequest.ReportFileName;
                        
                        if (reportRequest.ResponseDate.HasValue)
                        {
                            LBL_ResponseDate.Text = reportRequest.ResponseDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                        }
                        
                        break;
                    }
                case Constants.ProductLoadStatus.PROCESSING:
                    {
                        LBL_RequestStatus.Text = "PROCESANDO...";
                        LBL_RequestStatus.CssClass = "label label-warning";
                        break;
                    }
            }
        }
    }


    private void CallReportWatcher()
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            path = System.Configuration.ConfigurationManager.AppSettings["ReportWatcherProcess"],
            // Argumentos pasados al proceso
            args = string.Empty
        };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);
        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ReportWatcherProcess"], strInfo, "/api/Process");
    }

}