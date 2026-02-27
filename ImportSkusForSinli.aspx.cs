using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System.IO;
using AmazonRepricingClasses.WS_CatalogoNavision;
using System.Linq;

public partial class ImportSkusForSinli : System.Web.UI.Page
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
            ConfigurarFormulario();
        }
    }

    private void ConfigurarFormulario()
    {
        HDN_SellerId.Value = "1"; //((User)Session["ActiveUser"]).Seller.Id.ToString();
        Session["ActiveUser"] = new UserBLL().GetUser(9);
    }

    protected void LNK_Upload_Click(object sender, EventArgs e)
    {
        try
        {
            int sellerID = 1;// ((User)Session["ActiveUser"]).Seller.Id;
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
                        fileName = sellerID + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + "_" + fileName;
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
            //nos saltamos los titulos
            line = sr.ReadLine();
            List<FicheroSinliDTO> listadoFicheros = new List<FicheroSinliDTO>();
            FicherosSinliBLL bll = new FicherosSinliBLL();
            string error = string.Empty;
            while (line != null)
            {
                try
                {
                    string[] data = line.Split(Char.Parse(";"));
                    string errorMessage;

                    if (ValidateData(data, out errorMessage))
                    {
                        string cifProveedor = string.Empty;
                        if ((data.Length > 2) &&(!string.IsNullOrEmpty(data[2])))
                            cifProveedor = data[2];

                        ITES_EU_Vendor navisionProvider= bll.obtenerProveedor(data[0], sellerID, Convert.ToInt32(data[1]), cifProveedor,out error);
                        //procesado de skus
                        if (navisionProvider != null)
                        {
                            aniadirProveedor(listadoFicheros, navisionProvider, data[0], Convert.ToInt32(data[1]));
                        }
                        else
                            errors.Add(line + ";" + error);

                    }
                }
                catch (Exception ex)
                {
                    errors.Add(line + ";" + ex.ToString());
                }

                line = sr.ReadLine();
            }
            //creacion de fiheros
            error = string.Empty;
            bll.creaFicherosSinili(listadoFicheros, sellerID, out error);
            if (!string.IsNullOrEmpty(error))
            {
                errors.Add("Creando fichero:" + ";" + error);
            }
            //envio de ficheros
            error = string.Empty;
            bll.enviaFicherosSinili(listadoFicheros, out error);
            if (!string.IsNullOrEmpty(error))
            {
                List<string> listaErrores = error.Split(';').ToList();
                errors.Add("Enviando fichero" + ";" + error);
            }
        }

        if (errors.Count > 0)
        {
            ExportarRegistrosErroneosCSV(errorPath, fileName);
            Notificador.Mostrar("El fichero se ha procesado con errores. <a href='" + errorUrl + fileName + "'>Accede al registro de errores</a>");
        }
        else
        {
            Notificador.Mostrar("El fichero se ha procesado correctamente.");
        }
    }

    private void aniadirProveedor(List<FicheroSinliDTO> listadoFicheros, ITES_EU_Vendor navisionProvider, string sku, int cantidad)
    {
        try
        {
            FicheroSinliDTO fichero= listadoFicheros.FirstOrDefault(o=>o.proveedor.VAT_Registration_No_== navisionProvider.VAT_Registration_No_);
            if (fichero == null)
            {
                FicheroSinliDTO newFile = new FicheroSinliDTO();
                newFile.proveedor = navisionProvider;
                newFile.listSkus = new SortedList<string, int>();
                newFile.listSkus.Add(sku, cantidad);
                listadoFicheros.Add(newFile);
            }
            else
            {
                if (fichero.listSkus.ContainsKey(sku))
                    fichero.listSkus[sku] = fichero.listSkus[sku] + cantidad;
                else
                    fichero.listSkus.Add(sku, cantidad);
            }
        }
        catch (Exception ex)
        {
        }
    }

    private bool ValidateData(string[] registro, out string errorMessage)
    {
        bool valido = true;
        errorMessage = string.Empty;

        if ((registro.Length != 2)&& (registro.Length != 3))
        {
            errorMessage = "El registro no dispone del numero de columnas adecuado o en alguna de las columnas su valor incluye caracteres punto y coma no permitidos.";
            return false;
        }

        if (registro[0] == null || registro[0] == string.Empty)
        {
            errorMessage = "SKU es un dato obligatorio.";
            return false;
        }
        if (registro[1] == null || registro[1] == string.Empty)
        {
            errorMessage = "la Cantidad a pedir es obligatoria.";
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