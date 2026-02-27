using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Data;
using System.Configuration;
using System.Drawing;
using Newtonsoft.Json;

public partial class ListProvidersGlobal : System.Web.UI.Page
{
    private List<serverFilesProvider> _resultados
    {
        get { return (List<serverFilesProvider>)Session["resultados"]; }

    }


    private int totalMejorPrecio;

    private int pagina = 0;
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    private SortedList<string, int> _productosMercado
    {
        get { return (SortedList<string, int>)Session["productosMercado"]; }
    }

    private Destination _activeDestination
    {
        get { return (Destination)Session["ActiveDestination"]; }
    }

    private void CargarFiltroProveedor(List<serverFilesProvider> providers)
    {
        try
        {

            DDL_FiltroProveedor.Items.Clear();

            if (providers != null && providers.Count > 0)
            {
                DDL_FiltroProveedor.DataTextField = "Name";
                DDL_FiltroProveedor.DataValueField = "Name";

                DDL_FiltroProveedor.DataSource = providers.OrderBy(o => o.Name);
                DDL_FiltroProveedor.DataBind();
            }

            DDL_FiltroProveedor.Items.Insert(0, new ListItem("Todos los proveedores", "-1"));
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error al cargar los proveedores. " + ex.Message);
        }

    }
    private string ObtenerProveedorSeleccionado()
    {
        if (DDL_FiltroProveedor.SelectedValue == "-1")
            return string.Empty;
        else
            return DDL_FiltroProveedor.SelectedValue;
    }
    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {

            string proveedor = ObtenerProveedorSeleccionado();
            Buscar(proveedor);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }
    private void Buscar(string proveedor)
    {
        string providername = string.Empty;
        providername = proveedor;
        List<serverFilesProvider> providers = findProviders(providername);
        Session["findProviders"] = providers;
        GRD_Proveedores.DataSource = (List<serverFilesProvider>)Session["findProviders"];
        GRD_Proveedores.DataBind();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //  PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);
        if (!Page.IsPostBack)
        {
            if(_productosMercado!=null)
                _productosMercado.Clear();
            if (_activeUser == null)
            {
                Response.Redirect("/Default.aspx");
            }
            else
            {
                // Se obtienen las cuenta de vendedor habilitadas para el usuario
                List<Seller> userSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id);
                foreach (Seller seller in userSellers)
                {
                    //se crea una columna por cada seller
                    BoundField test = new BoundField();
                    //test.DataField = seller.Name;
                    test.HeaderText = seller.Name;
                    GRD_Proveedores.Columns.Add(test);
                }
                Buscar(string.Empty);
                List<serverFilesProvider> providers = (List<serverFilesProvider>)Session["findProviders"];
                CargarFiltroProveedor(providers);
            }
        }
        else
        {
            GRD_Proveedores.DataSource = (List<serverFilesProvider>)Session["findProviders"];
            GRD_Proveedores.DataBind();
        }

    }
    private List<serverFilesProvider> findProviders(string providerName)
    {
        List<serverFilesProvider> providers = new List<serverFilesProvider>();
            SellerBLL sellerBll = new SellerBLL();
            List<Seller> sellers = sellerBll.GetEnabledSellers(_activeUser.Id);
            foreach (Seller seller in sellers)
            {
                //se obtiene la lista de proveedores
                List<Provider> listproviders = new List<Provider>();
                listproviders.Clear();
                if (string.IsNullOrEmpty(providerName))
                {
                    listproviders.AddRange(new ProviderBLL().List(seller.Id).ToList());
                }
                else
                {
                    Provider providerToFind = new ProviderBLL().Get(providerName, seller.Id);
                    if (providerToFind != null)
                    {
                        listproviders.Add(providerToFind);
                    }
                }
                foreach (Provider p in listproviders)
                {
                    serverFilesProvider provider = new serverFilesProvider();
                    provider.Name = p.Name;
                    if ((!providers.Any(o => o.Name == p.Name)))
                    {
                        provider.sellers.Add(seller);
                        providers.Add(provider);
                        //if (providers.Count == 10)
                        //    return providers;
                    }
                    else
                    {
                        serverFilesProvider existingProvider = providers.FirstOrDefault(o => o.Name == p.Name);
                        providers.Remove(existingProvider);
                        existingProvider.sellers.Add(seller);
                        providers.Add(existingProvider);
                        //if (providers.Count == 10)
                        //    return providers;
                    }
                }
            }
        return providers.OrderBy(o=>o.Name).ToList();
    }





    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            serverFilesProvider Provider = (serverFilesProvider)e.Row.DataItem;

            try
            {
              //  HyperLink LNK_Provider = (HyperLink)e.Row.FindControl("LNK_Provider");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_FechaCarga = (Label)e.Row.FindControl("LBL_FechaCarga");
                Label LBL_SiguienteFechaCarga = (Label)e.Row.FindControl("LBL_SiguienteFechaCarga");
                // Label LNK_ViewInformation = (Label)e.Row.FindControl("LNK_ViewInformation");
                LinkButton LNK_Bloquear =(LinkButton)e.Row.FindControl("LNK_Bloquear");
                LinkButton LNK_DesBloquear = (LinkButton)e.Row.FindControl("LNK_DesBloquear");

                //LNK_Provider.Text = status.Name;
                LBL_Provider.Text = Provider.Name;

                bool hayActivos = false;
                bool hayInActivos = false;
                List<Seller> listSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id);
                for (int i=1;i<GRD_Proveedores.Columns.Count;i++)
                {
                    BoundField column = (BoundField)GRD_Proveedores.Columns[i];
                    Seller actualSeller = listSellers.FirstOrDefault(o => o.Name == column.HeaderText);
                    if ((actualSeller != null) && (actualSeller.Blocked))
                    {
                        e.Row.Cells[i].ToolTip = "Mercado bloqueado";
                        e.Row.Cells[i].BackColor = Color.LightGray;
                    }
                    else
                    {
                        Seller sel = Provider.sellers.FirstOrDefault(o => o.Name == column.HeaderText);
                        if (sel != null)
                        {
                            Label txtInfo = (Label)e.Row.FindControl("txtInfo" + i);
                            if (txtInfo == null)
                            {
                                txtInfo = new Label();
                                txtInfo.ID = "txtInfo" + i;
                            }
                            ProviderBLL providerbll = new ProviderBLL();
                            Provider pro = providerbll.Get(Provider.Name, sel.Id);
                            if (pro.Blocked)
                            {
                                int numproducts = getProductsSeller(sel, pro);
                                if (!(numproducts > 0))
                                {
                                    txtInfo.Attributes.Add("class", "label label-info");
                                    txtInfo.Text = "Bloqueado ";
                                }
                                else
                                {
                                    txtInfo.Attributes.Add("class", "label label-important");
                                    txtInfo.ToolTip = "Proveedor inactivo con productos que tienen stock>0";
                                    txtInfo.Text = string.Format("Inactivo - {0} ", numproducts);

                                }
                                hayInActivos = true;
                            }
                            else
                            {
                                //se obtiene el numero de productos activos del proveedor en el mercado
                                // txtInfo.Attributes.Add("class", "label label-important");
                                int numproducts = getProductsSeller(sel, pro);
                                txtInfo.Text = string.Format("{0} ", numproducts.ToString());
                                hayActivos = true;
                            }
                            e.Row.Cells[i].Controls.Add(txtInfo);
                            HyperLink lnkEdit = (HyperLink)e.Row.FindControl("lnkEdit" + i);
                            if (lnkEdit == null)
                            {
                                lnkEdit = new HyperLink();
                                lnkEdit.ID = "lnkEdit" + i;
                            }
                            lnkEdit.NavigateUrl = string.Format("EditProvider.aspx?id={0}&sellerId={1}", pro.Id, pro.SellerId);
                            lnkEdit.ToolTip = "Editar proveedor";
                            lnkEdit.Attributes.Add("class", "icon-edit");
                            e.Row.Cells[i].Controls.Add(lnkEdit);

                        }
                        else
                        {
                            Label txtInfo = (Label)e.Row.FindControl("txtInfo" + i);
                            if (txtInfo == null)
                            {
                                txtInfo = new Label();
                                txtInfo.ID = "txtInfo" + i;
                            }
                            txtInfo.Text = "No existe";
                            txtInfo.ToolTip = "El proveedor no existe en el mercado";
                            txtInfo.Attributes.Add("class", "label label-warning");
                            e.Row.Cells[i].Controls.Add(txtInfo);
                        }
                    }
                }

                if (hayActivos)
                    LNK_Bloquear.Visible = true;
                else
                    LNK_Bloquear.Visible = false;
                if (hayInActivos)
                    LNK_DesBloquear.Visible = true;
                else
                    LNK_DesBloquear.Visible = false;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    private int getProductsSeller(Seller sel, Provider pro)
    {
        int numproducts;
        if ((_productosMercado!=null)&&(_productosMercado.Keys.Contains(pro.Name + sel.Name)))
        {
            numproducts = _productosMercado[sel.Name];
        }
        else
        {
            numproducts = getProductsProvider(pro);
            Session["productosMercado"] = new SortedList<string, int>();
            _productosMercado.Add(pro.Name+sel.Name, numproducts);
        }

        return numproducts;
    }

    private int getProductsProvider(Provider pro)
    {
        int result =0;
        try
        {
            //List<ProductProvider> listProducts = new ProductProviderBLL().ListByProviderWithQuantity(pro);
            //result = listProducts.Count.ToString();
            return new ProductProviderBLL().CountByProviderWithQuantity(pro);
        }
        catch (Exception ex)
        {
            result = 0;
        }
        return result;
    }

     protected void GRD_Proveedores_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string providerName = e.CommandArgument.ToString();
        chkMercados.Items.Clear();
        if (e.CommandName == "bloqueaProveedor")
        {
            try
            {
                Session["bloqueo"] = true;
                chkRecarga.Visible = false;
                MOD_titulo.Text = providerName; 
                LIT_titulomodal.Text = string.Format("Seleccione los mercados para los que desee BLOQUEAR al proveedor: ");
                List<Seller> listSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id).Where(o=>o.Blocked==false).ToList();
                foreach (Seller seller in listSellers)
                {
                    ProviderBLL providerbll = new ProviderBLL();
                    Provider pro = providerbll.Get(providerName, seller.Id);
                    if (pro != null)
                    {
                        if (!pro.Blocked)
                            chkMercados.Items.Add(new ListItem(seller.Name, seller.Id.ToString()));
                    }
                }

                foreach (ListItem item in chkMercados.Items)
                {
                    item.Selected = true;
                }

                //   this.Page.Response.Redirect(string.Format("ImportProductsForAllDestinations.aspx?Provider={0}", providerName));

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
        if (e.CommandName == "desbloqueaProveedor")
        {
            try
            {
                Session["bloqueo"] = false;
                chkRecarga.Visible = true;
                ProviderLastStatusPendingBLL recargaPendiente = new ProviderLastStatusPendingBLL();
                if (recargaPendiente.List(providerName).Count > 0)
                {
                    CHK_recargaDatos.Enabled = true;
                    CHK_recargaDatos.Checked = false;
                }
                else
                {
                    chkRecarga.Visible = false;
                }

                MOD_titulo.Text = providerName;
                LIT_titulomodal.Text = string.Format("Seleccione los mercados para los que desee DESBLOQUEAR al proveedor: ");
                List<Seller> listSellers = new SellerBLL().GetEnabledSellers(_activeUser.Id).Where(o => o.Blocked == false).ToList();
                foreach (Seller seller in listSellers)
                {
                    ProviderBLL providerbll = new ProviderBLL();
                    Provider pro = providerbll.Get(providerName, seller.Id);
                    if (pro != null)
                    {
                        if (pro.Blocked)
                            chkMercados.Items.Add(new ListItem(seller.Name, seller.Id.ToString()));
                    }
                }

                foreach (ListItem item in chkMercados.Items)
                {
                    item.Selected = true;
                }

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);

            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void btnActualizarClick(object sender, EventArgs e)
    {
        try
        {
            List<string> sellers = new List<string>();
            for (int i = 0; i < chkMercados.Items.Count; i++)
            {
                if (chkMercados.Items[i].Selected)
                {
                    sellers.Add(chkMercados.Items[i].Value);
                }
            }
            if (sellers.Count > 0)
            {
                if ((bool)Session["bloqueo"])
                {
                    BlockProvider(MOD_titulo.Text, sellers);
                }
                else
                {
                    UnBlockProvider(MOD_titulo.Text, sellers);
                }
            }
            else
            {
                Notificador.Mostrar("No hay seleccinado ningun mercado, seleccione alguno antes de actualizar");
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    private void BlockProvider(string provider, List<string> sellers)
    {
        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            path = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"],
            // Argumentos pasados al proceso
            // Argumentos pasados al proceso
            args = "\"" + provider + "\" " + _activeUser.Id.ToString() + " " + AmazonRepricingClasses.Utils.Configuration.GetValue("tempPath")+ " "+ string.Join(";", sellers)
    };

        // Envía la petición
        string strInfo = JsonConvert.SerializeObject(info);
        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ProviderBlockProcess"], strInfo, "/api/Process");
        string namesellers = string.Empty;
        for (int i = 0; i < chkMercados.Items.Count; i++)
        {
            if (chkMercados.Items[i].Selected)
            {
                namesellers = namesellers + " "+(chkMercados.Items[i].Text);
            }
        }
        Notificador.Mostrar(string.Format("Se ha iniciado el proceso de bloqueo del proveedor en mercado/s {0}. Serás notificado cuando se haya completado", namesellers));


    }
    private void UnBlockProvider(string provider, List<string> sellers)
    {
        try
        {
            //se eliminan los datos de las ultimas cargas
            ProviderLastStatusBLL bll = new ProviderLastStatusBLL();
            bll.DeleteProvider(provider);
        }
        catch (Exception ex) { }

        //se activan los mercados
        string namesellers = string.Empty;
        for (int i = 0; i < chkMercados.Items.Count; i++)
        {
            if (chkMercados.Items[i].Selected)
            {
                namesellers = namesellers + " " + (chkMercados.Items[i].Text);
            }
        }

        if (CHK_recargaDatos.Visible && CHK_recargaDatos.Checked)
        {
            // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
            string proc = @"C:\Procesos\AMZ\AMZProviderUnBlocking\AMZProviderUnBlocking.exe";// System.Configuration.ConfigurationManager.AppSettings["ProviderUnBlockProcess"];
            var info = new
            {
                path = proc,
                // Argumentos pasados al proceso
                // Argumentos pasados al proceso
                args = "\"" + provider + "\" " + _activeUser.Id.ToString() + " " + AmazonRepricingClasses.Utils.Configuration.GetValue("tempPath") + " " + string.Join(";", sellers)
            };

            // Envía la petición
            string strInfo = JsonConvert.SerializeObject(info);

            Utils.LaunchProcess(proc, strInfo, "/api/Process");
            Notificador.Mostrar(string.Format("Se ha iniciado el proceso de desbloqueo del proveedor en mercado/s {0}. Serás notificado cuando se haya completado", namesellers));

        }
        else //solo es necesario marcar como no bloqueado
        {
            ProviderBLL providerBll = new ProviderBLL();
            foreach (string strSeller in sellers)
            {
                Provider p = providerBll.Get(MOD_titulo.Text, Convert.ToInt32(strSeller));
                if (p != null)
                {
                    p.Blocked = false;            // Pasa el proveedor a bloqueado
                    providerBll.Update(p);       // Lo actualiza            

                }
            }
            Response.Redirect("ListProvidersGlobal.aspx");
            //Notificador.Mostrar(string.Format("Se ha realizado el proceso de desbloqueo del proveedor en mercado/s {0}.", namesellers));
        }
    }



}