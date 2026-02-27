using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;

public partial class MasterPages_DestinationsLayout : System.Web.UI.MasterPage
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (_activeUser != null)
                {
                    LIT_Usuario.Text = _activeUser.Email;
                    LBL_SellerName.Text = _activeUser.Seller.Name;

                    LoadUserSellers();
                }
            }
        }
        catch (Exception es) { }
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
