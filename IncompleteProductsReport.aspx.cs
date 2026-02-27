using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Xml;


public partial class IncompleteProductsReport : System.Web.UI.Page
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

    }

    protected void LNK_GetIncompleteProductReport_Click(object sender, EventArgs e)
    {
        try
        {
            HttpContext context = HttpContext.Current;
            context.Response.Clear();
            

            ReportBuilderBLL reportBuilder = new ReportBuilderBLL();

            Response.Write(reportBuilder.GetIncompleteProductsReport(_activeUser.Seller.Id));
            context.Response.ContentType = "text/csv";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=IncompleteProductsReport" + DateTime.Now.Day + DateTime.Now.Month + DateTime.Now.Year + ".csv");
            Response.End();

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

}