using AmazonRepricingClasses.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Provider
/// </summary>
public class serverFilesProvider
{
    public serverFilesProvider()
    {
        sellers = new List<Seller>();
        //
        // TODO: Add constructor logic here
        //
    }
    public string Name { get; set; }
    public List<Seller> sellers { get; set; }
    public DateTime CreationDate { get; set; }
    public long Length { get; set; }

    public int idLoad { get; set; }
}