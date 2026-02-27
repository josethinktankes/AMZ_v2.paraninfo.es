using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;


public partial class NewServerTask : System.Web.UI.Page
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
        HPL_Cancel.NavigateUrl = "ListServerTasks.aspx";

        DDL_FeedTypes.Items.Clear();

        DDL_FeedTypes.Items.Add(new ListItem("PRECIO", Constants.ServerTaskTypes.PRICE.ToString()));
        DDL_FeedTypes.Items.Add(new ListItem("INVENTARIO", Constants.ServerTaskTypes.INVENTORY.ToString()));
        DDL_FeedTypes.SelectedIndex = 0;


        List<Destination> activeDestinations = new DestinationBLL().List(_activeUser.Seller.Id, false);

        DDL_Destinations.DataTextField = "Name";
        DDL_Destinations.DataValueField = "Id";

        DDL_Destinations.DataSource = activeDestinations;
        DDL_Destinations.DataBind();

        List<Provider> activeProviders = new ProviderBLL().List(_activeUser.Seller.Id);

        DDL_Providers.DataTextField = "Name";
        DDL_Providers.DataValueField = "Id";

        DDL_Providers.DataSource = activeProviders;
        DDL_Providers.DataBind();

    }

    protected void LNK_SaveServerTask_Click(object sender, EventArgs e)
    {
        try
        {
            ServerTask serverTask = new ServerTask();

            serverTask.SellerId = _activeUser.Seller.Id;
            serverTask.UserId = _activeUser.Id;
            serverTask.Status = Constants.ServerTaskStatus.PENDING;
            serverTask.RequestDate = DateTime.Now;


            string selectedProviders = string.Empty;

            foreach (ListItem item in DDL_Providers.Items)
            {
                if (item.Selected)
                {
                    selectedProviders += item.Value + "|";
                }
            }
            serverTask.Providers = selectedProviders.Substring(0, selectedProviders.Length -1);

            string selectedDestinations = string.Empty;

            foreach (ListItem item in DDL_Destinations.Items)
            {
                if (item.Selected)
                {
                    selectedDestinations += item.Value + "|";
                }
            }
            serverTask.Destinations = selectedDestinations.Substring(0, selectedDestinations.Length - 1);

            serverTask.ApplyStockFilter = int.Parse(RBL_Stock.SelectedValue);
            serverTask.TaskType = int.Parse(DDL_FeedTypes.SelectedValue);


            serverTask.Id = new ServerTaskBLL().New(serverTask);

            Notificador.Mostrar("La solicitud de ejecución de tarea en el servidor se ha registrado correctamente. Puede consultar el estado de su solicitud <a href='ListServerTasks.aspx'>aqui</a>");

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    
}