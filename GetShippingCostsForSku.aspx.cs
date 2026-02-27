using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Collections;

public partial class GetShippingCostsForSku : System.Web.UI.Page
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

    protected void LNK_GetShippingCosts_Click(object sender, EventArgs e)
    {
        try
        {
            ProductBLL productBLL = new ProductBLL(_activeUser.Seller, _activeDestination);

            Product product = productBLL.Get(TXT_Sku.Text);

            if (product != null)
            {
                decimal shippingCosts = ShippingCostsBLL.GetShippingCosts(product, _activeUser.Seller, _activeDestination);


                Notificador.Mostrar(string.Format("Peso: {0} | Costes de Envio: {1}", product.Detail.Weight == null ? "No disponible" : product.Detail.Weight.Value.ToString(), shippingCosts.ToString()));

            }
            else
            {
                Notificador.Mostrar("El producto con SKU '" + TXT_Sku.Text + "' no existe en su catalogo de productos");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.ToString());
        }
    }

}