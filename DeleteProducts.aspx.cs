using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System.IO;
using AmazonRepricingClasses.Utils;

public partial class DeleteProducts : System.Web.UI.Page
{
    private List<string> errors = new List<string>();
    private List<Product> productsToDelete = new List<Product>();

    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //ConfigurarFormulario();
        }
    }

    protected void LNK_Upload_Click(object sender, EventArgs e)
    {
        try
        {
            int sellerID = ((User)Session["ActiveUser"]).Seller.Id;
            string processedPath = AmazonRepricingClasses.Utils.Configuration.GetValue("processedPath");
            string errorPath = AmazonRepricingClasses.Utils.Configuration.GetValue("errorPath");
            string errorUrl = AmazonRepricingClasses.Utils.Configuration.GetValue("errorUrl");
            if (file_upload.HasFile)
            {
                //file_upload.SaveAs(recursosPath+"/"+ name + "/" + file_upload.FileName);
                string fileName = Path.GetFileName(file_upload.FileName);
                bool conseguido = false;
                int reintentos_subida = int.Parse(System.Configuration.ConfigurationManager.AppSettings["REINTENTOS_SUBIDA"]);
                int num_reintentos = 0;
                string fileNameServer = string.Empty;
                while (num_reintentos < reintentos_subida && !conseguido)
                {

                    try
                    {
                        fileName = sellerID + "_"+ DateTime.Now.Date.ToString("ddMMyyyyHHmmss") + "_" + fileName;
                        file_upload.SaveAs(processedPath + fileName);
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
                    procesaFichero(sellerID, errorPath, errorUrl, fileName);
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

    private void procesaFichero(int sellerID, string errorPath, string errorUrl, string fileName)
    {
        int userID = _activeUser.Id;
        Seller seller = new SellerBLL().GetSeller(sellerID);
        List<Destination> sellerDestinations = new DestinationBLL().List(sellerID);
        System.IO.StreamReader sr = new System.IO.StreamReader(file_upload.FileContent, System.Text.Encoding.UTF8);
        if (sr != null)
        {
            //string line = sr.ReadLine(); // Se pasa por encima la fila de cabeceras

            string line = sr.ReadLine();

            while (line != null)
            {
                try
                {
                    string[] data = line.Split(Char.Parse(";"));
                    string errorMessage;

                    if (ValidateData(data, out errorMessage))
                    {
                        string sku = data[0];


                        ProductDetailBLL detailBLL = new ProductDetailBLL();

                        ProductDetail previousDetail = detailBLL.Get(sellerID, sku);

                        if (previousDetail != null)
                        {

                            // Eliminamos la informacion general del producto
                            detailBLL.Delete(sellerID, sku);

                            // Eliminamos la informacion de proveedores disponibles del producto
                            new ProductProviderBLL().Delete(sellerID, sku);

                            // Se elimina la informacion del producto para todos los mercados del vendedor en curso
                            foreach (Destination sellerDestination in sellerDestinations)
                            {
                                ProductBLL productBLL = new ProductBLL(seller, sellerDestination);

                                Product product = productBLL.Get(sku);

                                if (product != null)
                                {
                                    product.Detail = previousDetail;

                                    // Se incluye el producto en la lista para notificar a Amazon que lo elimine del catalogo
                                    if (productsToDelete.Find(x => x.Sku == sku) == null) // Se comprueba para no repetir el producto tantas veces como mercados haya
                                    {

                                        productsToDelete.Add(product);
                                    }

                                    // Se elimina la informacion del producto para el mercado
                                    productBLL.Delete(sku, sellerDestination.Id);
                                }

                            }


                        }
                        else
                        {
                            errors.Add(line + ";" + "El SKU no esta disponible para el vendedor en curso");
                        }

                    }
                    else
                    {
                        errors.Add(line + ";" + errorMessage);
                    }
                }
                catch (Exception ex)
                {
                    errors.Add(line + ";" + ex.ToString());
                }

                line = sr.ReadLine();
            }

            // Se envia un feed a cada mercado del vendedor en curso para notificar las eliminaciones de productos
            if (productsToDelete.Count > 0)
            {
                foreach (Destination sellerDestination in sellerDestinations)
                {
                    //SendProductFeed(productsToDelete, seller, sellerDestination, Constants.ProductFeedOperationTypes.Delete);
                    AddProductFeed(productsToDelete, seller, sellerDestination,  Constants.ProductFeedOperationTypes.Delete);
                }
            }
        }

        if (errors.Count > 0)
        {
            ExportarRegistrosErroneosCSV(errorPath, fileName);
            Notificador.Mostrar("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName + "'>Accede al registro de errores</a>");
        }
        else
        {
            Notificador.Mostrar("El fichero se ha procesado correctamente y los productos han sido eliminados del sistema.");
        }
    }

    private bool ValidateData(string[] registro, out string errorMessage)
    {
        bool valido = true;
        errorMessage = string.Empty;

        if (registro.Length != 1)
        {
            errorMessage = "El registro no dispone del numero de columnas adecuado o en alguna de las columnas su valor incluye caracteres punto y coma no permitidos.";
            return false;
        }

        if (registro[0] == null || registro[0] == string.Empty)
        {
            errorMessage = "SKU es un dato obligatorio.";
            return false;
        }

        return valido;
    }


    public string ExportarRegistrosErroneosCSV(string rutaDestino, string fichero)
    {
        System.IO.StreamWriter sw = null;
        string nombreCompletoFichero;
        try
        {
            nombreCompletoFichero = rutaDestino + fichero;
            sw = new System.IO.StreamWriter(nombreCompletoFichero, false, System.Text.Encoding.Default);

            foreach (string fila in errors)
            {
                sw.WriteLine(fila);
            }

            sw.Close();
        }
        catch (Exception ex)
        {
            throw new Exception("Error en la creacion del fichero de errores: " + ex.Message);
        }

        return nombreCompletoFichero;
    }

    protected void AddProductFeed(List<Product> products, Seller seller, Destination destination, string operationType)
    {
        try
        {
            if (!(products.Count > 0))
            {
                return;
            }

            FeedProductBLL bll = new FeedProductBLL();
            foreach (Product item in products)
            {
                FeedProduct feed = new FeedProduct();
                feed.SellerID = seller.Id;
                feed.DestinationID = destination.Id;
                feed.ConditionType = item.ConditionType;
                feed.SubConditionType = item.SubConditionType;
                //feed.PorductLoadId = asociatedProductLoad.ID;
                feed.SKU = item.Sku;
                feed.Title = item.Detail.Name;
                feed.Description = item.Detail.Description;
                feed.ProviderID = item.Detail.ProviderID;
                feed.ProviderName = item.Detail.Provider;
                feed.Tax = item.Detail.Tax;
                if (!string.IsNullOrEmpty(operationType))
                    feed.operationtype = operationType;
                bll.New(feed);
            }


        }
        catch (Exception ex)
        {
            throw new Exception("Error en la generacion del feed de eliminacion de productos: " + ex.ToString());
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

}