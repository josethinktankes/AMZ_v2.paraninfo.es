using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;

public partial class TestProductProviderSelection : System.Web.UI.Page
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
        List<ProductProvider> productProviders = new List<ProductProvider>();


        //ProductProvider productProvider1 = new ProductProvider();

        //productProvider1.Sku = "9788480761642";
        //productProvider1.ProviderId = 29;
        //productProvider1.Provider = "DISTRIFER";
        //productProvider1.LowPriceLimitPercent = 30;
        //productProvider1.Quantity = 1;
        //productProvider1.Price = (decimal)11.44;
        //productProviders.Add(productProvider1);

        //ProductProvider productProvider2 = new ProductProvider();

        //productProvider2.Sku = "9788480761642";
        //productProvider2.ProviderId = 32;
        //productProvider2.Provider = "AMAZON";
        //productProvider2.LowPriceLimitPercent = 30;
        //productProvider2.Quantity = 1;
        //productProvider2.Price = (decimal)10.85;
        //productProviders.Add(productProvider2);

        ////ProductProvider productProvider3 = new ProductProvider();

        ////productProvider3.Sku = "9788498014006";
        ////productProvider3.ProviderId = 39;
        ////productProvider3.Provider = "DEPOSITO LOGISTA";
        ////productProvider3.LowPriceLimitPercent = 40;
        ////productProvider3.Quantity = 7;
        ////productProvider3.Price = (decimal)9.52;
        ////productProviders.Add(productProvider3);

        //ProductProvider productProvider4 = new ProductProvider();

        //productProvider4.Sku = "9788480761642";
        //productProvider4.ProviderId = 45;
        //productProvider4.Provider = "UNYBAN";
        //productProvider4.LowPriceLimitPercent = 30;
        //productProvider4.Quantity = 0;
        //productProvider4.Price = (decimal)11.44;
        //productProviders.Add(productProvider4);


        



        productProviders = new ProductProviderBLL().ListBySku(_activeUser.Seller.Id, TXT_SKU.Text);
        GRD_Proveedores.DataSource = productProviders;
        GRD_Proveedores.DataBind();

        ProductProvider bestProductProvider = new ProductProviderBLL().GetBestProviderForProduct(productProviders);

        LBL_SelectedProvider.Text = bestProductProvider.Provider;
    }

    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductProvider provider = (ProductProvider)e.Row.DataItem;

            try
            {

                Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                //Label LBL_SellerID = (Label)e.Row.FindControl("LBL_SellerID");
                //Label LBL_ProviderID = (Label)e.Row.FindControl("LBL_ProviderID");
                Label LBL_LowPriceLlimitPercet = (Label)e.Row.FindControl("LBL_LowPriceLlimitPercet");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                //Label LBL_CreationDate = (Label)e.Row.FindControl("LBL_CreationDate");
                Label LBL_LastModifcationDate = (Label)e.Row.FindControl("LBL_LastModifcationDate");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_Price = (Label)e.Row.FindControl("LBL_Price");
                Label LBL_Tax = (Label)e.Row.FindControl("LBL_Tax");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");




                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                LBL_Sku.Text = provider.Sku;
                //LBL_SellerID.Text = provider.SellerId.ToString();
                //LBL_ProviderID.Text = provider.ProviderId.ToString();
                LBL_LowPriceLlimitPercet.Text = provider.LowPriceLimitPercent.ToString();
                LBL_Quantity.Text = provider.Quantity.ToString();
                //LBL_CreationDate.Text = provider.CreationDate.ToString();
                LBL_LastModifcationDate.Text = provider.LastModificationDate.ToString();
                LBL_Provider.Text = provider.Provider;
                LBL_Price.Text = provider.Price.ToString();
                LBL_Tax.Text = provider.Tax.ToString();
                LBL_Weight.Text = provider.Weight.ToString();
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }
}