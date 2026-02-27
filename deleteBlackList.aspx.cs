using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.IO;

public partial class deleteBlackList : System.Web.UI.Page
{
    private List<string> errors = new List<string>();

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
        HPL_Cancel.NavigateUrl = "ListDestinations.aspx";
    }

 
    protected void LNK_DeleteBlackListr_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(TXT_ISBN.Text))
            deleteIsbn();
        else
        {
            if (file_upload.HasFile)
            {
                deleteFile();
            }
            else
            {
                Notificador.Mostrar("Active alguna de las opciones de borrado");
            }
        }
    }

    private void deleteIsbn()
    {
        try
        {
            ListaNegraBLL bll = new ListaNegraBLL();
            ListaNegra listaNegra = bll.Get(TXT_ISBN.Text);

            if (listaNegra == null)
            {
                Notificador.Mostrar("El isbn indicado no existe en la lista negra <" + TXT_ISBN.Text + ">");
            }
            else
            {
                bll.Delete(TXT_ISBN.Text);

                if (bll.Get(TXT_ISBN.Text) == null)
                {
                    Notificador.Mostrar("Isbn indicado <" + listaNegra.ISBN + "> se ha borrado la lista negra correctamente ");
                }
                else
                {
                    Notificador.Mostrar("Error borrando Isbn <" + listaNegra.ISBN + ">, intente borrarlo de nuevo ");
                }
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void deleteFile()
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
                        fileName = sellerID + "_" + DateTime.Now.Date.ToString("ddMMyyyyHHmmss") + "_" + fileName;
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


    private void procesaFichero(int sellerID, string errorPath, string errorUrl, string fileName)
    {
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


                        ListaNegraBLL bll = new ListaNegraBLL();
                        ListaNegra listaNegra = bll.Get(sku);

                        if (listaNegra == null)
                        {
                            errors.Add(line + ";"+"El isbn indicado no existe en la lista negra <" + sku + ">");
                        }
                        else
                        {
                            bll.Delete(sku);

                            if (bll.Get(sku) != null)
                            {
                                errors.Add(line + ";" + "Error borrando Isbn <" + listaNegra.ISBN + ">, intente borrarlo de nuevo ");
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
            Notificador.Mostrar("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName + "'>Accede al registro de errores</a>");
        }
        else
        {
            Notificador.Mostrar("El fichero se ha procesado correctamente y los productos han sido eliminados del sistema.");
        }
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