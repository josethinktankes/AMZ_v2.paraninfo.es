using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;

public partial class LimitPriceReachedProducts : System.Web.UI.Page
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
            AnalizeActiveProducts();
        }
    }

    private void AnalizeActiveProducts()
    {
        try
        {
            ProductBLL productBLL = new ProductBLL(_activeUser.Seller, _activeDestination);

            List<Product> products = productBLL.ListAll(Constants.ProductStates.ACTIVE);

            List<Product> productsReachedLimitPrice = new List<Product>();

            if (products != null && products.Count > 0)
            {
                foreach (Product product in products)
                {
                    // Reached limit price

                    decimal limitPrice;

                    limitPrice = ProductBLL.CalculateLowPriceLimit(product.Detail.Price.Value, product.Detail.Tax.Value, product.Detail.LowPriceLimitPercent.Value, _activeDestination.ShippingPrice.Value, decimal.Parse(Session["ActiveExchangeRatio"].ToString()), _activeDestination);

                    if (product.StandardPrice != null)
                    {

                        if (product.StandardPrice == limitPrice || (product.StandardPrice.Value - limitPrice) < _activeDestination.RepricingStretch.Value)
                        {
                            productsReachedLimitPrice.Add(product);
                            continue;
                        }
                    }
                }
                RPT_ReachedLimitPrice.DataSource = productsReachedLimitPrice;
                RPT_ReachedLimitPrice.DataBind();
            }
            LBL_ReachedLimitPriceCount.Text = string.Format("( {0} productos )", productsReachedLimitPrice.Count);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void RPT_LimitPriceReached_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Product product = (Product)e.Item.DataItem;
            try
            {


                Label LBL_Sku = (Label)e.Item.FindControl("LBL_Sku");
                Label LBL_Name = (Label)e.Item.FindControl("LBL_Name");
                Label LBL_StandardPrice = (Label)e.Item.FindControl("LBL_StandardPrice");
                Label LBL_LowestPrice = (Label)e.Item.FindControl("LBL_LowestPrice");

                LBL_Sku.Text = product.Sku;
                LBL_Name.Text = product.Detail.Name;

                if (product.StandardPrice != null)
                {
                    LBL_StandardPrice.Text = product.StandardPrice.Value.ToString() + " " + _activeDestination.Currency;
                }

                if (product.LowPrice != null)
                {
                    LBL_LowestPrice.Text = product.LowPrice.Value.ToString() + " " + _activeDestination.Currency;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}