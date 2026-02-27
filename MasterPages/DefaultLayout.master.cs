using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;

public partial class MasterPages_DefaultLayout : System.Web.UI.MasterPage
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
            if (_activeUser != null)
            {
                User usuario = (User)Session["ActiveUser"];
                LIT_Usuario.Text = usuario.Email;

                LBL_SellerName.Text = usuario.Seller.Name;
                LoadDestinations();

                if (_activeDestination.Blocked || usuario.Seller.Blocked)
                {
                    LBL_DestinationBlocked.Text = "Bloqueado";
                    LBL_DestinationBlocked.CssClass = "label label-important";

                    LBL_DestinationBlocked.ToolTip = usuario.Seller.Blocked ? "Vendedor bloqueado" : "Mercado bloqueado";
                }
                else
                {
                    LBL_DestinationBlocked.Text = "Activo";
                    LBL_DestinationBlocked.CssClass = "label label-success";
                }

                if (Session["ActiveExchangeRatio"] != null)
                {
                    LBL_ExchangeRatio.Text = "1 " + _activeUser.Seller.Currency + " = " + Session["ActiveExchangeRatio"].ToString() + " " + _activeDestination.Currency;
                    LBL_ExchangeRatio.CssClass = "label label-info";
                }

                LoadUserSellers();
            }
            else
            {
                divbarrasuperior.Visible = false;
            }

            
        }
    }

    private void LoadDestinations()
    {
        try
        {
            DestinationBLL bll = new DestinationBLL();

            List<Destination> destinations = bll.List(_activeUser.Seller.Id);

            DDL_Destinations.DataValueField = "Id";
            DDL_Destinations.DataTextField = "Name";

            DDL_Destinations.DataSource = destinations;
            DDL_Destinations.DataBind();

            DDL_Destinations.SelectedValue = _activeDestination.Id.ToString();
        }
        catch (Exception ex)
        { 
            
        }
    }

    protected void DDL_Destinations_SelectedIndexChanged(object sender, EventArgs e)
    {
        DestinationBLL destinationBLL = new DestinationBLL();

        Destination activeDestination = destinationBLL.Get(int.Parse(DDL_Destinations.SelectedValue));

        if (activeDestination != null)
        {

            //decimal updatedExchangeRatio = AmazonRepricingClasses.Utils.Currency.GetCurrencyExchangeRatio(_activeUser.Seller.Currency, activeDestination.Currency);

            //if ((updatedExchangeRatio <= (activeDestination.ExchangeRatio + decimal.Parse("0,20"))) && (updatedExchangeRatio >= (activeDestination.ExchangeRatio - decimal.Parse("0,20"))))
            //{
            //    activeDestination.ExchangeRatio = updatedExchangeRatio;
            //    destinationBLL.Update(activeDestination);
            //}
            //else
            //{
            //    updatedExchangeRatio = activeDestination.ExchangeRatio.Value;
            //}
            //Session.Add("ActiveDestination", activeDestination);
            //Session.Add("ActiveExchangeRatio", updatedExchangeRatio);

            Session.Add("ActiveDestination", activeDestination);
            Session.Add("ActiveExchangeRatio", activeDestination.ExchangeRatio.Value);


            Response.Redirect("ListProducts.aspx");
        }
        else
        {
            
        }
    }


    protected void RPT_Sellers_OnItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            Seller selectedSeller = (Seller)e.Item.DataItem;

            LinkButton LNK_ChangeSeller = (LinkButton)e.Item.FindControl("LNK_ChangeSeller");

            LNK_ChangeSeller.CommandArgument = selectedSeller.Id.ToString();
            LNK_ChangeSeller.Text = selectedSeller.Name;
        }
    }


    private void LoadUserSellers()
    {
        // Se obtienen las cuenta de vendedor habilitadas para el usuario
        List<Seller> userSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id);

        RPT_Sellers.DataSource = userSellers;
        RPT_Sellers.DataBind();
    }

    protected void RPT_Sellers_OnItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int sellerID = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "ChangeSeller") // check command is cmd_delete
        {
            try
            {
                Seller selectedSeller = new SellerBLL().GetSeller(sellerID);

                if (selectedSeller != null)
                {
                    this._activeUser.Seller = selectedSeller;
                    Session.Add("ActiveUser", this._activeUser);
                    Session.Add("UserRoles", 0);

                    this.Page.Response.Redirect("ListDestinations.aspx", true);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
