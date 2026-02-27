<%@ WebHandler Language="C#" Class="ImportProductsHandler" %>

using System;
using System.Web;
using System.Web.SessionState;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.Utils;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class ImportProductsHandler : IHttpHandler, IReadOnlySessionState {

     /*
     CONSULTA PARA OBTENER EL CSV DE PRODUCTOS DE PARANINFO.ES
     select s.ean13, l.titulo, "", REPLACE(s.preciosiniva, ".", ","), 5, concat("http://www.paraninfo.es/portada.aspx?id=", s.ean13), 50, "PARANINFO", REPLACE(s.peso, ".", ",")
        from libros l, soportes s where s.idlibro = l.idlibro;
     */

    /*
     * Columnas del fichero de carga (actualizado 20/12/2012 con el dato Proveedor)
     * Columnas del fichero de carga (actualizado 01/02/2013 con el dato Peso(kg))
     * Columnas del fichero de carga (actualizado 26/04/2013 con el dato IVA)
     * Ean13;Titulo;Sinopsis;Precio;Stock;Portada;Porcentaje Margen Comercial;Proveedor;Peso;IVA
     * 
     */
    private List<string> errors = new List<string>();
    
    public void ProcessRequest (HttpContext context) {

        HttpPostedFile file = context.Request.Files["Filedata"];

        string processedPath = Configuration.GetValue("processedPath");
        string errorPath = Configuration.GetValue("errorPath");
        string errorUrl = Configuration.GetValue("errorUrl");
        

        

        int sellerID = int.Parse(context.Request["sellerID"].ToString());
        int destinationID = int.Parse(context.Request["destinationID"].ToString());


        string fileName = sellerID + "_" + destinationID + "_" + DateTime.Now.Date.Year.ToString() + DateTime.Now.Date.Month.ToString() + DateTime.Now.Date.Day.ToString() + "_" + file.FileName;
        
        Seller seller = new SellerBLL().GetSeller(sellerID);
        Destination destination = new DestinationBLL().Get(destinationID);
        
        // FILE FORMAT: sku, name, description, price, quantity, image_location, discount, provider, weight, tax
        file.SaveAs(processedPath + fileName);

        System.IO.StreamReader sr = new System.IO.StreamReader(file.InputStream, System.Text.Encoding.UTF8);
        if (sr != null)
        {
            string line = sr.ReadLine(); // Se pasa por encima la fila de cabeceras

            line = sr.ReadLine();

            while (line != null)
            {
                try
                {
                    string[] data = line.Split(Char.Parse(";"));
                    string errorMessage;
                    
                    if (ValidateData(data, out errorMessage))
                    {
                        ProductDetail detail = new ProductDetail();

                        detail.Sku = data[0];
                        detail.SellerID = sellerID;
                        detail.Name = data[1];
                        detail.Description = data[2];
                        detail.Price = decimal.Parse(data[3]);
                        detail.Quantity = int.Parse(data[4]);
                        detail.ImageUrl = data[5];
                        detail.Provider = data[7].ToUpper();
                        
                        
                        decimal lowPriceLimitPercent;

                        if (decimal.TryParse(data[6], out lowPriceLimitPercent))
                        {
                            detail.LowPriceLimitPercent = lowPriceLimitPercent;
                        }
                        else
                        {
                            //detail.LowPriceLimitPercent = null;
                            throw new Exception("El porcentaje de margen comercial es obligatorio y debe ser un numero entero.");
                        }

                        decimal weight;

                        if (decimal.TryParse(data[8], out weight))
                        {
                            detail.Weight = weight;
                        }
                        else
                        {
                            detail.Weight = null;
                        }

                        decimal tax;

                        if (decimal.TryParse(data[9], out tax))
                        {
                            detail.Tax = tax;
                        }
                        else
                        {
                            throw new Exception("El porcentaje de impuestos es obligatorio y debe ser un numero.");
                        }
                        
                            
                        ProductDetailBLL detailBLL = new ProductDetailBLL();

                        ProductDetail previousDetail = detailBLL.Get(sellerID, detail.Sku);

                        if (previousDetail == null)
                        {
                            // Es un producto nuevo y se da de alta.
                            detailBLL.New(detail);

                            // Se crea la estructura del producto para el mercado en curso
                            ProductBLL productBLL = new ProductBLL(seller, destination);
                            Product newProduct = new Product();

                            newProduct.Sku = detail.Sku;
                            newProduct.State = Constants.ProductStates.INACTIVE; // Aun no se ha subido a la venta al mercado
                            newProduct.ConditionType = Constants.ConditionTypes.New;
                            newProduct.SubConditionType = Constants.SubConditionTypes.New;
                            
                            productBLL.New(sellerID, destinationID, newProduct);
                        }
                        else
                        {
                            // El producto ya existe
                            if (previousDetail.Provider == detail.Provider)
                            {
                                // Si el registro existente y el nuevo son del mismo proveedor se actualiza la informacion directamente
                                detailBLL.Update(detail);
                            }
                            else
                            { 
                                // Si para un mismo producto hay dos proveedores nos quedamos con el de mayor margen comercial 
                                if (detail.LowPriceLimitPercent > previousDetail.LowPriceLimitPercent)
                                {
                                    detailBLL.Update(detail);
                                }
                            
                            }

                            ProductBLL productBLL = new ProductBLL(seller, destination);

                            Product product = productBLL.Get(detail.Sku);

                            if (product == null)
                            {
                                // El producto no existe en el mercado activo
                                product = new Product();
                                
                                product.Sku = detail.Sku;
                                product.State = Constants.ProductStates.INACTIVE; // Aun no se ha subido a la venta al mercado
                                product.ConditionType = Constants.ConditionTypes.New;
                                product.SubConditionType = Constants.SubConditionTypes.New;

                                productBLL.New(sellerID, destinationID, product);
                            }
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
            
        }

        if (errors.Count > 0)
        {
            ExportarRegistrosErroneosCSV(errorPath, fileName);
            context.Response.ContentType = "text/plain";
            context.Response.Write("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName+ "'>Accede al registro de errores de la importacion</a>");
        }
        else
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("El fichero se ha procesado correctamente y los productos ya se encuentran disponibles en la herramienta. <a href='ListProducts.aspx'>Accede al listado de productos de la herramienta</a>");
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

        if (registro.Length != 10)
        {
            errorMessage = "El registro no dispone del numero de columnas adecuado o en alguna de las columnas su valor incluye caracteres punto y coma no permitidos.";
            return false;
        }

        if (registro[0] == null || registro[0] == string.Empty)
        {
            errorMessage = "SKU es un dato obligatorio.";
            return false;
        }
        else
        {
            if (!(registro[0].Length == 13 && (registro[0].StartsWith("978") || registro[0].StartsWith("979"))))
            {
                errorMessage = "SKU debe tener 13 digitos y empezar por 978 ó 979";
                return false;
            }

            Regex reg = new Regex(@"^\d+$");
            Match match = reg.Match(registro[0]);

            if (!match.Success)
            {
                errorMessage = "SKU debe tener 13 digitos no se admiten espacios ni otros caracteres no numericos";
                return false;
            }
        }

        if (registro[1] == null || registro[1] == string.Empty)
        {
            errorMessage = "Titulo es un dato obligatorio";
            return false;
        }
        else
        { 
            if(registro[1].StartsWith("\""))
            {
                registro[1] = registro[1].Substring(1);
            }

            if (registro[1].EndsWith("\""))
            {
                registro[1] = registro[1].Substring(0, registro[1].Length -1);
            }
        }

        // La sinopsis no es un dato obligatorio
        //if (registro[2] == null || registro[2] == string.Empty)
        //{
        //    errorMessage = "Descripcion es un dato obligatorio";
        //    return false;
        //}

        if (registro[3] == null || registro[3] == string.Empty)
        {
            errorMessage = "Precio es un dato obligatorio";
            return false;
        }

        if (registro[4] == null || registro[4] == string.Empty)
        {
            errorMessage = "Cantidad es un dato obligatorio";
            return false;
        }

        // La imagen de portada no es obligatoria
        //if (registro[5] == null || registro[5] == string.Empty)
        //{
        //    errorMessage = "Url imagen es un dato obligatorio";
        //    return false;
        //}

        if (registro[6] == null || registro[6] == string.Empty)
        {
            errorMessage = "El margen comercial es un dato obligatorio.";
            return false;
        }

        if (registro[7] == null || registro[7] == string.Empty)
        {
            errorMessage = "El Proveedor es un dato obligatorio.";
            return false;
        }

        if (registro[9] == null || registro[9] == string.Empty)
        {
            errorMessage = "El IVA es un dato obligatorio.";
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

}