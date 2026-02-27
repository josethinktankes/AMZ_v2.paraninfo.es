using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WS_Satt;

public partial class ListPlantillas : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    private Destination _activeDestination
    {
        get { return (Destination)Session["ActiveDestination"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            LoadPlantillas();
        }
    }

    private void LoadPlantillas()
    {
        try
        {
            PlantillaEnvioBLL  bll = new PlantillaEnvioBLL();

            List<PlantillaEnvio> plantillas = bll.List();
            if (plantillas != null && plantillas.Count > 0)
            {
                GRD_Plantillas.DataSource = plantillas.OrderBy(o => o.nombre);
                GRD_Plantillas.DataBind();

                MakeAccessible(GRD_Plantillas);
            }
            else
            {
                Notificador.Mostrar("El vendedor no dispone de plantillas de envio cargadas en el sistema.");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Ha ocurrido un error al cargar la lista de plantillas. " + ex.Message);
        }
    }


    protected void GRD_Plantillas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            PlantillaEnvio plantilla = (PlantillaEnvio)e.Row.DataItem;

            try
            {

                HyperLink HPL_PlantillaNombre = (HyperLink)e.Row.FindControl("HPL_PlantillaNombre");
                Label LBL_ShippingEspania = (Label)e.Row.FindControl("LBL_ShippingEspania");
                Label LBL_TransitoEspania = (Label)e.Row.FindControl("LBL_TransitoEspania");
                Label LBL_ShippingBaleares = (Label)e.Row.FindControl("LBL_ShippingBaleares");
                Label LBL_TransitoBaleares = (Label)e.Row.FindControl("LBL_TransitoBaleares");
                Label LBL_ShippingCanarias = (Label)e.Row.FindControl("LBL_ShippingCanarias");
                Label LBL_TransitoCanarias = (Label)e.Row.FindControl("LBL_TransitoCanarias");
                Label LBL_ShippingInternacional = (Label)e.Row.FindControl("LBL_ShippingInternacional");
                Label LBL_TransitoInternacional = (Label)e.Row.FindControl("LBL_TransitoInternacional");
                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("PLANTILLAID", plantilla.idplantilla_envio.ToString());


                HPL_PlantillaNombre.Text = plantilla.nombre;
                HPL_PlantillaNombre.NavigateUrl = "EditPlantilla.aspx?id=" + plantilla.idplantilla_envio.ToString();

                if (plantilla.ShippingEspania.HasValue)
                {
                    LBL_ShippingEspania.Text = plantilla.ShippingEspania.Value.ToString();
                }
                LBL_TransitoEspania.Text = plantilla.TransitoEspania;

                if (plantilla.ShippingBaleares.HasValue)
                {
                    LBL_ShippingBaleares.Text = plantilla.ShippingBaleares.Value.ToString();
                }
                LBL_TransitoBaleares.Text = plantilla.TransitoBaleares;
                if (plantilla.ShippingCanarias.HasValue)
                {
                    LBL_ShippingCanarias.Text = plantilla.ShippingCanarias.Value.ToString();
                }
                LBL_TransitoCanarias.Text = plantilla.TransitoCanarias;
                if (plantilla.ShippingInternacional.HasValue)
                {
                    LBL_ShippingInternacional.Text = plantilla.ShippingInternacional.Value.ToString();
                }
                LBL_TransitoInternacional.Text = plantilla.TransitoInternacional;

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }


    private void MakeAccessible(GridView grid)
    {
        if (grid.Rows.Count > 0)
        {
            //This replaces <td> with <th> and adds the scope attribute
            grid.UseAccessibleHeader = true;

            //This will add the <thead> and <tbody> elements
            grid.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }

    protected void BTN_Eliminar_Click(object sender, EventArgs e)
    {
        try
        {
            string exCeption = string.Empty;
            int filasModificadas = BorrarFilasSeleccionadas(GRD_Plantillas, out exCeption);
            LoadPlantillas();

            if (filasModificadas <= 0)
            {
                 if (string.IsNullOrEmpty(exCeption))
                    Notificador.Mostrar("Seleccione las filas que desea borrar antes de pulsar el boton Borrar Seleccionados.");
                else
                    Notificador.Mostrar("Error al ejecutar el borrado: " + exCeption);
            }

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    private int BorrarFilasSeleccionadas(GridView grid, out string strinResult)
    {
        try
        {
            strinResult = string.Empty;
            CheckBox filaCheckBox = new CheckBox();
            int i = 0;
            int filasModificadas = 0;
            List<String> plantillasId = new List<string>();
            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string PLANTILLAID = filaCheckBox.Attributes["PLANTILLAID"].ToString();

                    plantillasId.Add(PLANTILLAID);
                    filasModificadas++;

                }
                i++;
            }
            DeletePlantillas(plantillasId);
            return filasModificadas;
        }
        catch (Exception ex)
        {
            strinResult = ex.Message;
            return 0;
        }

    }

    private void DeletePlantillas(List<string> plantillasId)
    {

        PlantillaEnvioBLL bll = new PlantillaEnvioBLL();
        foreach (string id in plantillasId)
        {
            updatePlantillaSATT(int.Parse(id));
            bll.Delete(int.Parse(id));
        }
    }
    private void updatePlantillaSATT(int plantillaId)
    {
        try
        {

            PlantillaEnvio plantilla = new PlantillaEnvioBLL().GetPlantillaEnvio(plantillaId);
            if (plantilla != null)
            {
                ServiceAttClienteClient servicio = new ServiceAttClienteClient();
                SolicitudPlantillaEnvioWS solicitud = new SolicitudPlantillaEnvioWS();
                solicitud.Solicitud = new SolicitudPlantillaEnvio();
                solicitud.Solicitud.NombreProveedor = plantilla.nombre;
                //se deja el tiempo de entrega por defecto
                int numdias = 6;// int.Parse(plantilla.TransitoEspania.Substring(0, 1)) + ((int.Parse(plantilla.TransitoEspania.Substring(plantilla.TransitoEspania.Length - 1, 1)) - int.Parse(plantilla.TransitoEspania.Substring(0, 1))) / 2);
                solicitud.Solicitud.NumDias = numdias;
                RespuestaSolicitudPlantillaWS respuesta = servicio.SATTActualizaPlantillaEnvio(solicitud);
                //return respuesta.Respuesta.Exito;

            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

}