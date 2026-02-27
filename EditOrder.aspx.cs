using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;


public partial class EditOrder : System.Web.UI.Page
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
            if (Request["id"] == null)
            {
                Response.Redirect("ListOrders.aspx");
            }
            else
            {
                try
                {
                    OrderBLL orderBLL = new OrderBLL(_activeUser.Seller, _activeDestination);

                    Order activeOrder = orderBLL.GetOrder(Request["id"]);

                    if (activeOrder != null)
                    {
                        activeOrder.OrderItems = new OrderItemBLL(_activeUser.Seller, _activeDestination).GetOrderItems(activeOrder.AmazonOrderId);
                        LoadOrder(activeOrder);
                    }
                    else
                    {
                        Notificador.Mostrar("No existe ningun pedido con el Order ID proporcionado. <a href='ListOrders.aspx'>Volver al listado de pedidos</a>");
                    }

                }
                catch (Exception ex)
                {
                    Notificador.Mostrar("Ha ocurrido un error al cargar la entidad Order con ID=" + Request["id"].ToString() + ". <a href='ListOrders.aspx'>Volver al listado de pedidos</a>");
                }
            }
        }
    }

    private void LoadOrder(Order order)
    {
        LBL_AmazonOrderId.Text = order.AmazonOrderId;
        LBL_PurchaseDate.Text = order.PurchaseDate.ToString("dd/MM/yyyy HH:mm:ss");
        LBL_IsNotified.Text = order.IsNotified ? "Notificado": "No notificado";
        LBL_IsNotified.CssClass = order.IsNotified ? "label label-success" : "label label-important";
        LBL_IsNotified.ToolTip = order.IsNotified ? "Notificado a Navision el " + order.LastModifiedDate.Value.ToString("dd/MM/yyyy HH:mm:ss") : "El pedido no se ha notificado";
        LBL_OrderStatus.Text = order.OrderStatus.ToString();
        LBL_OrderStatus.CssClass = "label";

        LBL_ShippingAddressLine1.Text = string.Format("{0} {1} {2}", order.ShippingAddress.AddressLine1, order.ShippingAddress.AddressLine2, order.ShippingAddress.AddressLine3);
        LBL_ShippingAddressLine2.Text = string.Format("{0} {1} {2} {3}", order.ShippingAddress.StateOrRegion, order.ShippingAddress.City, order.ShippingAddress.District, order.ShippingAddress.PostalCode);
        LBL_ShippingAddressName.Text = order.ShippingAddress.Name;
        LBL_ShippingAddressCountry.Text = order.ShippingAddress.County;
        LBL_ShippingAddressPhone.Text = order.ShippingAddress.Phone;

        GRD_OrderItems.DataSource = order.OrderItems;
        GRD_OrderItems.DataBind();
    }

    protected void GRD_OrderItems_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            OrderItem orderItem = (OrderItem)e.Row.DataItem;

            try
            {
                Label LBL_OrderItemID = (Label)e.Row.FindControl("LBL_OrderItemID");
                Label LBL_OrderItemTitle = (Label)e.Row.FindControl("LBL_OrderItemTitle");
                Label LBL_OrderItemQuantity = (Label)e.Row.FindControl("LBL_OrderItemQuantity");
                Label LBL_OrderItemSku = (Label)e.Row.FindControl("LBL_OrderItemSku");
                Label LBL_OrderItemProvider = (Label)e.Row.FindControl("LBL_OrderItemProvider");
                
                Label LBL_OrderItemPrice = (Label)e.Row.FindControl("LBL_OrderItemPrice");
                Label LBL_OrderItemPriceCurrencyCode = (Label)e.Row.FindControl("LBL_OrderItemPriceCurrencyCode");
                Label LBL_OrderItemShippingPrice = (Label)e.Row.FindControl("LBL_OrderItemShippingPrice");
                Label LBL_OrderItemShippingPriceCurrencyCode = (Label)e.Row.FindControl("LBL_OrderItemShippingPriceCurrencyCode");

                LBL_OrderItemTitle.Text = orderItem.Title;
                LBL_OrderItemID.Text = orderItem.OrderItemId;

                LBL_OrderItemQuantity.Text = orderItem.QuantityOrdered.ToString();

                LBL_OrderItemSku.Text = orderItem.SellerSKU;
                decimal orderItemTotalPrice = decimal.Parse(orderItem.ItemPrice.Amount.Replace('.', ',')) * orderItem.QuantityOrdered;
                LBL_OrderItemPrice.Text = orderItemTotalPrice.ToString("0.##");
                LBL_OrderItemPriceCurrencyCode.Text = orderItem.ItemPrice.CurrencyCode;

                LBL_OrderItemShippingPrice.Text = orderItem.ShippingPrice.Amount;
                LBL_OrderItemShippingPriceCurrencyCode.Text = orderItem.ShippingPrice.CurrencyCode;


                ProviderBLL pbll = new ProviderBLL();
                if (!string.IsNullOrEmpty(orderItem.CIFProveedor))
                {
                    Provider provider = pbll.GetByCIF(orderItem.CIFProveedor, _activeUser.Seller.Id);
                    if (provider != null)
                    {
                        LBL_OrderItemProvider.Text = string.Format("{0} ({1})", provider.Name, provider.Cif);
                        LBL_OrderItemProvider.CssClass = "label label-success";
                        LBL_OrderItemProvider.ToolTip = "Proveedor notificado a Navision, CIF notificado " + provider.Cif;
                    }
                    else
                    {
                        ProductDetail productDetail = new ProductDetailBLL().Get(_activeUser.Seller.Id, orderItem.SellerSKU);

                        if (productDetail != null)
                        {
                            LBL_OrderItemProvider.Text = "---";// productDetail.Provider;
                            LBL_OrderItemProvider.CssClass = "label label-important";
                            LBL_OrderItemProvider.ToolTip = "No disponemos del proveedor notificado a navision, proveedor actual del producto " + productDetail.Provider + " ";
                        }
                    }
                }
                else
                {
                    ProductDetail productDetail = new ProductDetailBLL().Get(_activeUser.Seller.Id, orderItem.SellerSKU);

                    if (productDetail != null)
                    {
                        LBL_OrderItemProvider.Text = "---";// productDetail.Provider;
                        LBL_OrderItemProvider.CssClass = "label label-important";
                        LBL_OrderItemProvider.ToolTip = "No disponemos del proveedor notificado a navision, proveedor actual del producto " + productDetail.Provider + " ";
                    }
                }



            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    
}