using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Provider
/// </summary>
public class ProductDetailProviderLocal
{
    public ProductDetailProviderLocal()
    {
    }

    //producto
    public string sku { get; set; }
    public int sellerID { get; set; }
    public decimal? lowPriceLimitPercent { get; set; }
    public string provider { get; set; }
    public int? providerID { get; set; }
    public decimal? weight { get; set; }
    public decimal? tax { get; set; }
    public string asin { get; set; }
    //proveedor
    public decimal? commission { get; set; }
    public decimal? defaultLowPriceLimitPercent { get; set; }
    public string name { get; set; }
    public string cif { get; set; }

}