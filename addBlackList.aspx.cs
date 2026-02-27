using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;
using System.Threading.Tasks;

public partial class addBlackList : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            Initialize();
        }
    }

    protected void Initialize()
    {
        HPL_Cancel.NavigateUrl = "ListDestinations.aspx";
    }

 
    protected void LNK_AddBlackListr_Click(object sender, EventArgs e)
    {
        string mensajeResultado = string.Empty;
        try
        {
            ListaNegraBLL bll = new ListaNegraBLL();
            ListaNegra listaNegra = bll.Get(TXT_ISBN.Text);

            if (listaNegra != null)
            {
                mensajeResultado="El isbn indicado ya existe en la lista negra <" + listaNegra.ISBN+ " "+listaNegra.Titulo+" "+listaNegra.Proveedor+ " "+listaNegra.Mercado+">";
            }
            else
            {
                listaNegra = new ListaNegra();
                listaNegra.ISBN = TXT_ISBN.Text;
                listaNegra.Titulo = TXT_Titulo.Text;
                listaNegra.Proveedor = TXT_Proveedor.Text;
                listaNegra.Estado = TXT_Estado.Text;
                listaNegra.Mercado = TXT_Mercado.Text;
                // Medir el tiempo
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                bool aniadidoOK = bll.New(listaNegra);
                stopwatch.Stop();
                mensajeResultado += "Añadido a la tabla listanegra (tiempo: "+stopwatch.ElapsedMilliseconds+" ms)<br />";
                //resetear el producto en todos los mercados 
                ProductDetailBLL productDetailBLL = new ProductDetailBLL();
                FeedPriceInventoryBLL priceInventoryBll = new FeedPriceInventoryBLL();
                FeedProductBLL productFeedBll = new FeedProductBLL();
                SellerBLL sellerBll = new SellerBLL();
                DestinationBLL destinationBll = new DestinationBLL();
                List<Seller> listSellers = sellerBll.List(false);
                stopwatch = System.Diagnostics.Stopwatch.StartNew();
                Parallel.ForEach(listSellers, new ParallelOptions { MaxDegreeOfParallelism = listSellers.Count }, seller =>
                //foreach (Seller seller in listSellers)
                {
                    //actualizar y añadirlo a los feeds de stock
                    List<Destination> listDestination = destinationBll.List(seller.Id);
                    Parallel.ForEach(listDestination, new ParallelOptions { MaxDegreeOfParallelism = listDestination.Count }, destination =>
                    //foreach (Destination destination in listDestination)
                    {
                        ProductBLL productBll = new ProductBLL(seller, destination);
                        Product p = productBll.Get(TXT_ISBN.Text);
                        if (p != null)
                        {
                            if ((p.Detail != null) && (p.Detail.Quantity > 0))
                            {
                                lock (productDetailBLL)
                                {
                                    ProductDetail productDetail = p.Detail;
                                    productDetail.Quantity = 0;
                                    productDetailBLL.Update(productDetail);
                                }
                                //inventario
                                FeedPriceInventory feed = new FeedPriceInventory();
                                feed.SellerID = seller.Id;
                                feed.DestinationID = destination.Id;
                                feed.fulfillmentchannel = "default";
                                feed.handlingTime = 2;
                                feed.Quantity = 0;
                                feed.SKU = TXT_ISBN.Text;
                                feed.StandardPrice = p.StandardPrice;
                                lock (priceInventoryBll)
                                {
                                    priceInventoryBll.New(feed);
                                }

                                //producto
                                FeedProduct feedProduct = new FeedProduct();
                                feedProduct.SKU = TXT_ISBN.Text;
                                feedProduct.SellerID = seller.Id;
                                feedProduct.DestinationID = destination.Id;
                                feedProduct.ConditionType = p.ConditionType;
                                feedProduct.SubConditionType = p.SubConditionType;
                                feedProduct.CreateDate = DateTime.Now;
                                feedProduct.operationtype = "DELETE";
                                feedProduct.Title = TXT_ISBN.Text;
                                feedProduct.Description = p.Detail.Description;
                                feedProduct.ProviderID = p.Detail.ProviderID;
                                feedProduct.Tax = p.Detail.Tax;
                                feedProduct.ProviderName = p.Detail.Provider;
                                feedProduct.PorductLoadId = 1;
                                lock (productFeedBll)
                                {
                                    productFeedBll.New(feedProduct);
                                }

                                lock (mensajeResultado)
                                {
                                    mensajeResultado += seller.Name + " " + destination.Name + " " + " Actualizado Feed inventario stock=0 y Feed producto opcion DELETE <br />";
                                }
                            }
                        }

                    }
                    );
                }
                );
                stopwatch.Stop();
                mensajeResultado += "Stock=0 en todos los mercados (tiempo: " + stopwatch.ElapsedMilliseconds + " ms)<br />";

                //borrar el historico de carga para que una vez se saque de lista negra se procese al stock del proveedor
                ProviderLastStatusBLL lastStatusBll = new ProviderLastStatusBLL();
                stopwatch = System.Diagnostics.Stopwatch.StartNew();
                lastStatusBll.DeleteSku(TXT_ISBN.Text);
                stopwatch.Stop();
                //mensajeResultado += "Stock=0 en todos los mercados <br />";
                mensajeResultado += "Borrado histórico de cargas (tiempo: " + stopwatch.ElapsedMilliseconds + " ms)<br />";
                //                mensajeResultado += " Borrado histórico de cargas <br />";

                if (aniadidoOK)
                {
                    mensajeResultado+="Isbn indicado <" + listaNegra.ISBN + "> se ha añadido a la lista negra correctamente <br />";
                }
                else
                {
                    mensajeResultado+="Error desconocido Isbn <" + listaNegra.ISBN + "> no añadido lista negra, intente añadirlo de nuevo <br />";
                }
            }
        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
        Notificador.Mostrar(mensajeResultado);
    }

    
}