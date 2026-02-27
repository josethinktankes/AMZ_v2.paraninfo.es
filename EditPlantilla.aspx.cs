using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WS_Satt;

public partial class EditPlantilla : System.Web.UI.Page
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
                Response.Redirect("ListPlantillas.aspx");
            }
            else
            {
                Initialize();

                try
                {
                    PlantillaEnvioBLL bll = new PlantillaEnvioBLL();
                    PlantillaEnvio plantillla = bll.GetPlantillaEnvio(int.Parse(Request["id"]));

                    if (plantillla != null)
                    {
                        LoadPlantilla(plantillla);
                    }
                }
                catch (Exception ex)
                {
                    Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Plantilla con ID=" + Request["id"].ToString());
                }
            }
        }
    }

    protected void Initialize()
    {
        HPL_Cancel.NavigateUrl = "ListPlantillas.aspx";
    }


    private void LoadPlantilla(PlantillaEnvio plantilla)
    {
        HDN_Id.Value = plantilla.idplantilla_envio.ToString();

        TXT_PlantillaNombre.Text = plantilla.nombre;

        if (plantilla.ShippingEspania.HasValue)
        {
            TextBoxShippingEspania.Text=plantilla.ShippingEspania.Value.ToString(); ;
        }
        TextBoxTransitoEspania.Text=plantilla.TransitoEspania;
        if (plantilla.ShippingBaleares.HasValue)
        {
            TextBoxshippingBaleares.Text = plantilla.ShippingBaleares.Value.ToString(); ;
        }
        TextBoxTransitoBaleares.Text = plantilla.TransitoBaleares;
        if (plantilla.ShippingCanarias.HasValue)
        {
            TextBoxShippingCanarias.Text = plantilla.ShippingCanarias.Value.ToString(); ;
        }
        TextBoxtransitoCanarias.Text = plantilla.TransitoCanarias;
        if (plantilla.ShippingInternacional.HasValue)
        {
            TextBoxShippingInternacional.Text = plantilla.ShippingInternacional.Value.ToString(); ;
        }
        TextBoxTransitoInternacional.Text = plantilla.TransitoInternacional;
        TextBoxHorasPreparacion.Text = plantilla.HorasPreparacion.ToString(); ;
    }

    protected void LNK_SavePlantilla_Click(object sender, EventArgs e)
    {
        try
        {
            PlantillaEnvioBLL bll = new PlantillaEnvioBLL();

            PlantillaEnvio plantilla = bll.GetPlantillaEnvio(int.Parse(HDN_Id.Value));

            if (plantilla != null)
            {
                plantilla.nombre = TXT_PlantillaNombre.Text;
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
                if ((TextBoxHorasPreparacion.Text != string.Empty)&&(Int32.TryParse(TextBoxHorasPreparacion.Text,out hresult)))
                {
                    plantilla.HorasPreparacion = Int32.Parse(TextBoxHorasPreparacion.Text);
                }
                bll.Update(plantilla);
                bool updatePlantilla = updatePlantillaSATT(plantilla);

                if (updatePlantilla)
                    Notificador.Mostrar("La nueva plantilla se ha actualizado correctamente");
                else
                    Notificador.Mostrar("La nueva plantilla se ha actualizado correctamente, pero la actualizacion de las plantillas SATT no se ha realizado");

            }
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
            solicitud.Solicitud.NumDias = numdias+(plantilla.HorasPreparacion/24);
            RespuestaSolicitudPlantillaWS respuesta = servicio.SATTActualizaPlantillaEnvio(solicitud);
            return respuesta.Respuesta.Exito;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}