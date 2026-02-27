using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;

public partial class ImportProducts : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            ConfigurarFormulario();
        }
    }

    private void ConfigurarFormulario()
    {
        HDN_SellerId.Value = ((User)Session["ActiveUser"]).Seller.Id.ToString();
        HDN_DestinationId.Value = ((Destination)Session["ActiveDestination"]).Id.ToString();
    }

    protected void BTN_Guardar_Click(object sender, EventArgs e)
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