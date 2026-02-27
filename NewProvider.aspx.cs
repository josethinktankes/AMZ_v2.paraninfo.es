using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;


public partial class NewProvider : System.Web.UI.Page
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
        HPL_Cancel.NavigateUrl = "ListProviders.aspx";
        RBL_Blocked.SelectedValue = "1";
    }

    protected void LNK_SaveProvider_Click(object sender, EventArgs e)
    {
        try
        {
            ProviderBLL bll = new ProviderBLL();

            Provider existingProvider = bll.Get(TXT_ProviderName.Text, _activeUser.Seller.Id);

            if (existingProvider != null)
            {
                Notificador.Mostrar(string.Format("Ya existe el proveedor <{0}> para el vendedor <{1}>", existingProvider.Name, _activeUser.Seller.Name));
                return;
            }
            
            Provider provider = new Provider();

            provider.Name = TXT_ProviderName.Text;
            provider.Cif = TXT_ProviderCIF.Text;
            provider.SellerId = _activeUser.Seller.Id;
            provider.UserId = null;
            provider.IsDeposit = CHK_IsDeposit.Checked ? 1 : 0;
            provider.FulfillmentLatency = int.Parse(TXT_FullfilmentLatency.Text);


            if (TXT_DefaultLowPriceLimitPercent.Text != string.Empty)
            {
                provider.DefaultLowPriceLimitPercent = decimal.Parse(TXT_DefaultLowPriceLimitPercent.Text);
            }

            if (TXT_DefaultQuantity.Text != string.Empty)
            {
                provider.DefaultQuantity = int.Parse(TXT_DefaultQuantity.Text);
            }

            if (TXT_MinimumQuantity.Text != string.Empty)
            {
                provider.MinimumQuantity = int.Parse(TXT_MinimumQuantity.Text);
            }

            if (TXT_MinimumPrice.Text != string.Empty)
            {
                provider.MinimumPrice = decimal.Parse(TXT_MinimumPrice.Text);
            }

            if (!string.IsNullOrEmpty(RBL_ProductLoadType.SelectedValue))
            {
                provider.ProductLoadType = int.Parse(RBL_ProductLoadType.SelectedValue);
            }
            else
            {
                provider.ProductLoadType = 0;
            }

            provider.Blocked = int.Parse(RBL_Blocked.SelectedValue) == 1 ? false : true;

            if (TXT_Commission.Text != string.Empty)
            {
                decimal commission;

                if (decimal.TryParse(TXT_Commission.Text, out commission))
                {
                    provider.Commission = commission;
                }
                else
                {
                    Notificador.Mostrar("El valor de la comision debe ser numérico y admite decimales utilizando la ',' como separador decimal. P.ej: 31,50");
                    return;
                }
            }
            else
            {
                provider.Commission = null;
            }

            bll.New(provider);

            Notificador.Mostrar("El nuevo proveedor se ha cargado correctamente");

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    
}