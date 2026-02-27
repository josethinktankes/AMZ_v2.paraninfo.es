<%@ WebHandler Language="C#" Class="DeleteIncompleteProductsHandler" %>

using System;
using System.Web;
using System.Web.SessionState;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.Utils;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class DeleteIncompleteProductsHandler : IHttpHandler, IReadOnlySessionState
{

    /*
     * Columnas del fichero de carga (actualizado 12/06/2013)
     * Ean13;Peso
     * 
     */
    private List<string> errors = new List<string>();
    
    public void ProcessRequest (HttpContext context) {

        HttpPostedFile file = context.Request.Files["Filedata"];

        string processedPath = Configuration.GetValue("processedPath");
        string errorPath = Configuration.GetValue("errorPath");
        string errorUrl = Configuration.GetValue("errorUrl");
        

        

        int sellerID = int.Parse(context.Request["sellerID"].ToString());
        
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


                        //ProductIncompleteDetailBLL detailBLL = new ProductIncompleteDetailBLL();

                        //ProductIncompleteDetail previousDetail = detailBLL.Get(sellerID, sku);

                        //if (previousDetail != null)
                        //{
                        //    detailBLL.Delete(sellerID, sku);
                        //}
                        //else
                        //{
                        //    throw new Exception("El SKU no existe como producto incompleto para el vendedor");
                        //}
                        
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
            context.Response.Write("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName+ "'>Accede al registro de errores</a>");
        }
        else
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("El fichero se ha procesado correctamente y los productos incompletos han sido eliminados del sistema.");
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

}