using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using WS_AMZ = AMZNotificationServiceReference;
using System.ServiceModel;


public partial class NotifyProductToExternalSystem : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Initialize();
        }
    }

    protected void Initialize()
    {
        HPL_Cancel.NavigateUrl = "ListDestinations.aspx";
    }

    protected void LNK_NotifyProduct_Click(object sender, EventArgs e)
    {
        // Se comprueba si el producto existe en el sistema
        ProductDetail product = new ProductDetailBLL().Get(_activeUser.Seller.Id, TXT_SKU.Text.Trim());

        if (product == null)
        {
            Notificador.Mostrar(string.Format("El producto con SKU {0} no se encuentra en el catalogo del vendedor y por tanto no se ha notificado al sistema externo (Navision).", TXT_SKU.Text));
            return;
        }

        AMZNotificationServiceReference.AMZNotificationServiceClient proxy = new AMZNotificationServiceReference.AMZNotificationServiceClient();


        // Se crea la notificacion a traves del webservice WS_AMZ
        WS_AMZ.Notification newNotification = new WS_AMZ.Notification();

        newNotification.Sku = TXT_SKU.Text.Trim();

        try
        {
            // Se inserta la notificacion
            proxy.NewNotification(newNotification);

            Notificador.Mostrar(string.Format("El producto con SKU {0} se ha notificado correctamente al sistema externo (Navision).", TXT_SKU.Text));
        }
        catch (FaultException<WS_AMZ.InvalidOperationFault> iex)
        {
            Notificador.Mostrar(string.Format("Ha ocurrido un error al notificar el producto: {0}.", iex.Message));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(string.Format("Ha ocurrido un error de comunicacion al notificar el producto: {0}.", ex.Message));
        }
    }
    
}