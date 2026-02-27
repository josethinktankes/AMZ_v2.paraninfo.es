using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Provider
/// </summary>
public class ProductLocal
{
    public ProductLocal()
    {
    }
    public string Sku { get; set; }
    public string Provider { get; set; }
    public DateTime? LastUpdate { get; set; }

    public int stockLocal { get; set; }
    public int stockSellercentral { get; set; }
    public int sellerId { get; set; }
    public int destinationId { get; set; }
}