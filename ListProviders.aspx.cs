using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using Newtonsoft.Json;
using AmazonRepricingClasses.Utils;

public partial class ListProviders : System.Web.UI.Page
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
            CargarFiltroBloqueado();
            Buscar(ObtenerEstadoSeleccionado(), 0);
        }
    }

    private void CargarFiltroBloqueado()
    {
         ListItem estadoItem;
        DDL_FiltroBloqueados.Items.Clear();

        estadoItem = new ListItem("Proveedores activos", "0");
        DDL_FiltroBloqueados.Items.Add(estadoItem);

        estadoItem = new ListItem("Proveedores bloqueados", "1");
        DDL_FiltroBloqueados.Items.Add(estadoItem);

        estadoItem = new ListItem("Todos los proveedores", "-1");
        DDL_FiltroBloqueados.Items.Add(estadoItem);

    }
    private int ObtenerEstadoSeleccionado()
    {
            return int.Parse(DDL_FiltroBloqueados.SelectedValue);
    }


    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {

            Buscar(ObtenerEstadoSeleccionado(), 0);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    private void Buscar(int estado, int pagina)
    {
        LoadProviders(estado);
 
    }



    private void LoadProviders(int estado)
    {
        try
        {
            ProviderBLL bll = new ProviderBLL();

            List<Provider> providers = bll.List(_activeUser.Seller.Id);
            if (providers != null && providers.Count > 0)
            {
                switch (estado)
                {
                    case 1:
                        {
                            providers = providers.Where(o => o.Blocked == true).ToList();
                            break;
                        }
                    case 0:
                        {
                            providers = providers.Where(o => o.Blocked == false).ToList();
                            break;
                        }

                }
                GRD_Providers.DataSource = providers.OrderBy(o => o.Name);
                GRD_Providers.DataBind();

                MakeAccessible(GRD_Providers);
            }
            else
            {
                Notificador.Mostrar("El vendedor no dispone de proveedores cargados en el sistema.");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Ha ocurrido un error al cargar la lista de proveedores. " + ex.Message);
        }
    }


    protected void GRD_Providers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Provider provider = (Provider)e.Row.DataItem;

            try
            {

                HyperLink HPL_ProviderName = (HyperLink)e.Row.FindControl("HPL_ProviderName");
                Label LBL_ProviderCif = (Label)e.Row.FindControl("LBL_ProviderCif");
                Label LBL_Warning = (Label)e.Row.FindControl("LBL_Warning");
                Label LBL_Commission = (Label)e.Row.FindControl("LBL_Commission");
                Label LBL_FulfillmentLatency = (Label)e.Row.FindControl("LBL_FulfillmentLatency");
                Label LBL_Plantilla = (Label)e.Row.FindControl("LBL_Plantilla");
                CheckBox CHK_IsDeposit = (CheckBox)e.Row.FindControl("CHK_IsDeposit");
                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");
                CHK_Seleccion.Attributes.Add("PROVIDERID", provider.Id.ToString());
                CHK_Seleccion.Enabled = provider.Blocked;

                if (provider.Blocked)
                {
                    CHK_Seleccion.ToolTip = "NO es posible eliminar proveedores que no esten bloqueados";
                    LBL_Warning.Text = "Bloqueado";
                }
                else
                {
                    CHK_Seleccion.Visible = false;
                }

                if (provider.Cif != string.Empty)
                {
                    LBL_ProviderCif.Text = provider.Cif;
                }

                //if (_activeUser.Seller.NotifyOrdersToExternalSystem)
                //{
                //    if (provider.Cif == string.Empty)
                //    {
                //        LBL_Warning.CssClass = "label label-warning";
                //        LBL_Warning.ToolTip = "El proveedor no dispone de CIF obligatorio para integrar los pedidos en el sistema central.";

                //    }
                //    else
                //    {
                //        LBL_Warning.Visible = false;
                //        LBL_ProviderCif.Text = provider.Cif;

                //    }
                //}
                //else
                //{
                //    LBL_Warning.Visible = false;

                //    if (provider.Cif != string.Empty)
                //    {
                //        LBL_ProviderCif.Text = provider.Cif;
                //    }
                //}

                HPL_ProviderName.Text = provider.Name;
                HPL_ProviderName.NavigateUrl = "EditProvider.aspx?id=" + provider.Id;
                LBL_FulfillmentLatency.Text = provider.FulfillmentLatency.ToString();

                if (provider.Commission.HasValue)
                {
                    LBL_Commission.Text = provider.Commission.Value.ToString() + " %";
                }

                if (provider.IsDeposit == 1)
                {
                    CHK_IsDeposit.Checked = true;
                    CHK_IsDeposit.ToolTip = "El vendedor dispone de productos en depósito de este proveedor";
                }
                if (provider.idplantilla_envio.HasValue)
                {
                    PlantillaEnvio plantilla = new PlantillaEnvioBLL().GetPlantillaEnvio(provider.idplantilla_envio.Value);
                    LBL_Plantilla.Text = plantilla.nombre;

                }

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
            int filasModificadas = BorrarFilasSeleccionadas(GRD_Providers, out exCeption);
            Buscar(ObtenerEstadoSeleccionado(), 0);

            if (filasModificadas > 0)
            {
                //CargarListado(0);
                Notificador.Mostrar("Se ha iniciado el proceso de borrado de " +filasModificadas+  " proveedor/es. Serás notificado cuando se haya completado");
            }
            else 
            {
                if(string.IsNullOrEmpty(exCeption))
                    Notificador.Mostrar("Seleccione las filas que desea borrar antes de pulsar el boton Borrar Seleccionados.");
                else
                    Notificador.Mostrar("Error al ejecutar el borrado: "+ exCeption);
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
            List<String> providersId = new List<string>();
            while (i < grid.Rows.Count)
            {
                filaCheckBox = (CheckBox)grid.Rows[i].FindControl("CHK_Seleccion");
                if (filaCheckBox.Checked)
                {
                    string PROVIDERID = filaCheckBox.Attributes["PROVIDERID"].ToString();

                    providersId.Add(PROVIDERID);
                    filasModificadas++;

                }
                i++;
            }
            DeleteProviders(providersId);
            return filasModificadas;
        }
        catch (Exception ex)
        {
            strinResult = ex.Message;
            return 0;
        }

    }

    private void DeleteProviders(List<string> providersId)
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            path = System.Configuration.ConfigurationManager.AppSettings["ProviderDeleteProcess"],
            // Argumentos pasados al proceso
            // Argumentos pasados al proceso
            args = _activeUser.Id.ToString() + " " + Configuration.GetValue("tempPath") +" "+String.Join(" ", providersId.ToArray())
    };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);
        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ProviderDeleteProcess"], strInfo, "/api/Process");

    }
}