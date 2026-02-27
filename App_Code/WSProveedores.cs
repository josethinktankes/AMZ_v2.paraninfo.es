using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.BLL;

/// <summary>
/// Descripción breve de WSProveedores
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
// [System.Web.Script.Services.ScriptService]
public class WSProveedores : System.Web.Services.WebService {

    public WSProveedores () {

        //Eliminar la marca de comentario de la línea siguiente si utiliza los componentes diseñados 
        //InitializeComponent(); 
    }

    /// <summary>
    /// A partir de un SKU devuelve el nombnre del mejor proveedor del momento.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    [WebMethod]
    public string GetProviderName(string sku) 
    {
        List<Seller> sellers = new SellerBLL().List();

        if (sellers != null)
        {
            foreach (Seller seller in sellers)
            {
                ProductDetail product = new ProductDetailBLL().Get(seller.Id, sku);

                if (product != null)
                {
                    return product.Provider;
                }
            }
        }
        
        return string.Empty;
    }


    /// <summary>
    /// A partir de un SKU devuelve el mejor proveedor del momento.
    /// </summary>
    /// <param name="sku"></param>
    /// <returns></returns>
    [WebMethod]
    public Provider GetProvider(string sku)
    {
        List<Seller> sellers = new SellerBLL().List();

        if (sellers != null)
        {
            foreach (Seller seller in sellers)
            {
                ProductDetail product = new ProductDetailBLL().Get(seller.Id, sku);

                if (product != null)
                {
                    ProviderBLL providerBLL = new ProviderBLL();

                    return providerBLL.Get(product.ProviderID.Value);
                }
            }
        }

        return null;
    }


    [WebMethod]
    public Provider GetProviderBySeller(string sku, int sellerID)
    {
        ProductDetail product = new ProductDetailBLL().Get(sellerID, sku);

        if (product != null)
        {
            ProviderBLL providerBLL = new ProviderBLL();

            return providerBLL.Get(product.ProviderID.Value);
        }
            
        return null;
    }
    /// <summary>
    /// permite controlar que el proveedor seleccionado no sea uno sin CIF cuando el stock disponible es inferior a la cantidad 
    /// de productos del pedido.
    /// </summary>
    /// <param name="sku"></param>
    /// <param name="sellerID"></param>
    /// <param name="Quantity"></param>
    /// <returns></returns>
    [WebMethod]
    public Provider GetProviderByIdQuantity(int prividerId,string sku, int Quantity)
    {
            ProviderBLL providerBLL = new ProviderBLL();
            Provider provider = providerBLL.Get(prividerId);
            //si el proveedor obtenido no tiene CIF, no se pueden realizar pedidos sinli, por lo que se controla que tenga stock
            if ((provider != null) )
            {
                ProductProviderBLL ppBll = new ProductProviderBLL();
                ProductProvider pp = ppBll.Get(provider.SellerId, sku, provider.Id);
                //si el proveedor no tiene suficiente stock, se busca otro
                if (pp.Quantity < Quantity)
                {
                    List<ProductProvider> productProviders = new ProductProviderBLL().ListBySku(provider.SellerId, sku);
                    //recorre la lista buscando uno con CIF
                    while (productProviders.Count > 0)
                    {
                        //se elimina de la lista el proveedor con cif null
                        productProviders.Remove(pp);

                        ProductProvider secondProductProvider = new ProductProviderBLL().GetBestProviderForProduct(productProviders);
                        Provider providerToSel = providerBLL.Get(secondProductProvider.ProviderId);
                        if (!string.IsNullOrEmpty(providerToSel.Cif))
                        {
                            return providerToSel;
                        }
                        else
                        {
                            pp = secondProductProvider;
                        }
                    }
                    if (productProviders.Count == 0)
                        return provider;
                }
                //si el proveedor tiene suficiente stock se utiliza
                else
                {
                    return provider;
                }
            }
            else
            {
                return provider;
            }

        return null;
    }
    /// <summary>
    /// permite controlar que el proveedor seleccionado no sea uno sin CIF cuando el stock disponible es inferior a la cantidad 
    /// de productos del pedido.
    /// </summary>
    /// <param name="sku"></param>
    /// <param name="sellerID"></param>
    /// <param name="Quantity"></param>
    /// <returns></returns>
    [WebMethod]
    public Provider GetProviderBySellerQuantity(string sku, int sellerID, int Quantity)
    {
        ProductDetail product = new ProductDetailBLL().Get(sellerID, sku);

        if (product != null)
        {
            ProviderBLL providerBLL = new ProviderBLL();
            Provider provider = providerBLL.Get(product.ProviderID.Value);
            //si el proveedor obtenido no tiene CIF, no se pueden realizar pedidos sinli, por lo que se controla que tenga stock
            if ((provider != null) && (string.IsNullOrEmpty(provider.Cif)))
            {
                ProductProviderBLL ppBll = new ProductProviderBLL();
                ProductProvider pp = ppBll.Get(sellerID, sku, provider.Id);
                //si el proveedor no tiene suficiente stock, se busca otro
                if (pp.Quantity < Quantity)
                {
                    List<ProductProvider> productProviders = new ProductProviderBLL().ListBySku(sellerID, sku);
                    //recorre la lista buscando uno con CIF
                    while (productProviders.Count > 0)
                    {
                        //se elimina de la lista el proveedor con cif null
                        productProviders.Remove(pp);

                        ProductProvider secondProductProvider = new ProductProviderBLL().GetBestProviderForProduct(productProviders);
                        Provider providerToSel = providerBLL.Get(secondProductProvider.ProviderId);
                        if (!string.IsNullOrEmpty(providerToSel.Cif))
                        {
                            return providerToSel;
                        }
                        else
                        {
                            pp = secondProductProvider;
                        }
                    }
                    if (productProviders.Count == 0)
                        return provider;
                }
                //si el proveedor tiene suficiente stock se utiliza
                else
                {
                    return provider;
                }
            }
            else {
                return provider;
            }
        }

        return null;
    }

