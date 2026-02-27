using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using Newtonsoft.Json;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Net;

public partial class EditProvider : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request["id"] == null)
            {
                Response.Redirect("ListProviders.aspx");
            }
            else
            {
                if ( (Request["sellerId"] != null))
                {
                    _activeUser.Seller = new SellerBLL().GetSeller(int.Parse(Request["sellerId"]));
                }

                Initialize();

                RBL_Blocked.Enabled = false;
                CHK_recargaDatos.Enabled = false;


                try
                {
                    ProviderBLL bll = new ProviderBLL();
                    Provider provider = bll.Get(int.Parse(Request["id"]));

                    if (provider != null)
                    {
                        LoadProvider(provider);
                    }
                }
                catch (Exception ex)
                {
                    Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Proveedor con ID=" + Request["id"].ToString());
                }
            }
        }
    }

    protected void Initialize()
    {
        HPL_Cancel.NavigateUrl = "ListProviders.aspx";
    }


    private void LoadProvider(Provider provider)
    {
        HDN_Id.Value = provider.Id.ToString();

        TXT_ProviderName.Text = provider.Name;
        TXT_ProviderCIF.Text = provider.Cif;
        TXT_FullfilmentLatency.Text = provider.FulfillmentLatency.ToString();


        if (provider.Commission.HasValue)
        {
            TXT_Commission.Text = provider.Commission.Value.ToString();
        }

        CHK_IsDeposit.Checked = provider.IsDeposit == 1 ? true : false;

        if (provider.DefaultLowPriceLimitPercent != null)
        {
            TXT_DefaultLowPriceLimitPercent.Text = provider.DefaultLowPriceLimitPercent.ToString();
        }

        if (provider.DefaultQuantity != null)
        {
            TXT_DefaultQuantity.Text = provider.DefaultQuantity.ToString();
        }

        if (provider.MinimumPrice != null)
        {
            TXT_MinimumPrice.Text = provider.MinimumPrice.ToString();
        }

        if (provider.MinimumQuantity != null)
        {
            TXT_MinimumQuantity.Text = provider.MinimumQuantity.ToString();
        }

        RBL_ProductLoadType.SelectedValue = provider.ProductLoadType.ToString();

        RBL_Blocked.SelectedValue = provider.Blocked == true ?  "0" : "1";

        ProviderLastStatusPendingBLL recargaPendiente = new ProviderLastStatusPendingBLL();
        if (recargaPendiente.List(provider.Name).Count > 0)
        {
            CHK_recargaDatos.Enabled = true;
            CHK_recargaDatos.Checked = false;
        }
        else
        {
            CHK_recargaDatos.Checked = false;
            CHK_recargaDatos.Enabled = false;
            CHK_recargaDatos.ToolTip = "Solo se puede activar la casilla si existen datos de la ultima carga almacenados";
        }

        List<PlantillaEnvio> activePlantillas = new PlantillaEnvioBLL().List();
        DDL_Plantillas.Items.Clear();
        DDL_Plantillas.Items.Add(new ListItem("",""));
        foreach (PlantillaEnvio plantilla in activePlantillas)
        {
            DDL_Plantillas.Items.Add(new ListItem(plantilla.nombre,plantilla.idplantilla_envio.ToString()));
        }
        if(provider.idplantilla_envio.HasValue)
            DDL_Plantillas.SelectedValue = provider.idplantilla_envio.Value.ToString();

    }

    protected void LNK_SaveProvider_Click(object sender, EventArgs e)
    {
        try
        {
            ProviderBLL bll = new ProviderBLL();
            bool blockProvider = false;
            bool cambioConfiguraCarga = false;

            Provider provider = bll.Get(int.Parse(HDN_Id.Value));

            if (provider != null)
            {
                if (provider.Name != TXT_ProviderName.Text)
                {
                    Provider existingProvider = bll.Get(TXT_ProviderName.Text, _activeUser.Seller.Id);

                    if (existingProvider != null)
                    {
                        Notificador.Mostrar(string.Format("Ya existe el proveedor <{0}> para el vendedor <{1}>. No puedes cambiar el nombre del proveedor actual por uno ya existente.", existingProvider.Name, _activeUser.Seller.Name));
                        return;
                    }
                }

                provider.Name = TXT_ProviderName.Text;
                provider.Cif = TXT_ProviderCIF.Text;
                provider.IsDeposit = CHK_IsDeposit.Checked ? 1 : 0;
                provider.FulfillmentLatency = int.Parse(TXT_FullfilmentLatency.Text);

                if (TXT_DefaultLowPriceLimitPercent.Text != string.Empty)
                {
                    provider.DefaultLowPriceLimitPercent = decimal.Parse(TXT_DefaultLowPriceLimitPercent.Text);
                }
                else
                {
                    provider.DefaultLowPriceLimitPercent = null;
                }

                if (TXT_DefaultQuantity.Text != string.Empty)
                {
                    provider.DefaultQuantity = int.Parse(TXT_DefaultQuantity.Text);
                }
                else
                {
                    provider.DefaultQuantity = null;
                }

                if (TXT_MinimumQuantity.Text != string.Empty)
                {
                    if (provider.MinimumQuantity != int.Parse(TXT_MinimumQuantity.Text))
                    {
                        cambioConfiguraCarga = true;
                    }
                    provider.MinimumQuantity = int.Parse(TXT_MinimumQuantity.Text);
                }
                else
                {
                    if (provider.MinimumQuantity != null)
                    {
                        cambioConfiguraCarga = true;
                    }
                    provider.MinimumQuantity = null;
                }

                if (TXT_MinimumPrice.Text != string.Empty)
                {
                    if (provider.MinimumPrice != int.Parse(TXT_MinimumPrice.Text))
                    {
                        cambioConfiguraCarga = true;
                    }
                    provider.MinimumPrice = decimal.Parse(TXT_MinimumPrice.Text);
                }
                else
                {
                    if (provider.MinimumPrice != null)
                    {
                        cambioConfiguraCarga = true;
                    }
                    provider.MinimumPrice = null;
                }

                provider.ProductLoadType = int.Parse(RBL_ProductLoadType.SelectedValue);

                //blockProvider = !(int.Parse(RBL_Blocked.SelectedValue) == 1);
                ////                provider.Blocked = int.Parse(RBL_Blocked.SelectedValue) == 1 ? false : true;

                //if (!blockProvider)
                //    provider.Blocked = blockProvider;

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

                foreach (ListItem item in DDL_Plantillas.Items)
                {
                    if (item.Selected)
                    {
                        int val;
                        bool okValue=int.TryParse(item.Value, out val);
                        if (okValue)
                            provider.idplantilla_envio = val;
                        else
                            provider.idplantilla_envio = null;
                    }
                }

                if (//si esta bloqueado ó bloqueando y cambioConfiguraCarga
                    ((int.Parse(RBL_Blocked.SelectedValue) == 0) && (cambioConfiguraCarga))
                    ||
                        //si no hay cambio en la configuracion de carga
                        (!cambioConfiguraCarga)
                        )
                {
                    bll.Update(provider);
                }
                else
                {
                    Notificador.Mostrar("Las modificaciones de Stock ó Precio minimo solamente se pueden hacer si el proveedor se esta bloqueando o ya esta bloqueado");
                    return;
                }
                //string mensaje;
                //if (blockProvider)
                //{
                //    //BlockProvider(provider);
                //    BlockProvider2(provider);
                //    mensaje = "Se ha iniciado el proceso de bloqueo del proveedor. Serás notificado cuando se haya completado";
                //}
                //else
                //{
                //    ProviderLastStatusPendingBLL recargaPendiente = new ProviderLastStatusPendingBLL();
                //    if ((recargaPendiente.List(provider.Name).Count>0)&&(CHK_recargaDatos.Checked))
                //    {
                //        UnBlockProvider2(provider);
                //        mensaje = "Se ha iniciado el proceso de desbloqueo del proveedor. Serás notificado cuando se haya completado";
                //    }
                //    else
                //        mensaje = "El proveedor se ha modificado correctamente";
                //}

                //Notificador.Mostrar(mensaje);
            }
            else
            { 
                Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Proveedor con ID=" + Request["id"].ToString());
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    private void BlockProvider2(Provider provider)
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            path = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"],
            // Argumentos pasados al proceso
            // Argumentos pasados al proceso
            args = provider.Id.ToString()+" "+_activeUser.Id.ToString()+" "+Configuration.GetValue("tempPath")
        };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);
        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"], strInfo, "/api/Process");

        
      }
    private void UnBlockProvider2(Provider provider)
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        string proc = @"C:\Procesos\AMZ\AMZProviderUnBlocking\AMZProviderUnBlocking.exe";// System.Configuration.ConfigurationManager.AppSettings["ProviderUnBlockProcess"];
        var info = new
        {
            path = proc,
            // Argumentos pasados al proceso
            // Argumentos pasados al proceso
            args = provider.Id.ToString() + " " + _activeUser.Id.ToString() + " " + Configuration.GetValue("tempPath")
        };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);
        Utils.LaunchProcess(proc, strInfo, "/api/Process");


    }

    protected void LNK_DeleteProvider_Click(object sender, EventArgs e)
    {
        try
        {
            Notificador.Mostrar("Esta funcionalidad aun no esta disponible. Disculpa las molestias.");

            //int providerID = int.Parse(HDN_Id.Value);

            //// Borrado de entidad Proveedor
            //ProviderBLL providerBLL = new ProviderBLL();
            //providerBLL.Delete(providerID);

            //List<Destination> sellerDestinations = new DestinationBLL().List(_activeUser.Seller.Id);

            //// Se elimina el proveedor en aquellos productos donde es competencia.
            //ProductProviderBLL productProviderBLL = new ProductProviderBLL();
            //productProviderBLL.Delete(_activeUser.Seller.Id, providerID);

            //foreach (Destination sellerDestination in sellerDestinations)
            //{
                

            //    // Se eliminan los productos donde no haya competencia, en cuyo caso elegira el mejor de los restantes
            //    ProductBLL productBLL = new ProductBLL(_activeUser.Seller, sellerDestination);

            //    List<Product> productsToDeleteOnAmazon = productBLL.DeleteProviderProducts(providerID);

            //    SendProductFeed(productsToDeleteOnAmazon, _activeUser.Seller, sellerDestination, Constants.ProductFeedOperationTypes.Delete);
            //}

            

            

            //Notificador.Mostrar("Se ha eliminado el proveedor y sus productos (sólo aquellos que no disponian de competencia en la herramienta). Se ha enviado un feed a Amazon informando de los productos que debe retirar de los Listing");
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }


    private static void SendProductFeed(List<Product> products, Seller seller, Destination destination, string operationType)
    {
        try
        {
            string fileName = "delete_products_" + seller.Id + "_" + destination.Id + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".xml";
            string filePathName = Configuration.GetValue("tempPath") + "\\" + fileName;
            System.Xml.XmlTextWriter writer = new System.Xml.XmlTextWriter(filePathName, System.Text.Encoding.UTF8);
            writer.Formatting = System.Xml.Formatting.Indented;

            AmazonFeedsBLL.GetProductFeed(writer, fileName, products, seller, destination, operationType);

            writer.Flush();
            writer.Close();

            Functions.MoveFile(Configuration.GetValue("tempPath"), destination.AMTUOutgoingPath, "\\" + fileName);

        }
        catch (Exception ex)
        {
            throw new Exception("Error en la generacion del feed de eliminacion de productos: " + ex.ToString());
        }
    }

    #region Bloqueo de proveedor

    /// <summary>
    /// Lanza el proceso para bloquear a un proveedor mediante una petición HTTP al servicio REST de control
    /// de procesos
    /// </summary>
    /// <param name="provider"></param>
    private void BlockProvider(Provider provider)
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            // Nombre de la tarea que ejecuta el proceso
            name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockTask"],

            actions = Enumerable.Empty<object>(),

            // Argumentos pasados al proceso
            args = new List<string>
            {
                // ID del proveedor
                provider.Id.ToString(),
                // ID del usuario a reportar
                _activeUser.Id.ToString(),
                // Ruta de la carpeta temporal
                Configuration.GetValue("tempPath")
            }
        };

        // Endpoint de la API
        var url = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceHost"] + "/api/Schedule/Run/Args";

        // Crea la petición
        var request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = "PUT";
        request.ContentType = "application/json";
        request.Headers.Add("API_KEY", ApiKey());

        // Escribe el mensaje
        using (var writer = new StreamWriter(request.GetRequestStream()))
        {
            writer.Write(JsonConvert.SerializeObject(info));
            writer.Flush();
            writer.Close();
        }

        // Envía la petición
        try
        {
            var response = (HttpWebResponse)request.GetResponse();

            // Asegura que el servicio devuelve código de exito. Si no, lanza una excepción
            if (!(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NoContent))
                throw new Exception();

        }
        catch (Exception ex)
        {
            throw new Exception("Error al iniciar el proceso de bloqueo de proveedores");
        }
    }

    //private void BlockProvider(Provider provider)
    //{
    //    // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
    //    var info = new
    //    {
    //        // Nombre de la tarea que ejecuta el proceso
    //        name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"],

    //        // Argumentos pasados al proceso
    //        args = new List<string>
    //        {
    //            // ID del proveedor
    //            provider.Id.ToString(),
    //            // ID del usuario a reportar
    //            _activeUser.Id.ToString(),
    //            // Ruta de la carpeta temporal
    //            Configuration.GetValue("tempPath")
    //        }
    //    };

    //    // Envía la petición
    //    string strInfo = JsonConvert.SerializeObject(info);

    //    Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"], strInfo, "/api/Process");

    //}

    /// <summary>
    /// Genera la clave de autorización de la API de control de procesos
    /// </summary>
    /// <returns></returns>
    private string ApiKey()
    {
        var key = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceApiKey"];
        var secret = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceSecretKey"];

        var all = secret + "$" + key;

        using (var sha = SHA512Managed.Create())
        {
            var allBytes = Encoding.UTF8.GetBytes(all);

            return sha.ComputeHash(allBytes)
                .Aggregate(new StringBuilder(), (sb, bt) => sb.Append(bt.ToString("X2")))
                .ToString();
        }

    }

    #endregion


    protected void LNK_Bloqueo_Click(object sender, EventArgs e)
    {
        ProviderBLL bll = new ProviderBLL();
        Provider provider = bll.Get(int.Parse(Request["id"]));
        if(provider!=null)
            this.Page.Response.Redirect(string.Format("ListProvidersGlobal.aspx?Provider={0}", provider.Name));
    }
}