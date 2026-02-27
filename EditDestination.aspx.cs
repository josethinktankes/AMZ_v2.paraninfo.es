using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;


public partial class EditDestination : System.Web.UI.Page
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
                Response.Redirect("ListDestinations.aspx");
            }
            else
            {
                try
                {

                    DestinationBLL bll = new DestinationBLL();
                    Destination destination = bll.Get(int.Parse(Request["id"]));

                    if (destination != null)
                    {
                        Initialize(destination);
                        
                        
                    }
                }
                catch (Exception ex)
                {
                    Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Destination con ID=" + Request["id"].ToString());
                }
            }
        }
    }

    private void Initialize(Destination destination)
    {


        LIT_DestinationName.Text = destination.Name;

        HPL_Cancel.NavigateUrl = "ListDestinations.aspx";

        if (destination.Blocked)
        {
            LBL_Blocked.CssClass = "label label-important";
            LBL_Blocked.Text = "BLOQUEADO";

            LNK_Blocking.Text = "Activar mercado";
            LNK_Blocking.CssClass = "btn btn-success";
        }
        else
        {
            LBL_Blocked.CssClass = "label label-success";
            LBL_Blocked.Text = "ACTIVO";

            LNK_Blocking.Text = "Bloquear mercado";
            LNK_Blocking.CssClass = "btn btn-important";
        }


        LoadCountries();
        LoadDestination(destination);

    }

    private void LoadDestination(Destination destination)
    {
        HDN_Id.Value = destination.Id.ToString();

        TXT_MWSAccessId.Text = destination.AwsAccessKey;
        TXT_MWSSecretKey.Text = destination.SecretKey;
        TXT_MerchantId.Text = destination.MerchantId;
        TXT_MarketPlaceId.Text = destination.MarketPlaceId;
        TXT_MWProductServiceUrl.Text = destination.MWProductServiceUrl;
        TXT_MWOrderServiceUrl.Text = destination.MWOrderServiceUrl;
        TXT_MWServicesUrl.Text = destination.MWServicesUrl;

        TXT_AMTUOutgoing.Text = destination.AMTUOutgoingPath;
        TXT_AMTUProcessed.Text = destination.AMTUProcessingReportsPath;
        TXT_AMTUSent.Text = destination.AMTUSentReportsPath;

        TXT_Ficheros.Text = destination.SPAPISentFiles;
        TXT_Respuesta.Text = destination.SPAPIReportsFiles;


        if (destination.RepricingStretch != null)
        {
            TXT_RepricingStretch.Text = destination.RepricingStretch.Value.ToString();
        }

        if (destination.ShippingPrice != null)
        {
            TXT_ShippingPrice.Text = destination.ShippingPrice.Value.ToString();
        }

        if (destination.ExchangeRatio != null)
        {
            TXT_ExchangeRatio.Text = destination.ExchangeRatio.Value.ToString();
        }

        if (destination.AmazonCommission != null)
        {
            TXT_AmazonCommission.Text = destination.AmazonCommission.Value.ToString();
        }

        if (destination.AmazonTransportPayment != null)
        {
            TXT_AmazonTransportPayment.Text = destination.AmazonTransportPayment.Value.ToString();
        }

        if (destination.DefaultLowPriceLimitPercent != null)
        {
            TXT_DefaultLowPriceLimitPercent.Text = destination.DefaultLowPriceLimitPercent.Value.ToString();
        }



        CHK_ApplyTax.Checked = destination.ApplyTax;
        if (CHK_ApplyTax.Checked)
            CHK_ApplyCategoryTax.Enabled = true;
        if (!CHK_ApplyTax.Checked)
        {
            CHK_ApplyCategoryTax.Checked = false;
            CHK_ApplyCategoryTax.Enabled = false;
        }
        CHK_ApplyCategoryTax.Checked = destination.ApplyCategoryTax;
        CHK_ApplyShippingPrice.Checked = destination.ApplyShippingPrice;
        CHK_ApplyAmazonTransportPayment.Checked = destination.ApplyAmazonTransportPayment;
        CHK_ApplyAmazonCommission.Checked = destination.ApplyAmazonCommission;
        CHK_ApplyDefaultLowPriceLimitPercent.Checked = destination.ApplyDefaultLowPriceLimitPercent;

        TXT_Currency.Text = _activeUser.Seller.Currency;
        TXT_DestinationCurrency.Text = destination.Currency;

        LBL_AmazonTransportPaymentCurrency.Text = destination.Currency;
        LBL_ShippingPriceCurrency.Text = _activeUser.Seller.Currency;
        LBL_RepricingStretchCurrency.Text = _activeUser.Seller.Currency;
        LBL_ExchangeRatioSellerCurrency.Text = "1 " + _activeUser.Seller.Currency;
        LBL_ExchangeRatioDestinationCurrency.Text = destination.Currency;
        LBL_PackageWeightUnit.Text = "kg";

        CHK_ApplyShippingTax.Checked = destination.ApplyShippingTax;

        if (destination.DefaultShippingTax.HasValue)
        {
            TXT_DefaultShippingTax.Text = destination.DefaultShippingTax.Value.ToString();
        }

        CHK_ApplyRetribucionShippingTax.Checked = destination.ApplyRetribucionShippingTax;

        if (destination.DefaultRetribucionShippingTax.HasValue)
        {
            TXT_RetribucionShippingTax.Text = destination.DefaultRetribucionShippingTax.Value.ToString();
        }

        if (destination.AditionalShippingPrice.HasValue)
        {
            TXT_AditionalShippingPrice.Text = destination.AditionalShippingPrice.Value.ToString();
        }
        if (destination.MaxImportAditionalShippingPrice.HasValue)
        {
            TXT_MaxImportAditionalShippingPrice.Text = destination.MaxImportAditionalShippingPrice.Value.ToString();
        }
        CHK_ApplyAditionalShippingPrice.Checked = destination.ApplyAditionalShippingPrice;


        CHK_ApplyVariableClosingFee.Checked = destination.ApplyVariableClosingFee;
        if (destination.VariableClosingFee != null)
        {
            TXT_VariableClosingFee.Text = destination.VariableClosingFee.Value.ToString();
        }
        LBL_VariableClosingFeeCurrency.Text = destination.Currency;

        CHK_ApplyAmazonDigitalServicePayment.Checked = destination.ApplyAmazonDigitalServicePayment;
        if (destination.AmazonDigitalServicePayment != null)
        {
            TXT_AmazonDigitalServicePayment.Text = destination.AmazonDigitalServicePayment.Value.ToString();
        }
        LBL_AmazonDigitalServicePayment.Text = destination.Currency;

        DDL_Countries.SelectedValue = destination.Country.ToString();

        CHK_ApplyExceptionalRepricingPolicies.Checked = destination.ApplyExceptionalRepricingPolicies;

        LBL_ExceptionalDiscountAmountCurrency.Text = destination.Currency;

        if (destination.ExceptionalDiscountAmount.HasValue)
        {
            TXT_ExceptionalDiscountAmount.Text = destination.ExceptionalDiscountAmount.Value.ToString();
        }

        if (destination.ExceptionalDaysWithoutSales.HasValue)
        {
            TXT_ExceptionalDaysWithoutSales.Text = destination.ExceptionalDaysWithoutSales.Value.ToString();
        }

        CHK_ApplyProfitTarget.Checked = destination.ApplyProfitTarget;
        if (destination.ProfitTarget.HasValue)
        {
            TXT_ProfitTarget.Text = destination.ProfitTarget.Value.ToString();
        }


        //Embalaje
        CHK_ApplyPackingCost.Checked = destination.ApplyPackingCost;
        CHK_ApplyPackingCostTax.Checked = destination.ApplyPackingCostTax;

        if (destination.PackingCost.HasValue)
        {
            TXT_PackingCost.Text = destination.PackingCost.Value.ToString();
        }

        LBL_PackingCostCurrency.Text = _activeUser.Seller.Currency;

        if (destination.PackingCostTax.HasValue)
        {
            TXT_PackingCostTax.Text = destination.PackingCostTax.Value.ToString();
        }

        Seller seller = new SellerBLL().GetSeller(destination.SellerID);
        if (seller.PackageWeight != null)
        {
            TXT_PackageWeight.Text = seller.PackageWeight.Value.ToString();
        }

        TextBoxSqsUrl.Text = destination.SqsUrl;
        TXT_FullfilmentLatency.Text = destination.FulfillmentLatency.ToString();
        if (destination.ApplyProfitTarget)
        {
            PNL_ProfitTargetNoOtherOffers.Visible = true;
            TXT_ProfitTargetNoOtherOffers.Text = destination.ProfitTargetNoOtherOffers.HasValue?destination.ProfitTargetNoOtherOffers.Value.ToString():string.Empty;
            CHK_ApplyProfitTargetNoOtherOffers.Checked = destination.ApplyProfitTargetNoOtherOffers;

        }
        else
        {
            PNL_ProfitTargetNoOtherOffers.Visible = true;
        }
        CHK_ApplyAjustOtherOffers.Checked = destination.ApplyAjustOtherOffers;
        if (destination.ApplyAjustOtherOffersAmount.HasValue)
        {
            TXT_ApplyAjustOtherOffersAmount.Text = destination.ApplyAjustOtherOffersAmount.Value.ToString();
        }
        LBL_ApplyAjustOtherOffersAmountCurrency.Text = destination.Currency;
        if (destination.MinimunWeight.HasValue)
        {
            TXT_MinimumWeight.Text = destination.MinimunWeight.Value.ToString();
        }
        if (destination.MaximunWeight.HasValue)
        {
            TXT_MaximumWeight.Text = destination.MaximunWeight.Value.ToString();
        }
    }

    private void LoadCountries()
    {
        DDL_Countries.Items.Clear();

        PaisBLL bll = new PaisBLL();
        List<PaisDTO> paises = bll.Seleccionar();
        foreach (PaisDTO pais in paises)
        {
            DDL_Countries.Items.Add(new ListItem(pais.Nombre, pais.IdPais.ToString()));
        }

    }

    protected void LNK_SaveDestination_Click(object sender, EventArgs e)
    {
        try
        {
            if (!ValidateDestination())
            {
                return;
            }


            DestinationBLL bll = new DestinationBLL();
            Destination destination = bll.Get(int.Parse(HDN_Id.Value));

            if (destination != null)
            {
                destination.AwsAccessKey = TXT_MWSAccessId.Text;
                destination.SecretKey = TXT_MWSSecretKey.Text;
                destination.MarketPlaceId = TXT_MarketPlaceId.Text; 
                destination.MerchantId = TXT_MerchantId.Text;
                destination.AMTUOutgoingPath = TXT_AMTUOutgoing.Text;
                destination.AMTUProcessingReportsPath = TXT_AMTUProcessed.Text;
                destination.AMTUSentReportsPath = TXT_AMTUSent.Text;
                if(!string.IsNullOrEmpty(TXT_RepricingStretch.Text))
                    destination.RepricingStretch = decimal.Parse(TXT_RepricingStretch.Text);
                if (!string.IsNullOrEmpty(TXT_ShippingPrice.Text))
                    destination.ShippingPrice = decimal.Parse(TXT_ShippingPrice.Text);
                //destination.Currency = TXT_DestinationCurrency.Text;
                if(destination.ExchangeRatio!= decimal.Parse(TXT_ExchangeRatio.Text))
                    addUpdateCurrecy(destination, decimal.Parse(TXT_ExchangeRatio.Text), string.Format("Información actualizada desde AMZ. USER <{0}> ", _activeUser.Email), true);

                if (!string.IsNullOrEmpty(TXT_ExchangeRatio.Text))
                    destination.ExchangeRatio = decimal.Parse(TXT_ExchangeRatio.Text);
                if (!string.IsNullOrEmpty(TXT_AmazonCommission.Text))
                    destination.AmazonCommission = decimal.Parse(TXT_AmazonCommission.Text);
                if (!string.IsNullOrEmpty(TXT_VariableClosingFee.Text))
                    destination.VariableClosingFee = decimal.Parse(TXT_VariableClosingFee.Text);
                if (!string.IsNullOrEmpty(TXT_AmazonTransportPayment.Text))
                    destination.AmazonTransportPayment = decimal.Parse(TXT_AmazonTransportPayment.Text);
                
                destination.MWProductServiceUrl = TXT_MWProductServiceUrl.Text;
                destination.MWOrderServiceUrl = TXT_MWOrderServiceUrl.Text;
                destination.MWServicesUrl = TXT_MWServicesUrl.Text;

                destination.ApplyAmazonCommission = CHK_ApplyAmazonCommission.Checked;
                destination.ApplyShippingPrice = CHK_ApplyShippingPrice.Checked;
                destination.ApplyTax = CHK_ApplyTax.Checked;
                destination.ApplyCategoryTax = CHK_ApplyCategoryTax.Checked;
                destination.ApplyAmazonTransportPayment = CHK_ApplyAmazonTransportPayment.Checked;
                destination.Country = int.Parse(DDL_Countries.SelectedValue);
                destination.ApplyDefaultLowPriceLimitPercent = CHK_ApplyDefaultLowPriceLimitPercent.Checked;
                destination.ApplyVariableClosingFee = CHK_ApplyVariableClosingFee.Checked;
                destination.ApplyAmazonDigitalServicePayment = CHK_ApplyAmazonDigitalServicePayment.Checked;
                if (!string.IsNullOrEmpty(TXT_AmazonDigitalServicePayment.Text))
                    destination.AmazonDigitalServicePayment = decimal.Parse(TXT_AmazonDigitalServicePayment.Text);
                destination.ApplyProfitTarget = CHK_ApplyProfitTarget.Checked;

                destination.ApplyShippingTax = CHK_ApplyShippingTax.Checked;
                if (!string.IsNullOrEmpty(TXT_DefaultShippingTax.Text))
                    destination.DefaultShippingTax = decimal.Parse(TXT_DefaultShippingTax.Text);

                destination.ApplyRetribucionShippingTax = CHK_ApplyRetribucionShippingTax.Checked;
                if (!string.IsNullOrEmpty(TXT_RetribucionShippingTax.Text))
                    destination.DefaultRetribucionShippingTax = decimal.Parse(TXT_RetribucionShippingTax.Text);

                if (!string.IsNullOrEmpty(TXT_AditionalShippingPrice.Text))
                    destination.AditionalShippingPrice = decimal.Parse(TXT_AditionalShippingPrice.Text);
                else
                {
                    destination.AditionalShippingPrice = null;
                }
                if (!string.IsNullOrEmpty(TXT_MaxImportAditionalShippingPrice.Text))
                    destination.MaxImportAditionalShippingPrice = decimal.Parse(TXT_MaxImportAditionalShippingPrice.Text);
                else
                {
                    destination.MaxImportAditionalShippingPrice = null;
                }
                destination.ApplyAditionalShippingPrice = CHK_ApplyAditionalShippingPrice.Checked;

                destination.ApplyExceptionalRepricingPolicies = CHK_ApplyExceptionalRepricingPolicies.Checked;

                if (TXT_ExceptionalDiscountAmount.Text.Trim() != string.Empty)
                {
                    destination.ExceptionalDiscountAmount = decimal.Parse(TXT_ExceptionalDiscountAmount.Text);
                }

                if (TXT_ExceptionalDaysWithoutSales.Text.Trim() != string.Empty)
                {
                    destination.ExceptionalDaysWithoutSales = int.Parse(TXT_ExceptionalDaysWithoutSales.Text);
                }

                if (TXT_ProfitTarget.Text.Trim() != string.Empty)
                {
                    destination.ProfitTarget = decimal.Parse(TXT_ProfitTarget.Text);
                }

                // Embalaje

                destination.ApplyPackingCost = CHK_ApplyPackingCost.Checked;
                destination.ApplyPackingCostTax = CHK_ApplyPackingCostTax.Checked;

                if (TXT_PackingCost.Text.Trim() != string.Empty)
                {
                    destination.PackingCost = decimal.Parse(TXT_PackingCost.Text);
                }

                if (TXT_PackingCostTax.Text.Trim() != string.Empty)
                {
                    destination.PackingCostTax = decimal.Parse(TXT_PackingCostTax.Text);
                }

                //destination.PackageWeight = decimal.Parse(TXT_PackageWeight.Text);
                if (TextBoxSqsUrl.Text.Trim() != string.Empty)
                {
                    destination.SqsUrl = TextBoxSqsUrl.Text;
                }
                //destination.PackageWeight = decimal.Parse(TXT_PackageWeight.Text);
                if (TXT_FullfilmentLatency.Text.Trim() != string.Empty)
                {
                    destination.FulfillmentLatency = Convert.ToInt32(TXT_FullfilmentLatency.Text);
                }

                destination.SPAPISentFiles = TXT_Ficheros.Text;
                destination.SPAPIReportsFiles= TXT_Respuesta.Text;

                if (destination.ApplyProfitTarget)
                {
                    if (TXT_ProfitTargetNoOtherOffers.Text.Trim() != string.Empty)
                    {
                        destination.ProfitTargetNoOtherOffers = decimal.Parse(TXT_ProfitTargetNoOtherOffers.Text);
                    }
                    destination.ApplyProfitTargetNoOtherOffers=CHK_ApplyProfitTargetNoOtherOffers.Checked;
                }
                else
                {
                    CHK_ApplyProfitTargetNoOtherOffers.Checked = false;
                    destination.ProfitTargetNoOtherOffers = decimal.Parse("0");
                }
                destination.ApplyAjustOtherOffers=CHK_ApplyAjustOtherOffers.Checked;
                if (destination.ApplyAjustOtherOffers)
                {
                    if (TXT_ApplyAjustOtherOffersAmount.Text.Trim() != string.Empty)
                    {
                        destination.ApplyAjustOtherOffersAmount = decimal.Parse(TXT_ApplyAjustOtherOffersAmount.Text.Replace('.',','));
                    }
                    else
                    {
                        destination.ApplyAjustOtherOffersAmount = decimal.Parse("0");
                    }
                }else
                    destination.ApplyAjustOtherOffersAmount = decimal.Parse("0");

                if (TXT_MinimumWeight.Text.Trim() != string.Empty)
                {
                    destination.MinimunWeight = decimal.Parse(TXT_MinimumWeight.Text.Replace('.', ','));
                }
                else
                {
                    destination.MinimunWeight = decimal.Parse("0");
                }

                if (TXT_MaximumWeight.Text.Trim() != string.Empty)
                {
                    destination.MaximunWeight = decimal.Parse(TXT_MaximumWeight.Text.Replace('.', ','));
                }

                bll.Update(destination);


                Notificador.Mostrar("La información se ha actualizado correctamente");
            }
            else
            { 
                Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Destination con ID=" + Request["id"].ToString());
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    private static void addUpdateCurrecy(Destination destination, decimal currencyRate, string comment, bool updateDate = true)
    {
        try
        {
            DestinationCurrencyUpdateBLL updateBll = new DestinationCurrencyUpdateBLL();
            DestinationCurrencyUpdate update = new DestinationCurrencyUpdate();
            update.SellerID = destination.SellerID;
            update.DestinationID = destination.Id;
            update.Comment = comment;
            update.Currency = destination.Currency;
            if (updateDate)
                update.LastUpdateDate = DateTime.Now;
            update.PreviousExchangeRatio = destination.ExchangeRatio;
            update.ExchangeRatio = currencyRate;
            updateBll.NewUpdate(update);
        }
        catch (Exception ex) { }
    }

    private bool ValidateDestination()
    {
        bool validated = true;
        string errors = string.Empty;

        if (CHK_ApplyAjustOtherOffers.Checked)
        {
            decimal applyAjustOhterOffersAmount;
            if (!decimal.TryParse(TXT_ApplyAjustOtherOffersAmount.Text, out applyAjustOhterOffersAmount))
            {
                errors += "Introduzca un valor decimal correcto para el concepto <i>Importe descuento a aplicar respecto a la mejor oferta encontrada</i> o desmarque la opción <i>Ajustar precio al mínimo de las ofertas de competidores</i>.<br/>";
                validated = false;
            }
        }

        // Exceptional repricing policies
        if (CHK_ApplyExceptionalRepricingPolicies.Checked)
        {
            decimal exceptionalDiscountAmount;

            // Si las politicas estan activadas sus valores de configuracion deben disponer de un valor a aplicar
            if (!decimal.TryParse(TXT_ExceptionalDiscountAmount.Text, out exceptionalDiscountAmount))
            {
                errors += "Introduzca un valor decimal correcto para el concepto <i>descuento aplicable en politicas excepcionales de repricing</i> o desmarque la opción <i>Aplicar politicas excepcionales</i>.<br/>";
                validated = false;
            }

            int exceptionalDaysWithoutSales;

            // Si las politicas estan activadas sus valores de configuracion deben disponer de un valor a aplicar
            if (!int.TryParse(TXT_ExceptionalDaysWithoutSales.Text, out exceptionalDaysWithoutSales))
            {
                errors += "Introduzca un valor entero correcto para el concepto <i>nuúmero de días sin ventas</i> o desmarque la opción <i>Aplicar politicas excepcionales</i>.<br/>";
                validated = false;
            }
        }

        if (CHK_ApplyPackingCost.Checked)
        {
            decimal packingCostAmount;

            if (!decimal.TryParse(TXT_PackingCost.Text, out packingCostAmount))
            {
                errors += "Introduzca un valor decimal correcto para el concepto <i>coste de embalaje</i> o desmarque la opción <i>Aplicar coste de embalaje</i>.<br/>";
                validated = false;
            }

            decimal packageCostTax;

            if (!decimal.TryParse(TXT_PackingCostTax.Text, out packageCostTax))
            {
                errors += "Introduzca un valor decimal correcto para el concepto <i>% Impuestos gastos de embalaje</i> o desmarque la opción <i>Aplicar impuestos sobre el coste de embalaje</i>.<br/>";
                validated = false;
            }
        }


        if (!validated)
        {
            Notificador.Mostrar("Revise la informacion de a continuación: <br/>" + errors);
        }

        return validated;
    }


    protected void LNK_Blocking_Click(object sender, EventArgs e)
    {
        try
        {
            DestinationBLL bll = new DestinationBLL();
            Destination destination = bll.Get(int.Parse(HDN_Id.Value));

            if (destination != null)
            {
                bool deleteSubs = true;
                bool registerSubs = true;
                bool createSubs = true;
                string message = string.Empty;

                destination.Blocked = !destination.Blocked;
                //if ((!string.IsNullOrEmpty(destination.SqsUrl))&&(destination.Blocked))
                //{
                //    deleteSubs=new SQSNotificationBLL().DeleteSubscripcionSQS(destination,out message);
                //}
                //if ((!string.IsNullOrEmpty(destination.SqsUrl)) && (!destination.Blocked))
                //{
                //    registerSubs = new SQSNotificationBLL().RegisterDestinationSQS(destination, out message);
                //    if((registerSubs)||(message.ToUpper().Contains("HAS ALREADY BEEN REGISTERED")))
                //        createSubs = new SQSNotificationBLL().CreateSubscripcionSQS(destination, out message);
                //}

                bll.Update(destination);

                // Se actualiza la interfaz
                Initialize(destination);

                if (deleteSubs && registerSubs && createSubs)
                    Notificador.Mostrar("La información se ha actualizado correctamente");
                else
                {
                    if (destination.Blocked && !deleteSubs)
                        Notificador.Mostrar("La información se ha actualizado correctamente, pero no se ha dado de baja la suscripcion a la cola SQS");
                    if (!destination.Blocked && (!createSubs))
                        Notificador.Mostrar("La información se ha actualizado correctamente, pero no se ha podido activar la suscripcion a la cola SQS");

                }
            }
            else
            {
                Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Destination con ID=" + Request["id"].ToString());
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }


    protected void CHK_ApplyTax_CheckedChanged(object sender, EventArgs e)
    {
        if (CHK_ApplyTax.Checked)
            CHK_ApplyCategoryTax.Enabled = true;
        if (!CHK_ApplyTax.Checked)
        {
            CHK_ApplyCategoryTax.Checked = false;
            CHK_ApplyCategoryTax.Enabled = false;
        }
    }

    protected void CHK_ApplyProfitTarget_CheckedChanged(object sender, EventArgs e)
    {
        if (CHK_ApplyProfitTarget.Checked)
            PNL_ProfitTargetNoOtherOffers.Visible = true;
        if (!CHK_ApplyProfitTarget.Checked)
        {
            PNL_ProfitTargetNoOtherOffers.Visible = false;
        }
    }
}