    [WebMethod]
    public ProductProvider GetProviderProduct(int sellerID, string sku, int providerID)
    {
        ProductProviderBLL bll = new ProductProviderBLL();

        return bll.Get(sellerID, sku, providerID);
    }

    [WebMethod]
    public ProductDetail GetProductDetail(string sku, int sellerID)
    {
        ProductDetail product = new ProductDetailBLL().Get(sellerID, sku);

        if (product != null)
        {

            return product;
        }

        return null;
    }

    [WebMethod]
    public Product GetProduct(string sku, int sellerID, int destinationId)
    {
        ProductBLL bll = new ProductBLL(new SellerBLL().GetSeller(sellerID), new DestinationBLL().Get(destinationId));
        if (bll != null)
        {
            Product product = bll.Get(sku);
            if (product != null)
            {

                return product;
            }
        }

        return null;
    }

    [WebMethod]
    public Provider GetProviderByID(int providerId)
    {
        ProviderBLL bll = new ProviderBLL();
        if (bll != null)
        {
            Provider provider = bll.Get(providerId);
            if (provider != null)
            {

                return provider;
            }
        }

        return null;
    }

    [WebMethod]
    public Destination GetDestinationByID(int destinationId)
    {
        DestinationBLL bll = new DestinationBLL();
        if (bll != null)
        {
            Destination destination = bll.Get(destinationId);
            if (destination != null)
            {

                return destination;
            }
        }

        return null;
    }

    [WebMethod]
    public ProductDetailProviderLocal GeProductDetailtProviderBySeller(string sku, int sellerID)
    {
        ProductDetail product = new ProductDetailBLL().Get(sellerID, sku);
        ProductDetailProviderLocal objeto = new ProductDetailProviderLocal();
        if (product != null)
        {
            objeto.sku = product.Sku;
            objeto.sellerID = product.SellerID;
            objeto.lowPriceLimitPercent = product.LowPriceLimitPercent;
            objeto.provider = product.Provider;
            objeto.providerID = product.ProviderID;
            objeto.weight = product.Weight;
            objeto.tax = product.Tax;
            objeto.asin = product.ASIN;
            ProviderBLL providerBLL = new ProviderBLL();
            Provider provider=providerBLL.Get(product.ProviderID.Value);
            if(provider != null)
            {
                objeto.cif = provider.Cif;
                objeto.commission = provider.Commission;
                objeto.defaultLowPriceLimitPercent = provider.DefaultLowPriceLimitPercent;
                objeto.name = provider.Name;

            }

            return objeto;
        }

        return objeto;
    }

}
