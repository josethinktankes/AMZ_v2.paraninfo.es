using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using Newtonsoft.Json;
using productInformationLibrary.BLL;
using productInformationLibrary.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ErrorHandler : Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    private Destination _activeDestination
    {
        get { return (Destination)Session["ActiveDestination"]; }
    }

    private Product _currentProduct;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            if (Request["sku"] != null)
            {

                _currentProduct = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).Get(Request["sku"]);

                if (_currentProduct != null)
                {
                    CargarListadoPropiedades(_currentProduct);
                    LIT_Product.Text = string.Format("({0}) {1}", _currentProduct.Sku, _currentProduct.Detail.Name);
                    LoadInformation(_currentProduct);
                    LoadProductType();
                    if (ObtenerErrorSeleccionado() == 0)
                    {
                        frm_Publicar.Visible = false;
                        BTN_Publicar.Visible = false;
                    }


                    //CargarProveedores(_currentProduct.Sku);
                }
                else
                {
                    Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
                }
            }
            else
            {
                Notificador.Mostrar("Has accedido a esta pantalla de manera incorrecta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
            }


        }
        else
        {
            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            if (Request["sku"] != null)
            {

                _currentProduct = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).Get(Request["sku"]);

                if (_currentProduct != null)
                {
                    CargarListadoPropiedades(_currentProduct);
                }
                else
                {
                    Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
                }
            }
            else
            {
                Notificador.Mostrar("Has accedido a esta pantalla de manera incorrecta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
            }

        }

    }

    private int ObtenerErrorSeleccionado()
    {
        int SelectedError;
        if (int.TryParse(String.Format("{0}", Session["SelectedError"]), out SelectedError))
        {
            return SelectedError;
        }
        else
        {
            Session.Add("SelectedError", Constants.ProductErrors.ALL);
            return Constants.ProductErrors.ALL;
        }
    }


    private void CargarListadoPropiedades(Product product)
    {
        //CargarProveedores(_currentProduct.Sku);
        string typeFeed = Constants.APIFeed_Product_Type._POST_PRODUCT_DATA_;
        try
        {
            Seller selectedSeller = new SellerBLL().GetSeller(_activeDestination.SellerID);

            if (selectedSeller != null)
            {
                AmazonApiFeedBLL apiFeed = new AmazonApiFeedBLL(selectedSeller, _activeDestination, typeFeed);
                createProperties(apiFeed.listPropertiesToFeed, product);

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

    private void createProperties(List<string> listPropertiesToFeed, Product product)
    {

        // Assert.IsNotNull(foundControl);
        foreach (string property in listPropertiesToFeed)
        {
           // Panel dynamicPanel = new Panel();
            Label LabelName = new Label();
            LabelName.CssClass = "control-label";
            LabelName.Text = property;
            TextBox TextBoxPropiedad = new TextBox();
            TextBoxPropiedad.CssClass = "input-xlarge";
            TextBoxPropiedad.ID = "TXT_" + property;
            TextBoxPropiedad.Attributes.Add("runat","server");

            Label LabelPropiedad = new Label();
            LabelPropiedad.CssClass = "add-on";
            LabelPropiedad.Text = getProductProperty(product, property);
            Label LabelAyuda = new Label();
            LabelAyuda.CssClass = "help-block";
            LabelAyuda.Text = " "; //getProductProperty(product, property);
                                   //LabelAyuda.Text = getProductProperty(product, property);
                                   //Literal LiteralAyuda = new Literal();
                                   //LiteralAyuda.Text = "<span class=\"help-block\">" + getProductProperty(product, property) + "</span>";

            divProperties.Controls.Add(LabelName);
            divProperties.Controls.Add(TextBoxPropiedad);
            divProperties.Controls.Add(LabelPropiedad);
            divProperties.Controls.Add(LabelAyuda);
            //divProperties.Controls.Add(LiteralAyuda);

            //myPanel.Controls.Add(textField);

        }

    }

    private string getProductProperty(Product product, string property)
    {
        string result = string.Empty;
        AMZPropertyBLL amzPropertyBll = new AMZPropertyBLL();
        try
        {
            AMZPropertyDTO amzproperty = amzPropertyBll.GetProperty(property);
            //no existe mapeo, se accede directamente a la propiedad
            if (amzproperty == null)
            {
                if ((product.GetType().GetProperty(property, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance) != null) && (product.GetType().GetProperty(property, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(product, null) != null))
                {
                    result=product.GetType().GetProperty(property, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(product, null).ToString();
                }
            }
            else //existe mapeo, la traduccion no es directa, se busca el nombre de la propiedad correcta
            {
                //si es una proiedad de producto
                if (string.IsNullOrEmpty(amzproperty.OBJECTNAME))
                {
                    if ((product.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance) != null) && (product.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(product, null) != null))
                    {
                        result=product.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(product, null).ToString();
                    }
                }
                //si es una proiedad de detail
                else
                {
                    if ((product.GetType().GetProperty(amzproperty.OBJECTNAME, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance) != null))
                    {
                        ProductDetail obj = (ProductDetail)product.GetType().GetProperty(amzproperty.OBJECTNAME, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(product, null);
                        // Object Detail = obj.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(obj, null);
                        if ((obj.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance) != null) && (obj.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(obj, null) != null))
                            result=obj.GetType().GetProperty(amzproperty.AMZ, System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(obj, null).ToString();
                    }
                }
            }

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
        return result;
    }

    private void LoadInformation(Product product)
    {

        Provider productProvider = new ProviderBLL().Get(product.Detail.ProviderID.Value);

        ProductPriceResumeBLL productPriceResumeBLL = new ProductPriceResumeBLL();


        ProductPriceResume productPriceResume = productPriceResumeBLL.Calculate(product, _activeDestination);

        //LIT_Provider.Text = string.Format("{0} - {1} % de comisión", productProvider.Name, productProvider.Commission.HasValue ? productProvider.Commission.Value.ToString() : "0,00");

        //LIT_ProviderComissionAmount.Text = productPriceResume.ProductMaxPrice.ProductCommissionAmount.ToString();
        //LIT_MinProviderComissionAmount.Text = productPriceResume.ProductMinPrice.ProductCommissionAmount.ToString();

        //LIT_ProviderComissionAmountCurrency.Text = _activeUser.Seller.Currency;
        //LIT_MinProviderComissionAmountCurrency.Text = _activeUser.Seller.Currency;

        //// Product
        //LIT_Price.Text = productPriceResume.ProductMaxPrice.ProductAmount.ToString();
        //LIT_PriceCurrency.Text = _activeUser.Seller.Currency;

        //LIT_MinPrice.Text = productPriceResume.ProductMinPrice.ProductAmount.ToString();
        //LIT_MinPriceCurrency.Text = _activeUser.Seller.Currency;


        //// Product TAX
        //LIT_TaxAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductTaxAmount, 2).ToString();
        //LIT_MinTaxAmount.Text = decimal.Round(productPriceResume.ProductMinPrice.ProductTaxAmount, 2).ToString();

        //if (_activeDestination.ApplyTax)
        //{
        //    LIT_Tax.Text = string.Format("El mercado {0} aplica impuestos y el producto soporta un {1} % ", _activeDestination.Name, _currentProduct.Detail.Tax);
        //}
        //else
        //{
        //    LIT_Tax.Text = string.Format("El mercado {0} NO aplica impuestos", _activeDestination.Name);
        //}

        //LIT_TaxAmountCurrency.Text = _activeUser.Seller.Currency;
        //LIT_MinTaxAmountCurrency.Text = _activeUser.Seller.Currency;



        //// LowPriceLimitPercent
        //LIT_LowPriceLimitPercentAmount.Text = decimal.Round(productPriceResume.ProductMaxPrice.ProductDiscountAmount, 2).ToString();
        //LIT_MinLowPriceLimitPercentAmount.Text = "- " + decimal.Round(productPriceResume.ProductMinPrice.ProductDiscountAmount, 2).ToString();

        //if (_activeDestination.ApplyDefaultLowPriceLimitPercent)
        //{
        //    LIT_LowPriceLimitPercent.Text = string.Format("El mercado {0} proporciona un {1}% de dto. fijo a todos los productos", _activeDestination.Name, _activeDestination.DefaultLowPriceLimitPercent.Value);
        //}
        //else
        //{
        //    LIT_LowPriceLimitPercent.Text = string.Format("El proveedor {0} proporciona un {1}% de dto. aplicable", productProvider.Name, _currentProduct.Detail.LowPriceLimitPercent.Value);
        //}


        //LIT_LowPriceLimitPercentAmountCurrency.Text = _activeUser.Seller.Currency;
        //LIT_MinLowPriceLimitPercentAmountCurrency.Text = _activeUser.Seller.Currency;

        //Error
        AmazonRepricingClasses.BLL.ProductBLL productBLL = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination);
        string ErrorCode = productBLL.FindNumError(product.AmazonResponseError, Constants.ProductErrors.ERROR);
        LIT_CodeError.Text = string.Format("{0}", ErrorCode);
        LIT_ResponseError.Text = string.Format("{0}", product.AmazonResponseError);
        LIT_LAstProcessing.Text = string.Format("{0}", product.LastProcessingDate);
        //LIT_Descripcion.Text=string.Format("{0}", product.Detail.Description);

        ProductProviderBLL bll = new ProductProviderBLL();
        List<ProductProvider> resultados = bll.ListBySku(_activeUser.Seller.Id, product.Sku);

        //List<string> proveedoresBLoqueados = new List<string>();
        //List<string> proveedoresNoBLoqueados = new List<string>();
        //foreach (ProductProvider pp in resultados)
        //{
        //    ProviderBLL providerBll = new ProviderBLL();
        //    Provider provider = providerBll.Get(pp.ProviderId);
        //    if (provider.Blocked)
        //    {
        //        proveedoresBLoqueados.Add(provider.Name);
        //    }
        //    else
        //    {
        //        proveedoresNoBLoqueados.Add(provider.Name);
        //    }
        //}

        //LIT_BlockedProvider.Text = string.Join(",", proveedoresBLoqueados.ToArray());
        //LIT_ActiveProvider.Text = string.Join(",", proveedoresNoBLoqueados.ToArray());

        LIT_BlockedProvider.Text= string.Join(",", resultados.Where(z=>z.IsActive==AmazonRepricingClasses.Utils.Constants.BlockedStates.INACTIVE).Select(z=>z.Provider).ToArray());
        LIT_ActiveProvider.Text = string.Join(",", resultados.Where(z => z.IsActive == AmazonRepricingClasses.Utils.Constants.BlockedStates.ACTIVE).Select(z => z.Provider).ToArray());


        //ErrorsBLL errorBLL = new ErrorsBLL();
        //ErrorsDTO error = errorBLL.Get(ErrorCode);
        //{
        //    if ((error != null) && ((error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION)))
        //    {
        //        LIT_CodeError.Text = string.Format("{0}", error.CODE);
        //    }
        //}


    }


    protected void Reflection(ProductPriceResume resume)
    {
        Type t = resume.ProductMinPrice.GetType();
        System.Reflection.PropertyInfo[] properties = t.GetProperties();

        string output = string.Empty;

        output = "<table>";

        foreach (System.Reflection.PropertyInfo p in properties)
        {
            output += string.Format("<tr><td>{0}</td><td>{1}</td></tr>", p.Name, p.GetValue(resume.ProductMinPrice, null).ToString());


        }

        output += "</table>";


        Response.Write(output);
        Response.End();
    }

    protected void DDL_ProductType_SelectedIndexChanged(object sender, EventArgs e)
    {
        //DestinationBLL destinationBLL = new DestinationBLL();

        //Destination activeDestination = destinationBLL.Get(int.Parse(DDL_ProductType.SelectedValue));

    }
    private void LoadProductType()
    {
        try
        {
            DestinationBLL bll = new DestinationBLL();

            List<string> types = new List<string>(); //bll.List(_activeUser.Seller.Id);
            types.Add("Books");
            types.Add("Other");

            //DDL_ProductType.DataValueField = "Id";
            //DDL_ProductType.DataTextField = "Name";

            //DDL_ProductType.DataSource = types;
            //DDL_ProductType.DataBind();

            //DDL_ProductType.SelectedValue = types.First();
        }
        catch (Exception ex)
        {

        }
    }


    protected void GRD_Proveedores_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ProductProvider provider = (ProductProvider)e.Row.DataItem;

            try
            {

                Label LBL_Sku = (Label)e.Row.FindControl("LBL_Sku");
                //Label LBL_SellerID = (Label)e.Row.FindControl("LBL_SellerID");
                //Label LBL_ProviderID = (Label)e.Row.FindControl("LBL_ProviderID");
                Label LBL_LowPriceLlimitPercet = (Label)e.Row.FindControl("LBL_LowPriceLlimitPercet");
                Label LBL_Quantity = (Label)e.Row.FindControl("LBL_Quantity");
                //Label LBL_CreationDate = (Label)e.Row.FindControl("LBL_CreationDate");
                Label LBL_LastModifcationDate = (Label)e.Row.FindControl("LBL_LastModifcationDate");
                Label LBL_Provider = (Label)e.Row.FindControl("LBL_Provider");
                Label LBL_Price = (Label)e.Row.FindControl("LBL_Price");
                Label LBL_Tax = (Label)e.Row.FindControl("LBL_Tax");
                Label LBL_Weight = (Label)e.Row.FindControl("LBL_Weight");




                CheckBox CHK_Seleccion = (CheckBox)e.Row.FindControl("CHK_Seleccion");

                LBL_Sku.Text = provider.Sku;
                //LBL_SellerID.Text = provider.SellerId.ToString();
                //LBL_ProviderID.Text = provider.ProviderId.ToString();
                LBL_LowPriceLlimitPercet.Text = provider.LowPriceLimitPercent.ToString();
                LBL_Quantity.Text = provider.Quantity.ToString();
                //LBL_CreationDate.Text = provider.CreationDate.ToString();
                LBL_LastModifcationDate.Text = provider.LastModificationDate.ToString();
                LBL_Provider.Text = provider.Provider;
                LBL_Price.Text = provider.Price.ToString();
                LBL_Tax.Text = provider.Tax.ToString();
                LBL_Weight.Text = provider.Weight.ToString();
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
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


    private void ActivarCheckBoxSeleccionarFilas(GridView grd)
    {
        //if (grd.Rows.Count > 0)
        //{
        //    ArrayList ArrayValues = new ArrayList();
        //    CheckBox cbHeader = new CheckBox();
        //    cbHeader = (CheckBox)grd.HeaderRow.FindControl("CHK_SeleccionTotal");
        //    ArrayValues.Add(String.Concat("'", cbHeader.ClientID, "'"));
        //    cbHeader.Attributes.Add("onClick", "ChangeAllCheckBoxStates(this.checked);");
        //    int i = 0;
        //    while (i < grd.Rows.Count)
        //    {
        //        CheckBox cbItem = new CheckBox();
        //        cbItem = (CheckBox)grd.Rows[i].FindControl("CHK_Seleccion");
        //        cbItem.Attributes.Add("onClick", " ChangeHeaderState();");
        //        ArrayValues.Add(String.Concat("'", cbItem.ClientID, "'"));
        //        i++;
        //    }
        //    string[] values = (string[])ArrayValues.ToArray(typeof(string));
        //    LBL_FilasSeleccionadas.Text = "<script type=\"text/javascript\">" + Environment.NewLine + "<!--" + Environment.NewLine + String.Concat("var CheckBoxIDs = new Array(", String.Join(",", values), ");") + Environment.NewLine + "// -->" + Environment.NewLine + "</script>";
        //}
    }

    protected void BTN_Publicar_Click(object sender, EventArgs e)
    {
        ErrorsBLL errorBLL = new ErrorsBLL();
        ErrorsDTO error = errorBLL.Get(LIT_CodeError.Text);
        if ((error != null) && (error.Type == productInformationLibrary.Utilities.Constant.TypeErrors.IMPOSSIBLESOLUTION))
        {
            Notificador.Mostrar("Los Errores de tipo " + error.CODE + " no son Solucionables, [" + error.DESCRIPCION + "]");
        }
        else
        {
            if (ObtenerErrorSeleccionado() == Constants.ProductErrors.WARNING)
            {
                Notificador.Mostrar("Los Errores de tipo WARNING no son Solucionables");
            }
            else
            {
                if (LIT_CodeError.Text == "Unknow code")
                {
                    Notificador.Mostrar("Los Errores sin codigo asociado no son Solucionables");
                }
                else
                {
                    RealizaPublicacion();
                }
            }
        }
    }



    private void RealizaPublicacion()
    {
        CompleteProductModifyManualBLL manualModifyBLL = new CompleteProductModifyManualBLL();
        _currentProduct = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).Get(Request["sku"]);
        int numExecution = 1;
        try
        {
            numExecution = manualModifyBLL.GetMaxExecution() + 1;
        }
        catch
        {
            //evita errores de null
        }
        List<string> skus = new List<string>();
        if (_currentProduct != null)
        {
            skus.Add(_currentProduct.Sku);
            string typeFeed = Constants.APIFeed_Product_Type._POST_PRODUCT_DATA_;
            Seller selectedSeller = new SellerBLL().GetSeller(_activeDestination.SellerID);
            AmazonApiFeedBLL apiFeed = new AmazonApiFeedBLL(selectedSeller, _activeDestination, typeFeed);
            foreach (string property in apiFeed.listPropertiesToFeed)
            {
                try
                {
                    var textBoxs = FindControls<TextBox>(this.Controls);
                    foreach (TextBox tb in textBoxs)
                    {
                        if ((tb.ID == "TXT_" + property) && (tb.Text.Length > 0))
                        {
                            CompleteProductModifyManualDTO modifyToFeed = new CompleteProductModifyManualDTO();
                            modifyToFeed.idSKU = _currentProduct.Sku;
                            modifyToFeed.Property = property;
                            modifyToFeed.sellerId = selectedSeller.Id;
                            modifyToFeed.destinationId = _activeDestination.Id;
                            modifyToFeed.FechaActualizacion = DateTime.Now;
                            if (_currentProduct.Detail.ASIN != null)
                                modifyToFeed.idASIN = _currentProduct.Detail.ASIN;
                            else
                                modifyToFeed.idASIN = string.Empty;
                            //Notificador.Mostrar("Control no localizado " + "TXT_" + property);
                            modifyToFeed.value = tb.Text;
                            modifyToFeed.execution = numExecution;
                            manualModifyBLL.New(modifyToFeed);
                            break;
                        }
                    }



                }
                catch (Exception ex)
                {
                    Notificador.Mostrar("Control no localizado " + "TXT_" + property);
                }
            }
            //SimulateCallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.GenFeed.ToString(), numExecution.ToString());
            CallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.GenFeed.ToString(), numExecution.ToString());
            Notificador.Mostrar("Se ha registrado correctamente la solicitud. Una vez haya finalizado su tratamiento se le enviará un correo con el resultado.");
        }
        else
        {
            Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
        }
    }

    public IList<Control> FindControls<FindType>(ControlCollection root)
    {
        Type toFind = typeof(FindType);
        List<Control> controls = new List<Control>();
        if (root != null && root.Count > 0)
        {
            foreach (Control control in root)
            {
                if (control != null && (toFind.IsAssignableFrom(control.GetType())))
                {
                    controls.Add(control);
                }
                if (control != null)
                {
                    controls.AddRange(FindControls<FindType>(control.Controls));
                }
            }
        }
        return controls;
    }

    protected void BTN_GetProperties_Click(object sender, EventArgs e)
    {
        _currentProduct = new AmazonRepricingClasses.BLL.ProductBLL(_activeUser.Seller, _activeDestination).Get(Request["sku"]);

        if (_currentProduct != null)
        {
            List<string> skus = new List<string>();
            skus.Add(_currentProduct.Sku);
            //SimulateCallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.GetProperties.ToString(), string.Empty);
            CallErrorHandler(skus, productInformationLibrary.Utilities.Constant.TypeProcess.GetProperties.ToString(), string.Empty);
            Notificador.Mostrar("Se ha registrado correctamente la solicitud. Una vez haya finalizado su tratamiento se le enviará un correo con el resultado.");
        }
        else
        {
            Notificador.Mostrar("El producto solicitado no esta disponible en la herramienta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
        }

    }


    private void SimulateCallErrorHandler(List<string> skus, string typeProcess, string ExecManualNumber)
    {
        //llamada a proceso 
        //Parametros
        //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
        //ExecManualNumber                      1 
        //SellerID                              2
        //destinationID                         9
        //userID                                9
        //string list (eans) seleccionados      0033674403105

        string readAWSOption = "1";
        string updateAWSOption = "0";


        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            // Nombre de la tarea que ejecuta el proceso
            //name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockTask"],

            path = System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],

            // Argumentos pasados al proceso
            args =
                //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
                "\"" + typeProcess + "\" " +
                //ExecManualNumber                      1    Solo necesaria si el tipo de procesamiento es 1
                "\"" + ExecManualNumber + "\" " +
                //BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
                "\""+readAWSOption+"\" " +
                //GETINFORMATION = 0,UPDATEINFORMATION = 1
                "\""+ updateAWSOption + "\" " +
                //SellerID                              2
                "\"" + _activeDestination.SellerID.ToString() + "\" " +
                //destinationID                         9
                "\"" + _activeDestination.Id.ToString() + "\" " +
                //userID                                9
                "\"" + _activeUser.Id.ToString() + "\" " +
                //se añade al final la lista de skus
                "\"" + string.Join("\" \"", skus.ToArray()) + "\" "
        };

        string strInfo = JsonConvert.SerializeObject(info);

        Utils.SimulateLaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],strInfo, "/api/Process", typeProcess, ExecManualNumber, _activeDestination.SellerID, _activeDestination.Id, _activeUser.Id, skus, readAWSOption, updateAWSOption);
    }

    /// <summary>
    /// Lanza el proceso de tratamiento de errores mediante una petición HTTP al servicio REST de control
    /// </summary>
    /// <param name="skus"></param>
    /// <param name="typeProcess">Tipo de procesamiento a realizar:   ErrorHandler = 0;  public const int GenFeed = 1;   public const int GetProperties = 2;</param>
    /// <param name="ExecManualNumber">Id de ejecucion manual solo se utiliza si type process=GenFeed = 1</param>
    private void CallErrorHandler(List<string> skus, string typeProcess, string ExecManualNumber)
    {
        //llamada a proceso 
        //Parametros
        //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
        //ExecManualNumber                      1 
        //SellerID                              2
        //destinationID                         9
        //userID                                9
        //string list (eans) seleccionados      0033674403105
        string readAWSOption = "1";
        string updateAWSOption = "0";


        // Cuerpo del mensaje HTTP a enviar para lanzar el proceso
        var info = new
        {
            // Nombre de la tarea que ejecuta el proceso
            //name = System.Configuration.ConfigurationManager.AppSettings["ProviderBlockTask"],

            path = System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],


            // Argumentos pasados al proceso
            args =
                //TypeProcess                           0 solucionarerrores,1 generafeed, 2  getProperties
                "\"" + typeProcess + "\" " +
                //ExecManualNumber                      1    Solo necesaria si el tipo de procesamiento es 1
                "\"" + ExecManualNumber + "\" " +
                //BBDD_COMPLETE = 0,BOTH_COMPLETE = 1,AWS_COMPLETE = 2,BBDD_PROPERTIES = 3,BOTH_PROPERTIES = 4,AWS_PROPERTIES = 5,
                "\"" + readAWSOption + "\" " +
                //GETINFORMATION = 0,UPDATEINFORMATION = 1
                "\"" + updateAWSOption + "\" " +
                //SellerID                              2
                "\"" + _activeDestination.SellerID.ToString() + "\" " +
                //destinationID                         9
                "\"" + _activeDestination.Id.ToString() + "\" " +
                //userID                                9
                "\"" + _activeUser.Id.ToString() + "\" " +
                //se añade al final la lista de skus
                "\"" + string.Join("\" \"", skus.ToArray()) + "\" "
        };
        string strInfo = JsonConvert.SerializeObject(info);

        Utils.LaunchProcess(System.Configuration.ConfigurationManager.AppSettings["ErrorHandlerProcess"],strInfo, "/api/Process");
    }

  

}



