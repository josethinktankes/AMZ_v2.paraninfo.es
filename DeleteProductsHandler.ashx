<%@ WebHandler Language="C#" Class="DeleteProductsHandler" %>

using System;
using System.Web;
using System.Web.SessionState;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.Utils;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class DeleteProductsHandler : IHttpHandler, IReadOnlySessionState
{

    /*
     * Columnas del fichero de carga (actualizado 12/06/2013)
     * Ean13;Peso
     * 
     */
    private List<string> errors = new List<string>();
    private List<Product> productsToDelete = new List<Product>();
    
    public void ProcessRequest (HttpContext context) 
    {
        try
        {
            HttpPostedFile file = context.Request.Files["Filedata"];

            string processedPath = Configuration.GetValue("processedPath");
            string errorPath = Configuration.GetValue("errorPath");
            string errorUrl = Configuration.GetValue("errorUrl");




            int sellerID = int.Parse(context.Request["sellerID"].ToString());
            Seller seller = new SellerBLL().GetSeller(sellerID);

            List<Destination> sellerDestinations = new DestinationBLL().List(sellerID);

            string fileName = sellerID + "_" + "_" + DateTime.Now.Date.ToString("ddMMyyyyHHmmss") + "_" + file.FileName;


            // FILE FORMAT: sku
            file.SaveAs(processedPath + fileName);

            System.IO.StreamReader sr = new System.IO.StreamReader(file.InputStream, System.Text.Encoding.UTF8);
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
                        SendProductFeed(productsToDelete, seller, sellerDestination, Constants.ProductFeedOperationTypes.Delete);
                    }
                }
            }

            if (errors.Count > 0)
            {
                ExportarRegistrosErroneosCSV(errorPath, fileName);
                context.Response.ContentType = "text/plain";
                context.Response.Write("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName + "'>Accede al registro de errores</a>");
            }
            else
            {
                context.Response.ContentType = "text/plain";
                context.Response.Write("El fichero se ha procesado correctamente y los productos han sido eliminados del sistema.");
            }

        }
        catch (Exception ex)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("Error: " + ex.ToString());
        }
        
    }
 
    public bool IsReusable {
        get {
            return false;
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