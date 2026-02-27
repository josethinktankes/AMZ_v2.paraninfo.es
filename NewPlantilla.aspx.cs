using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WS_Satt;

public partial class NewPlantilla : System.Web.UI.Page
{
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
        HPL_Cancel.NavigateUrl = "ListPlantillas.aspx";
    }

    protected void LNK_SavePlantilla_Click(object sender, EventArgs e)
    {
        try
        {
            PlantillaEnvioBLL bll = new PlantillaEnvioBLL();

            PlantillaEnvio existingPlantilla = bll.GetPlantillaEnvio(TXT_PlantillaNombre.Text);

            if (existingPlantilla != null)
            {
                Notificador.Mostrar(string.Format("Ya existe la plantilla de envio <{0}> ", existingPlantilla.nombre));
                return;
            }

            PlantillaEnvio plantilla = new PlantillaEnvio();

            plantilla.nombre= TXT_PlantillaNombre.Text;
            if (TextBoxShippingEspania.Text != string.Empty)
            {
                plantilla.ShippingEspania = decimal.Parse(TextBoxShippingEspania.Text);
            }
            plantilla.TransitoEspania = TextBoxTransitoEspania.Text;
            if (TextBoxshippingBaleares.Text != string.Empty)
            {
                plantilla.ShippingBaleares = decimal.Parse(TextBoxshippingBaleares.Text);
            }
            plantilla.TransitoBaleares = TextBoxTransitoBaleares.Text;
            if (TextBoxShippingCanarias.Text != string.Empty)
            {
                plantilla.ShippingCanarias = decimal.Parse(TextBoxShippingCanarias.Text);
            }
            plantilla.TransitoCanarias = TextBoxtransitoCanarias.Text;
            if (TextBoxShippingInternacional.Text != string.Empty)
            {
                plantilla.ShippingInternacional = decimal.Parse(TextBoxShippingInternacional.Text);
            }
            plantilla.TransitoInternacional = TextBoxTransitoInternacional.Text;
            int hresult;
            if ((TextBoxHorasPreparacion.Text != string.Empty) && (Int32.TryParse(TextBoxHorasPreparacion.Text, out hresult)))
            {
                plantilla.HorasPreparacion = Int32.Parse(TextBoxHorasPreparacion.Text);
            }

            bll.New(plantilla);
            bool updatePlantilla=updatePlantillaSATT(plantilla);

            if(updatePlantilla)
                Notificador.Mostrar("La nueva plantilla se ha cargado correctamente");
            else
                Notificador.Mostrar("La nueva plantilla se ha cargado correctamente, pero la actualizacion de las plantillas SATT no se ha realizado");

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    private bool updatePlantillaSATT(PlantillaEnvio plantilla)
    {
        try
        {
            ServiceAttClienteClient servicio = new ServiceAttClienteClient();
            SolicitudPlantillaEnvioWS solicitud = new SolicitudPlantillaEnvioWS();
            solicitud.Solicitud = new SolicitudPlantillaEnvio();
            solicitud.Solicitud.NombreProveedor = plantilla.nombre;
            int numdias = int.Parse(plantilla.TransitoEspania.Substring(0, 1)) + ((int.Parse(plantilla.TransitoEspania.Substring(plantilla.TransitoEspania.Length - 1, 1)) - int.Parse(plantilla.TransitoEspania.Substring(0, 1))) / 2);
            solicitud.Solicitud.NumDias = numdias + (plantilla.HorasPreparacion / 24);
            RespuestaSolicitudPlantillaWS respuesta = servicio.SATTActualizaPlantillaEnvio(solicitud);
            return respuesta.Respuesta.Exito;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

}