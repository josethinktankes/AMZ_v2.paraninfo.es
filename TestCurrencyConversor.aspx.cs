using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

public partial class TestCurrencyConversor : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void LNK_Convert_Click(object sender, EventArgs e)
    {
        try
        {
            WebClient web = new WebClient();
            string url = string.Format("http://www.webservicex.net/currencyconvertor.asmx/ConversionRate?FromCurrency={0}&ToCurrency={1}", TXT_FromCurrency.Text.ToUpper(), TXT_ToCurrency.Text.ToUpper(), "1");
            string response = web.DownloadString(url);

            string valueString = response.Substring(response.LastIndexOf("\">") + 2).Replace('.', ',');
            valueString = valueString.Substring(0, valueString.IndexOf('<'));
            decimal value = 0;


            if(decimal.TryParse(valueString, out value))
            {
                Notificador.Mostrar(value.ToString());    
            }
            else
            {
                Notificador.Mostrar("El valor <" + valueString + "> no es valido como decimal");
            }

            
        }
        catch (Exception ex)
        {
            Notificador.Mostrar("Error: " + ex.Message);
        }
    }
}