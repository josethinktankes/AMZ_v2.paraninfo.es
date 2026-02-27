using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Collections.Specialized;

public partial class ProductPriceTracking : System.Web.UI.Page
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

            // Se comprueba que se este trabajando con alguno de los mercados disponibles
            if (_activeDestination == null)
            {
                Response.Redirect("ListDestinations.aspx");
                Response.End();
            }

            if (Request["sku"] != null)
            {
                LIT_Product.Text = Request["sku"];
                LoadProductTracking(Request["sku"]);
            }
            else
            {
                Notificador.Mostrar("Has accedido a esta pantalla de manera incorrecta. <a href='ListProducts.aspx'>Volver al listado de productos</a>.");
            }


        }
    }


    private void LoadProductTracking(string sku)
    {
        try
        {
            decimal ymax = 0;
            decimal ymin = 1000;

            




            List<ProductTracker> trackers = new ProductTrackerBLL().Search(_activeUser.Seller.Id, _activeDestination.Id, sku, DateTime.Now.AddDays(-7), DateTime.Now);

            string output = string.Empty;

            output += "new Morris.Line({";
            output += Environment.NewLine;
            output += "element: 'myfirstchart',";
            output += Environment.NewLine;
            output += "data: [";
            output += Environment.NewLine;
            if (trackers != null && trackers.Count > 1)
            {
                foreach (ProductTracker tracker in trackers)
                {
                    output += "{ hours: '" + tracker.UpdateDate.Value.ToString("yyyy-MM-dd HH:mm:ss") + "', value: '" + (tracker.SellerPrice.Value).ToString().Replace(',', '.') + "', competitorvalue: '" + tracker.DestinationPrice.ToString().Replace(',', '.') + "' },";


                    if (tracker.SellerPrice.Value >= tracker.DestinationPrice.Value)
                    {

                        if (ymax < tracker.SellerPrice.Value)
                        {
                            ymax = tracker.SellerPrice.Value;
                        }

                        if (ymin > tracker.DestinationPrice.Value)
                        {
                            ymin = tracker.DestinationPrice.Value;
                        }
                    }
                    else
                    {
                        if (ymax < tracker.DestinationPrice.Value)
                        {
                            ymax = tracker.DestinationPrice.Value;
                        }

                        if (ymin > tracker.SellerPrice.Value)
                        {
                            ymin = tracker.SellerPrice.Value;
                        }
                    }
                    
                }

                output = output.Substring(0, output.Length - 1); // quita la ultima coma
                output += Environment.NewLine;
            }

            output += "],";
            output += Environment.NewLine;
            output += "xkey: 'hours',";
            output += Environment.NewLine;
            output += "ykeys: ['value', 'competitorvalue'],";
            output += Environment.NewLine;
            output += "xLabels: '30min',";
            output += Environment.NewLine;
            output += "labels: ['Mi precio', 'Precio competencia'],";
            output += Environment.NewLine;
            output += "ymax: " + decimal.Round(ymax, 2).ToString().Replace(',','.')  + ",";
            output += Environment.NewLine;

            output += "ymin: " + decimal.Round(ymin, 2).ToString().Replace(',','.')  + ",";
            output += Environment.NewLine;
            
            output += "parseTime: false";
            output += Environment.NewLine;
            
            output += "});";
            output += Environment.NewLine;

            ScriptManager.RegisterStartupScript(LIT_Product, this.GetType(), "chart", output, true);
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error creando grafica: " + ex.Message);
        }
    }

    public override void VerifyRenderingInServerForm(Control control) { }
}