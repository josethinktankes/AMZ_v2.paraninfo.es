using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;

public partial class TestGetProductCategories : System.Web.UI.Page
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
            
        }
    }


    protected void LNK_ChooseProvider_Click(object sender, EventArgs e)
    {
        InitializeTest();
    }


    private void InitializeTest()
    {
        string categories = new ProductBLL(_activeUser.Seller, _activeDestination).GetProductCategoriesForSKU(TXT_SKU.Text.Trim());

        if (string.IsNullOrEmpty(categories))
        {
            Notificador.Mostrar("No se ha obtenido ninguna informacion de categorias del producto <" + TXT_SKU.Text + ">");
        }
        else
        {
            Notificador.Mostrar(categories);
        }
    }
}