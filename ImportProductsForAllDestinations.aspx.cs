using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System.IO;
using System.Configuration;
using AmazonRepricingClasses.Utils;
using System.Linq;

public partial class ImportProductsForAllDestinations : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        RBL_ProductLoadType.SelectedIndexChanged += new EventHandler(RBL_ProductLoadType_SelectedIndexChanged);  


        if (!Page.IsPostBack)
        {
            if (Request["Provider"] != null )
            {
                if ((_activeUser.Seller == null))
                {
                    List<Seller> listSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id).Where(o => o.Blocked == false).ToList();
                    _activeUser.Seller = listSellers.First();
                }

                divProveedor.Visible = true;
                LBL_Proveedor.Text = Request["Provider"];
                chk_lastStatusProvider.Visible = true;
                chk_lastStatusProvider.Checked = false;
            }
            else
            {
                divProveedor.Visible = false;
                LBL_Proveedor.Text = string.Empty;
                chk_lastStatusProvider.Visible = false;
                chk_lastStatusProvider.Checked = false;
            }
            ConfigurarFormulario();
        }
        
    }

 
    private void ConfigurarFormulario()
    {
        
        if (_activeUser.Seller.NotifyProductsToExternalSystem)
        {
            LBL_NotifyProductsToExternalSystem.Text = "Servicio notificación nuevos productos activo";
            LBL_NotifyProductsToExternalSystem.CssClass = "label label-success";
            LBL_NotifyProductsToExternalSystem.ToolTip = "Los nuevos productos cargados serán notificados a un sistema externo para integrarlos en el flujo de la empresa.";
        }
        else
        {
            LBL_NotifyProductsToExternalSystem.Text = "Servicio notificación nuevos productos desactivado";
            LBL_NotifyProductsToExternalSystem.CssClass = "label label-important";
            LBL_NotifyProductsToExternalSystem.ToolTip = "Los nuevos productos cargados NO serán notificados a un sistema externo.";
        }

        RBL_ProductLoadType.SelectedIndex = 0;
        RBL_ProductLoadType.Items[0].Selected = true;

    }

    protected void LNK_Upload_Click(object sender, EventArgs e)
    {
        try
        {
            int sellerID = ((User)Session["ActiveUser"]).Seller.Id;
            string pendingPath = AmazonRepricingClasses.Utils.Configuration.GetValue("pendingPath");
            if (file_upload.HasFile)
            {
                //se comprueba si se debe eliminar los datos de carga
                if (!string.IsNullOrEmpty(LBL_Proveedor.Text) && (chk_lastStatusProvider.Checked))
                {
                    //se eliminan los datos de la ultima carga.
                    ProviderLastStatusBLL lastBll = new ProviderLastStatusBLL();
                    lastBll.DeleteProvider(LBL_Proveedor.Text);
                }
                //file_upload.SaveAs(recursosPath+"/"+ name + "/" + file_upload.FileName);
                string filename = Path.GetFileName(file_upload.FileName);
                bool conseguido = false;
                int reintentos_subida = int.Parse(ConfigurationManager.AppSettings["REINTENTOS_SUBIDA"]);
                int num_reintentos = 0;
                string fileNameServer = string.Empty;
                while (num_reintentos < reintentos_subida && !conseguido)
                {

                    try
                    {
                        file_upload.SaveAs(pendingPath + filename);
                        num_reintentos++;
                        conseguido = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.InnerException);
                        num_reintentos++;
                    }
                }
                if (conseguido)
                {
                    //si el ficero se ha subido de forma correcta
                    int userID = _activeUser.Id;
                    Seller seller = new SellerBLL().GetSeller(sellerID);
                    int productLoadType = int.Parse(RBL_ProductLoadType.SelectedValue);

                    ProductLoadBLL productLoadBLL = new ProductLoadBLL();
                    ProductLoad pendingProductLoad = new ProductLoad();

                    pendingProductLoad.FileName = filename;
                    pendingProductLoad.RequestDate = DateTime.Now;
                    pendingProductLoad.Status = Constants.ProductLoadStatus.PENDING;
                    pendingProductLoad.SellerID = sellerID;
                    pendingProductLoad.UserID = userID;
                    pendingProductLoad.ProductLoadType = productLoadType;

                    // Se almacena la carga en la cola de proceso.
                    productLoadBLL.New(pendingProductLoad);
                    Notificador.Mostrar("Fichero subido de forma correcta");
                }
            }
            else
            {
                Notificador.Mostrar("No existe un fichero seleccionado");
            }

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void RBL_ProductLoadType_SelectedIndexChanged(object sender, EventArgs e)
    {
     //   RegistrarScriptUploadify();
    }
}