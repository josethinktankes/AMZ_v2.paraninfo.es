using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for Utils
/// </summary>
public static class Utils
{
    /// <summary>
    /// permite lanzar un proceso, indicado mediante un objeto Json, dependiendo de si es un ejecutable o una terea, se deben configurar los datos del json utilizado
    /// </summary>
    /// <param name="strInfo">La combinaciones disponible hasta el momento son:
    /// Ejecutable: {Path=ruta completa del ejecutable a lanzar,args=string con el listado de parametros necesarios}</param>
    /// Tarea: {Name=Nombre de la tarea a ejecutar, actions =Enumerable.Empty<object>(),args=Lis<string>con el listado de parametros necesarios}</param>
    public static void LaunchProcess(string processToStart, string strInfo, string processType)
    {
        // Endpoint de la API
        // var url = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceHost"] + "/api/Schedule/Run/Args";
        var url = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceHost"] + processType;

        // Crea la petición
        var request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = "PUT";
        request.ContentType = "application/json";
        request.Headers.Add("API_KEY", ApiKey());

        // Escribe el mensaje
        using (var writer = new StreamWriter(request.GetRequestStream()))
        {
            writer.Write(strInfo);
            writer.Flush();
            writer.Close();
        }

        // Envía la petición
        try
        {
            var response = (HttpWebResponse)request.GetResponse();

            // Asegura que el servicio devuelve código de exito. Si no, lanza una excepción
            if (!(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NoContent))
                throw new Exception(response.StatusCode.ToString());

        }
        catch (Exception ex)
        {

            if(ex.Message.Contains(HttpStatusCode.Conflict.ToString()))
                throw new Exception("Error al iniciar el proceso [" + processToStart + "] YA ESTA EN EJECUCION, intentelo mas tarde");
            throw new Exception("Error al iniciar el proceso ["+ processToStart + "]");
        }
    }

    /// <summary>
    /// permite generar un .bat para lanzar el proceso indicado mediante un objeto Json, no tengo claro que tenga utilizada par ejecutar tareas. de momento solamente probé ejecutables
    /// </summary>
    /// <param name="strInfo">La combinaciones disponible hasta el momento son:
    /// Ejecutable: {Path=ruta completa del ejecutable a lanzar,args=string con el listado de parametros necesarios}</param>
    /// Tarea: {Name=Nombre de la tarea a ejecutar, actions =Enumerable.Empty<object>(),args=Lis<string>con el listado de parametros necesarios}</param>
    public static void SimulateLaunchProcess(string processToStart, string strInfo, string processType, string typeProcess, string ExecManualNumber, int sellerID, int destinationId, int userId, List<string> skus, string readAWSOption, string updateAWSOption)
    {
        // Endpoint de la API
        // var url = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceHost"] + "/api/Schedule/Run/Args";
        var url = System.Configuration.ConfigurationManager.AppSettings["ProcessServiceHost"] + processType;

        //// Crea la petición
        //var request = (HttpWebRequest)WebRequest.Create(url);
        //request.Method = "PUT";
        //request.ContentType = "application/json";
        //request.Headers.Add("API_KEY", ApiKey());

        //// Escribe el mensaje
        //using (var writer = new StreamWriter(request.GetRequestStream()))
        //{
        //    writer.Write(strInfo);
        //    writer.Flush();
        //    writer.Close();
        //}

        // Envía la petición
        try
        {
            string fileName = "Execution_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".bat";
            string filePathName = AmazonRepricingClasses.Utils.Configuration.GetValue("tempPath") + "\\" + fileName;
            TextWriter writer = File.CreateText(filePathName);
            writer.WriteLine(System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"] + " \"" + typeProcess + "\" \"" + ExecManualNumber + "\" \"" + readAWSOption + "\" \"" + updateAWSOption + "\" \"" + sellerID.ToString() + "\" \"" + destinationId.ToString() + "\" \"" + userId.ToString() + "\" \"" + string.Join("\" \"", skus.ToArray()) + "\"");
            writer.Flush();
            writer.Close();

        }
        catch (Exception ex)
        {
            throw new Exception("Error al iniciar el proceso [" + processToStart + "]");
        }
    }


    /// <summary>
    /// Genera la clave de autorización de la API de control de procesos
    /// </summary>
    /// <returns></returns>
    public static string ApiKey()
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
}