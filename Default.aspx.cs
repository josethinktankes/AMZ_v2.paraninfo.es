using System;
using System.Web.UI;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

public partial class Default : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }
    public User _LoginUser
    {
        get { return (User)Session["LoginUser"]; }
        set { Session["LoginUser"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        if(!Page.IsPostBack)
        {
            if (Request["error"] != null)
            {
                DIV_info.Attributes.Add("style", "color: Red;");
                LIT_acceso.Text = "Los datos introducidos no son correctos. Comunique su email a soporte@paraninfo.es para tener acceso con su cuenta habitual";
            }
            else
            {
                DIV_info.Attributes.Add("style", "color: Blue;");
                LIT_acceso.Text = "Se ha actualizado el acceso a la herramienta, las credenciales actuales dejan de funcionar, utilice su email habitual";
            }

            if (_activeUser != null)
            {
                showOptions(_activeUser);
            }
            else
            {
                if (Request["gl"] != null)
                {
                    string email = Request["eg"];
                    UserBLL bll = new UserBLL();

                    List<User> users = bll.list();
                    if (users != null)
                    {
                        User user = users.FirstOrDefault(o => o.Email == email);

                        if (user != null)
                        {
                            showOptions(user);
                        }
                        else
                        {
                            Response.Redirect("Default.aspx?error=1");
                           // Notificador.Mostrar("Los datos introducidos no son correctos. Revise su usuario y contraseña.");
                        }
                    }
                    else
                    {
                        Response.Redirect("Default.aspx?error=1");
                        //Notificador.Mostrar("Los datos introducidos no son correctos. Revise su usuario y contraseña.");
                    }
                }
                else
                {


                    //Inicializar();

                    if (Request["Error"] != null)
                    {
                        string error = Request["Error"].ToString();

                        switch (error)
                        {
                            case "no-login":
                                {
                                    Notificador.Mostrar("Está intentando acceder a una zona restringida. Introduzca sus datos de usuario para poder continuar");
                                    break;
                                }
                            case "no-roles":
                                {
                                    Notificador.Mostrar("No dispone del perfil adecuado para acceder al contenido que solicita");
                                    break;
                                }
                        }
                    }
                }
            }
        }
    }

    //private void Inicializar()
    //{
    //    TXT_Email.Text = String.Empty;
    //    TXT_Password.Text = String.Empty;

    //    TXT_Email.Focus();

    //    TXT_Password.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + LNK_Entrar.UniqueID + "','')");
    //}



    //protected void LNK_Entrar_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        UserBLL bll = new UserBLL();

    //        User user = bll.GetUser(TXT_Email.Text, TXT_Password.Text);

    //        if (user != null)
    //        {
    //            showOptions(user);
    //        }
    //        else
    //        {
    //            Notificador.Mostrar("Los datos introducidos no son correctos. Revise su usuario y contraseña.");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        Notificador.Mostrar("No ha sido posible validar sus datos de usuario (" + ex.Message + "). Por favor vuelva a intentarlo.");
    //    }
    //}

    private void showOptions(User user)
    {
        // Se obtienen las cuenta de vendedor habilitadas para el usuario
        List<Seller> enabledSellers = new SellerBLL().GetEnabledSellers(user.Id);

        if (enabledSellers == null || enabledSellers.Count == 0)
        {
            Notificador.Mostrar("El usuario no dispone de ningun cuenta de vendedor habilitada. Pongase en contacto con el administrador del sistema.");
        }
        else if (enabledSellers.Count == 1)
        {
            user.Seller = enabledSellers[0];
            Session.Add("ActiveUser", user);
            Session.Add("UserRoles", 0);

            this.Page.Response.Redirect("ListDestinations.aspx", true);
        }
        else
        {
            this._LoginUser = user;

            GRD_Sellers.DataSource = enabledSellers;
            GRD_Sellers.DataBind();

            SortedList<string, string> listFiles = new SortedList<string, string>();
            listFiles.Add("Estado importaciones", "reviseImports.aspx");
            listFiles.Add("Estado importaciones por proveedor", "reviseImportsProviders.aspx");
            listFiles.Add("Sinconización de stocks activos", "reviseStockSincronize.aspx");

            GRD_Files.DataSource = listFiles;
            GRD_Files.DataBind();

            SortedList<string, string> listProvider = new SortedList<string, string>();
            listProvider.Add("Proveedores", "ListProvidersGlobal.aspx");
            GRD_Provider.DataSource = listProvider;
            GRD_Provider.DataBind();

            SortedList<string, string> listSinli = new SortedList<string, string>();
            listSinli.Add("Ficheros SINLI", "ficherosSINLI.aspx");
            GRD_sinli.DataSource = listSinli;
            GRD_sinli.DataBind();

            SortedList<string, string> listIvas = new SortedList<string, string>();
            listIvas.Add("Relación Impuesto-Categoria", "impuestoPaisCategoria.aspx");
            listIvas.Add("Datos por pais", "impuestoPais.aspx");
            listIvas.Add("Categorias", "categoria.aspx");

            GRD_IVA.DataSource = listIvas;
            GRD_IVA.DataBind();

            SellerSPAPIRotateKeysBLL rotationbll = new SellerSPAPIRotateKeysBLL();
            List<SellerSPApiRotateKeys> listRotacion = rotationbll.List().OrderBy(o=>o.SellerId).ToList();

            GRD_Rotacion.DataSource = listRotacion;
            GRD_Rotacion.DataBind();

            SortedList<string, string> listCarriers = new SortedList<string, string>();
            listCarriers.Add("Actualizar datos ", "datosCarriers.aspx");

            GRDCarrier.DataSource = listCarriers;
            GRDCarrier.DataBind();



            // Se muestra la ventana modal con el listado de cuentas de vendedor
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "none", "$(function() { showModal(); });", true);
        }
    }

    protected void GRD_Sellers_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        int sellerID = int.Parse(e.CommandArgument.ToString());

        if (e.CommandName == "Select")
        {
            try
            {
                Seller selectedSeller = new SellerBLL().GetSeller(sellerID);

                if (selectedSeller != null)
                {
                    this._LoginUser.Seller = selectedSeller;
                    Session.Add("ActiveUser", this._LoginUser);
                    Session.Add("UserRoles", 0);

                    this.Page.Response.Redirect("ListDestinations.aspx", true);
                }
                else
                {
                    Notificador.Mostrar("Ha ocurrido un problema en el acceso a la cuenta de vendedor seleccionada");
                }
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_Sellers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Seller seller = (Seller)e.Row.DataItem;

            LinkButton LNK_Seller = (LinkButton)e.Row.FindControl("LNK_Seller");

            LNK_Seller.Text = seller.Name;
            LNK_Seller.CommandArgument = seller.Id.ToString();
        }
    }

    protected void GRD_Files_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url = e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }

    }

    protected void GRD_Files_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, string> file = (KeyValuePair<string, string>)e.Row.DataItem;

            LinkButton LNK_File = (LinkButton)e.Row.FindControl("LNK_File");

            LNK_File.Text = file.Key;
            LNK_File.CommandArgument = file.Value;
            if (file.Value == "reviseImportsProviders.aspx")
            {
                Label LBL_Alerta = (Label)e.Row.FindControl("LBL_Alerta");
                StatusProviderBLL bll = new StatusProviderBLL();
                List<StatusProvider> statusList = bll.List();
                foreach (StatusProvider status in statusList)
                {
                    if (status.RequestDate.HasValue)
                    {
                        if (status.RequestDate.Value < DateTime.Now.AddDays(-1))
                        {
                            LBL_Alerta.Attributes.Add("class", "label label-warning");
                            LBL_Alerta.ToolTip = "Mas de 1 dia sin recibir fichero en alguno de los proveedores";
                            LBL_Alerta.Text = "Revisar";
                            break;
                        }
                    }
                }
            }

        }
    }
    protected void GRD_Provider_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url= e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_sinli_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, string> sinli = (KeyValuePair<string, string>)e.Row.DataItem;

            LinkButton LNK_Sinli = (LinkButton)e.Row.FindControl("LNK_Sinli");
            LNK_Sinli.Text = sinli.Key;
            LNK_Sinli.CommandArgument = sinli.Value;
        }
    }
    protected void GRD_sinli_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url = e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_Provider_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, string> provider = (KeyValuePair<string, string>)e.Row.DataItem;

            LinkButton LNK_Proveedor = (LinkButton)e.Row.FindControl("LNK_Proveedor");
            LNK_Proveedor.Text = provider.Key;
            LNK_Proveedor.CommandArgument = provider.Value;
        }
    }
    protected void GRD_IVA_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url = e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_IVA_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, string> iva = (KeyValuePair<string, string>)e.Row.DataItem;

            LinkButton LNK_Iva = (LinkButton)e.Row.FindControl("LNK_Iva");
            LNK_Iva.Text = iva.Key;
            LNK_Iva.CommandArgument = iva.Value;
            if (iva.Value == "impuestopaisCategoria.aspx")
            {
                Label LBL_AlertaIVA = (Label)e.Row.FindControl("LBL_AlertaIVA");
                ProductDetailBLL bll = new ProductDetailBLL();
                List<string> categoriasProductos = bll.ObtenerListaDistinctCategoria();
                CategoriaBLL categoriaBLL = new CategoriaBLL();
                List<Categoria> categorias = categoriaBLL.List();
                List<string> a = categorias.Select(o => o.Nombre).ToList();
                foreach (string pendiente in categoriasProductos)
                {
                    if (!string.IsNullOrEmpty(pendiente))
                    {
                        if (!(categorias.Select(o=>o.Nombre).ToList().Contains(pendiente))&& (!(categorias.Select(o => o.NombreIngles).ToList().Contains(pendiente))))
                        {
                            LBL_AlertaIVA.Attributes.Add("class", "label label-warning");
                            LBL_AlertaIVA.ToolTip = "Existen categorias de producto sin asignar a impuesto";
                            LBL_AlertaIVA.Text = "Revisar";
                            break;
                        }
                    }
                }
            }
        }
    }

    protected void GRD_Rotacion_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url = e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRD_Rotacion_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            SellerSPApiRotateKeys dato = (SellerSPApiRotateKeys)e.Row.DataItem;

            LinkButton LNK_SellerRotacion = (LinkButton)e.Row.FindControl("LNK_SellerRotacion");

            SellerBLL sellerBll = new SellerBLL();
            Seller s = sellerBll.GetSeller(dato.SellerId);
            if (s != null)
            {
                string strName = s.Name;
                string[] array = s.Name.Split(' ');
                if (array.Count() > 1)
                    strName = array[array.Count() - 1];
                LNK_SellerRotacion.Text = string.Format("{0}", strName);
                LNK_SellerRotacion.CommandArgument = "editSeller.aspx?id="+dato.SellerId;
                if (dato.Fecha< DateTime.Now.AddDays(-60))
                {
                    Label LBL_AlertaSellerRotacion = (Label)e.Row.FindControl("LBL_AlertaSellerRotacion");
                    LBL_AlertaSellerRotacion.Attributes.Add("class", "label label-warning");
                    LBL_AlertaSellerRotacion.ToolTip = string.Format("La rotación de credenciales se realizó el {0}, la fecha límite rotación de credenciales es {1}", dato.Fecha.ToShortDateString(),dato.Fecha.AddDays(180).ToShortDateString());
                    LBL_AlertaSellerRotacion.Text = string.Format("{0}", dato.Fecha.AddDays(180).ToShortDateString());
                }
            }
        }
    }


    protected void GRDCarrier_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        string url = e.CommandArgument.ToString();

        if (e.CommandName == "Select")
        {
            try
            {
                Session.Add("ActiveUser", this._LoginUser);
                Session.Add("UserRoles", 0);
                this.Page.Response.Redirect(url, true);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
    }

    protected void GRDCarrier_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            KeyValuePair<string, string> carrier = (KeyValuePair<string, string>)e.Row.DataItem;

            LinkButton LNK_Carriers = (LinkButton)e.Row.FindControl("LNK_Carriers");
            LNK_Carriers.Text = carrier.Key;
            LNK_Carriers.CommandArgument = carrier.Value;

        }
    }


}
