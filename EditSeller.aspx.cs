using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;


public partial class EditSeller : System.Web.UI.Page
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
            if (Request["Id"] != null)
            {
                SellerBLL sellerBll = new SellerBLL();
                Seller seller = sellerBll.GetSeller(int.Parse(Request["Id"]));
                _activeUser.Seller = seller;
            }
            LoadSeller(_activeUser.Seller);
        }
    }

    protected void Initialize()
    {
        HPL_Cancel.NavigateUrl = "ListDestinations.aspx";
    }

    private void LoadSeller(Seller seller)
    {
        LBL_PackageWeightUnit.Text = "kg";
        HDN_Id.Value = seller.Id.ToString();

        TXT_SellerName.Text = seller.Name;
        TXT_SellerCurrency.Text = seller.Currency;
        CHK_IsOrderSubscriber.Checked = seller.IsOrdersSubscriber;
        CHK_NotifyOrdersToExternalSystem.Checked = seller.NotifyOrdersToExternalSystem;
        CHK_NotifyProductsToExternalSystem.Checked = seller.NotifyProductsToExternalSystem;
        CHK_NotifyOrderTrackingToAmazon.Checked = seller.NotifyOrderTrackingToAmazon;

        if (seller.PackageWeight!= null)
        {
            TXT_PackageWeight.Text = seller.PackageWeight.Value.ToString();
        }

        if (seller.Blocked)
        {
            LBL_Blocked.CssClass = "label label-important";
            LBL_Blocked.Text = "BLOQUEADO";

            LNK_Blocking.Text = "Activar vendedor";
            LNK_Blocking.CssClass = "btn btn-success";
        }
        else
        {
            LBL_Blocked.CssClass = "label label-success";
            LBL_Blocked.Text = "ACTIVO";

            LNK_Blocking.Text = "Bloquear vendedor";
            LNK_Blocking.CssClass = "btn btn-important";
        }
        if (seller.RefreshToken_sp_api != null)
        {
            TXT_Token.Text = seller.RefreshToken_sp_api;
        }
        if (seller.ClienId_sp_api != null)
        {
            TXT_ClientId.Text = seller.ClienId_sp_api;
        }
        if (seller.ClientSecret_sp_api != null)
        {
            TXT_ClientSecret.Text = seller.ClientSecret_sp_api;
        }
        if (seller.AccessKey_sp_api != null)
        {
            TXT_AccessKey.Text = seller.AccessKey_sp_api;
        }
        if (seller.SecretKey_sp_api != null)
        {
            TXT_SecretKey.Text = seller.SecretKey_sp_api;
        }
        if (seller.RoleArn_sp_api != null)
        {
            TXT_Role.Text = seller.RoleArn_sp_api;
        }
        if (seller.StoppedHowTo != null)
        {
            CargarStoppedHowTo(seller.StoppedHowTo);
        }

    }

    protected static void SeleccionarOpcionEnDesplegable(ref DropDownList ddList, string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            ListItem item;
            item = ddList.Items.FindByValue(id.ToString());
            if (item != null)
            {
                item.Selected = true;
            }
        }
    }

    private void CargarStoppedHowTo(string selectedValue = null)
    {
        try
        {
            SortedList<string, string> listaStoppedOptions = new SortedList<string, string>();
            listaStoppedOptions.Add(Constants.StoppedHowTo.StoppedHowToNADA, "No hacer nada");
            listaStoppedOptions.Add(Constants.StoppedHowTo.StoppedHowToNOTIFACION, "Enviar Notificaciones");
            listaStoppedOptions.Add(Constants.StoppedHowTo.StoppedHowToNOTIFACIONDETENCION, "Enviar Notificaciones y detener proveedor");
            DDL_StoppedHowTo.Items.Clear();

            if (listaStoppedOptions != null && listaStoppedOptions.Count > 0)
            {
                DDL_StoppedHowTo.DataTextField = "Value";
                DDL_StoppedHowTo.DataValueField = "Key";

                DDL_StoppedHowTo.DataSource = listaStoppedOptions;
                DDL_StoppedHowTo.DataBind();
            }
            SeleccionarOpcionEnDesplegable(ref DDL_StoppedHowTo, selectedValue);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }

    protected void LNK_SaveSeller_Click(object sender, EventArgs e)
    {
        try
        {
            SellerBLL bll = new SellerBLL();
            Seller seller = bll.GetSeller(int.Parse(HDN_Id.Value));

            if (seller != null)
            {

                seller.Name = TXT_SellerName.Text;
                seller.Currency = TXT_SellerCurrency.Text;
                seller.IsOrdersSubscriber = CHK_IsOrderSubscriber.Checked;



                if (seller.IsOrdersSubscriber)
                {
                    seller.NotifyOrdersToExternalSystem = CHK_NotifyOrdersToExternalSystem.Checked;
                }
                else
                {
                    // Solo se pueden notificar pedidos si estos son descargados de Amazon por lo que depende del flag IsOrderSubscriber
                    seller.NotifyOrdersToExternalSystem = false;
                }

                seller.NotifyProductsToExternalSystem = CHK_NotifyProductsToExternalSystem.Checked;

                seller.NotifyOrderTrackingToAmazon = CHK_NotifyOrderTrackingToAmazon.Checked;

                seller.PackageWeight = decimal.Parse(TXT_PackageWeight.Text);

                if(!string.IsNullOrEmpty(TXT_Token.Text))
                    seller.RefreshToken_sp_api = TXT_Token.Text;
                if (!string.IsNullOrEmpty(TXT_ClientId.Text))
                    seller.ClienId_sp_api = TXT_ClientId.Text;
                if (!string.IsNullOrEmpty(TXT_ClientSecret.Text))
                    seller.ClientSecret_sp_api = TXT_ClientSecret.Text;
                if (!string.IsNullOrEmpty(TXT_AccessKey.Text))
                    seller.AccessKey_sp_api = TXT_AccessKey.Text;
                if (!string.IsNullOrEmpty(TXT_SecretKey.Text))
                    seller.SecretKey_sp_api = TXT_SecretKey.Text;
                if (!string.IsNullOrEmpty(TXT_Role.Text))
                    seller.RoleArn_sp_api = TXT_Role.Text;
                if (!string.IsNullOrEmpty(DDL_StoppedHowTo.SelectedValue))
                    seller.StoppedHowTo = DDL_StoppedHowTo.SelectedValue;

                bll.Update(seller);

                // Se actualiza la informacion en sesion del vendedor
                _activeUser.Seller = seller;

                Notificador.Mostrar("La configuracion se ha modificado correctamente");
            }
            else
            { 
                Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Vendedor con ID=" + _activeUser.Seller.Id);
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void LNK_Blocking_Click(object sender, EventArgs e)
    {
        try
        {
            SellerBLL bll = new SellerBLL();
            Seller seller = bll.GetSeller(int.Parse(HDN_Id.Value));

            if (seller != null)
            {
                // Se bloquea el vendedor
                seller.Blocked = !seller.Blocked;

                bll.Update(seller);

                // Se actualiza la informacion en sesion del vendedor
                _activeUser.Seller = seller;

                // Se actualiza la informacion en pantalla;
                LoadSeller(seller);

                Notificador.Mostrar("La configuracion se ha modificado correctamente");
            }
            else
            {
                Notificador.Mostrar("Ha ocurrido un error al bloquear/desbloquear la entidad Vendedor con ID=" + _activeUser.Seller.Id);
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    
}