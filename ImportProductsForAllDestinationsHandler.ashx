<%@ WebHandler Language="C#" Class="ImportProductsForAllDestinationsHandler" %>

using System;
using System.Web;
using System.Web.SessionState;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.Utils;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class ImportProductsForAllDestinationsHandler : IHttpHandler, IReadOnlySessionState
{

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

        try
        {
            // FILE FORMAT: sku, name, description, price, quantity, image_location, discount, provider, weight, tax
            HttpPostedFile file = context.Request.Files["Filedata"];

            int userID = int.Parse(context.Request["userID"].ToString());
            
            int sellerID = int.Parse(context.Request["sellerID"].ToString());
            Seller seller = new SellerBLL().GetSeller(sellerID);

            int productLoadType = int.Parse(context.Request["ProductLoadType"].ToString());

            string pendingPath = Configuration.GetValue("pendingPath");
            
            //string fileName = sellerID + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "_" + file.FileName;

            string fileName = file.FileName;
                
            // Se almacena el fichero en la ruta de pendientes de proceso
            file.SaveAs(pendingPath + fileName);

            ProductLoadBLL productLoadBLL = new ProductLoadBLL();
            ProductLoad pendingProductLoad = new ProductLoad();

            pendingProductLoad.FileName = fileName;
            pendingProductLoad.RequestDate = DateTime.Now;
            pendingProductLoad.Status = Constants.ProductLoadStatus.PENDING;
            pendingProductLoad.SellerID = sellerID;
            pendingProductLoad.UserID = userID;
            pendingProductLoad.ProductLoadType = productLoadType;

            // Se almacena la carga en la cola de proceso.
            productLoadBLL.New(pendingProductLoad);

            // Se notifica a la interfaz web de usuario
            context.Response.ContentType = "text/plain";
            context.Response.Write("El fichero se ha subido correctamente a la carpeta de pendientes de proceso y se ha añadido a la cola de proceso.");

        }
        catch (Exception ex)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("Ha ocurrido un error en el regitro de la solicitud de carga de productos: " + ex.ToString());
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}