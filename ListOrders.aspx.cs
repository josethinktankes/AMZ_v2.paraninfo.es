using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using System.Web.Services;
using AmazonRepricingClasses.Utils;

public partial class ListOrders : System.Web.UI.Page
{
    private int pagina = 0;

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
        PaginadorResultados.Paging += new UserControls_Pager.PagerEventHandler(PaginadorResultados_Paginando);
        if (!Page.IsPostBack)
        {
            // Se comprueba el parametro pagina para la paginacion
            if (!(Request["page"] != null && int.TryParse(Request["page"], out pagina)))
            {
                this.pagina = 0;
            }
            if (_activeUser.Seller.IsOrdersSubscriber)
            {
                LoadStatusFilter();
                InicializarFiltroFechas();
                LoadOrders();
            }
            else
            {
                Notificador.Mostrar("Su cuenta de vendedor no tiene habilitada la opción de descargar los pedidos de Amazon. Si desea habilitar este servicio puede hacerlo desde la configuración de su cuenta ");
                BTN_Filtrar.Enabled = false;
                BTN_Buscar.Enabled = false;
            }
        }
    }

    private void InicializarFiltroFechas()
    {
        TXT_Periodo.Text = DateTime.Now.AddDays(-1).ToShortDateString() + " - " + DateTime.Now.ToShortDateString();
    }

    private void Buscar(DateTime? startDate, DateTime? endDate, string status, string criteria, int pagina)
    {
        OrderBLL bll = new OrderBLL(_activeUser.Seller, _activeDestination);

        List<Order> ordersTotal = bll.GetOrders(startDate.Value, endDate.Value, status, criteria);
        int resultCount = ordersTotal.Count;
        if (resultCount == 0)
        {
            Notificador.Mostrar("No se han encontrado productos para los criterios seleccionados.");
            GRD_Orders.DataSource = null;
            GRD_Orders.DataBind();
        }
        else
        {
            List<Order> orders = bll.GetOrders(startDate.Value, endDate.Value, status, criteria, pagina);

            if (orders.Count > 0)
            {

                GRD_Orders.DataSource = orders;
                GRD_Orders.DataBind();
            }
            else
            {
                Notificador.Mostrar("No existen ordenes de pedido para los filtros seleccionados.");
            }
        }
        PaginadorResultados.ShowPager(resultCount, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

    }
    protected void GRD_Orders_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {

        GRD_Orders.PageIndex = e.NewPageIndex;

        //int startRowIndex = 100;

        //if (e.NewPageIndex != 0)
        //{
        //    startRowIndex = e.NewPageIndex * 100;
        //}

        //CargarListado(startRowIndex);
        ////BindData();
        DateTime? startDate;
        DateTime? endDate;

        GetSelectedDateRange(TXT_Periodo.Text, out startDate, out endDate);
        Buscar(startDate, endDate, ObtenerEstadoSeleccionado(), string.Empty, e.NewPageIndex);

        //Buscar(TXT_BuscadorCriterios.Text, ObtenerEstadoSeleccionado(), ObtenerCriterioNumErrorSeleccionado(), e.NewPageIndex);
    }



    private void LoadOrders()
    {
        DateTime? startDate;
        DateTime? endDate;

        GetSelectedDateRange(TXT_Periodo.Text, out startDate, out endDate);

        Buscar(startDate, endDate, string.Empty, string.Empty,pagina);
    }

    /// <summary>
    /// Desmonta una cadena de texto con formato dd/mm/yyyy - dd/mm/yyyy para obetner dos objetos datetime que definen un rango
    /// </summary>
    /// <param name="dateRange"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    private void GetSelectedDateRange(string periodo, out DateTime? fechaInicio, out DateTime? fechaFin)
    {
        try
        {
            if (periodo.Trim() == string.Empty)
            {
                fechaInicio = null;
                fechaFin = null;
            }
            else
            {
                if (periodo.IndexOf('-') != -1)
                {
                    // Rango con dos fechas    
                    fechaInicio = DateTime.Parse(TXT_Periodo.Text.Substring(0, TXT_Periodo.Text.IndexOf('-')));
                    fechaFin = DateTime.Parse(TXT_Periodo.Text.Substring(TXT_Periodo.Text.IndexOf('-') + 2)).AddDays(1);
                }
                else
                {
                    // Solo fecha de inicio
                    fechaInicio = DateTime.Parse(periodo);
                    fechaFin = fechaInicio.Value.AddDays(1);
                }
            }
        }
        catch (Exception ex)
        {
            fechaInicio = null;
            fechaFin = null;
        }
    }

    private void LoadStatusFilter()
    {
        ListItem estadoItem;
        DDL_FiltroEstado.Items.Clear();

        estadoItem = new ListItem("Todos los estados", "");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Pending", "Pending");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("UnShipped", "UnShipped");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Shipped", "Shipped");
        DDL_FiltroEstado.Items.Add(estadoItem);

        estadoItem = new ListItem("Canceled", "Canceled");
        DDL_FiltroEstado.Items.Add(estadoItem);
    }

    protected void GRD_Orders_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {

            e.Row.CssClass = "divLoadData";
            Order order = (Order)e.Row.DataItem;

            try
            {

                HyperLink HPL_AmazonOrderId = (HyperLink)e.Row.FindControl("HPL_AmazonOrderId");
                Label LBL_PurchaseDate = (Label)e.Row.FindControl("LBL_PurchaseDate");
                Label LBL_IntegrationStatus = (Label)e.Row.FindControl("LBL_IntegrationStatus");

                Label LBL_Status = (Label)e.Row.FindControl("LBL_Status");
                Label LBL_ShippingService = (Label)e.Row.FindControl("LBL_ShippingService");
                Label LBL_OrderTotal = (Label)e.Row.FindControl("LBL_OrderTotal");
                Label LBL_OrderTotalCurrency = (Label)e.Row.FindControl("LBL_OrderTotalCurrency");
                Repeater RPT_OrderItems = (Repeater)e.Row.FindControl("RPT_OrderItems");
                


                HPL_AmazonOrderId.Text = order.AmazonOrderId;
                HPL_AmazonOrderId.NavigateUrl = "EditOrder.aspx?id=" + order.AmazonOrderId;
                LBL_PurchaseDate.Text = order.PurchaseDate.ToString("dd/MM/yyyy HH:mm:ss");
                LBL_Status.Text = order.OrderStatus.ToString();

                if (order.OrderTotal != null)
                {
                    LBL_OrderTotal.Text = order.OrderTotal.Amount;
                    LBL_OrderTotalCurrency.Text = order.OrderTotal.CurrencyCode;
                }

                LBL_ShippingService.Text = order.ShipmentServiceLevelCategory;



                if (order.IsNotified)
                {
                    LBL_IntegrationStatus.Text = "Notificado";
                    LBL_IntegrationStatus.CssClass = "label label-success";
                    LBL_IntegrationStatus.ToolTip = "Pedido notificado a Navision a fecha " + order.LastModifiedDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                }
                else
                {


                    if (order.OrderStatus.ToString() == "Pending" || order.OrderStatus.ToString() == "Canceled")
                    {
                        LBL_IntegrationStatus.Text = "Pendiente";
                        LBL_IntegrationStatus.CssClass = "label label-warning";
                        LBL_IntegrationStatus.ToolTip = "La orden no se encuentra en un estado adecuado para notificarse a Navision";
                    }
                    else
                    {
                        LBL_IntegrationStatus.Text = "Error";
                        LBL_IntegrationStatus.CssClass = "label label-important";
                        LBL_IntegrationStatus.ToolTip = order.NotificationError;
                    }


                }


                List<OrderItem> orderItems = new OrderItemBLL(_activeUser.Seller, _activeDestination).GetOrderItems(order.AmazonOrderId);

                if (orderItems != null && orderItems.Count > 0)
                {
                    RPT_OrderItems.DataSource = orderItems;
                    RPT_OrderItems.DataBind();
                }
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.ToString());
                return;
            }
        }
    }

    protected void RPT_OrderItems_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            OrderItem orderItem = (OrderItem)e.Item.DataItem;

            try
            {

                Label LBL_Name = (Label)e.Item.FindControl("LBL_Name");
                Label LBL_Quantity = (Label)e.Item.FindControl("LBL_Quantity");
                Label LBL_Sku = (Label)e.Item.FindControl("LBL_Sku");
                Label LBL_Provider = (Label)e.Item.FindControl("LBL_Provider");


                if (orderItem.Title.Length > 80)
                {
                    LBL_Name.Text = orderItem.Title.Substring(0, 80) + "...";
                }
                else
                {
                    LBL_Name.Text = orderItem.Title;
                }

                LBL_Name.ToolTip = orderItem.Title;
                LBL_Name.Attributes.Add("style", "font-weight: bold;");
                LBL_Quantity.Text = orderItem.QuantityOrdered.ToString();
                LBL_Sku.Text = orderItem.SellerSKU;

                ProviderBLL pbll = new ProviderBLL();
                if (!string.IsNullOrEmpty(orderItem.CIFProveedor))
                {
                    Provider provider = pbll.GetByCIF(orderItem.CIFProveedor, _activeUser.Seller.Id);
                    if (provider != null)
                    {
                        LBL_Provider.Text = string.Format("{0} ({1})", provider.Name, provider.Cif);
                        LBL_Provider.CssClass = "label label-success";
                        LBL_Provider.ToolTip = "Proveedor notificado a Navision, CIF notificado " + provider.Cif;
                    }
                    else
                    {
                        ProductDetail productDetail = new ProductDetailBLL().Get(_activeUser.Seller.Id, orderItem.SellerSKU);

                        if (productDetail != null)
                        {
                            LBL_Provider.Text = "---";// productDetail.Provider;
                            LBL_Provider.CssClass = "label label-important";
                            LBL_Provider.ToolTip = "No disponemos del proveedor notificado a navision, proveedor actual del producto " + productDetail.Provider + " ";
                        }
                    }
                }else
                {
                    ProductDetail productDetail = new ProductDetailBLL().Get(_activeUser.Seller.Id, orderItem.SellerSKU);

                    if (productDetail != null)
                    {
                        LBL_Provider.Text = "---";// productDetail.Provider;
                        LBL_Provider.CssClass = "label label-important";
                        LBL_Provider.ToolTip = "No disponemos del proveedor notificado a navision, proveedor actual del producto " + productDetail.Provider + " ";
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
    private string ObtenerEstadoSeleccionado()
    {
        if (DDL_FiltroEstado.SelectedValue == "-1")
            return null;
        else
            return DDL_FiltroEstado.SelectedValue;
    }

    protected void BTN_Filtrar_Click(object sender, EventArgs e)
    {
        try
        {
            DateTime? startDate;
            DateTime? endDate;

            GetSelectedDateRange(TXT_Periodo.Text, out startDate, out endDate);

            Buscar(startDate, endDate, ObtenerEstadoSeleccionado(), string.Empty,pagina);

         }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    protected void BTN_Buscar_Click(object sender, EventArgs e)
    {
        try
        {
            OrderBLL bll = new OrderBLL(_activeUser.Seller, _activeDestination);
            List<Order> orders = new List<Order>();

            Order order = bll.GetOrder(TXT_BuscadorCriterios.Text);

            if (order != null)
            {
                orders.Add(order);

                GRD_Orders.DataSource = orders;
                GRD_Orders.DataBind();
            }
            else
            {
                Notificador.Mostrar("No existen ningun pedido con el identificador <b>" + TXT_BuscadorCriterios.Text + "</b>.");
            }
            PaginadorResultados.ShowPager(orders.Count, Configuration.GetIntValue("RowsPerPage"), pagina + 1, true);

        }
        catch (Exception ex)
        {
            Notificador.Mostrar(ex.Message);
        }
    }

    #region PAGINADOR

    public void PaginadorResultados_Paginando(object sender, PagerEventArgs p)
    {
        try
        {
            pagina = p.page;
            DateTime? startDate;
            DateTime? endDate;

            GetSelectedDateRange(TXT_Periodo.Text, out startDate, out endDate);
            Buscar(startDate, endDate, ObtenerEstadoSeleccionado(), string.Empty,pagina);

        }
        catch (Exception Ex)
        {
            Notificador.Mostrar("Error en paginacion: " + Ex.ToString());
        }
    }

    #endregion

    #region InfiniteScroll
    [WebMethod]
    public static string GetOrders()
    {
        //return "<h1>SCROOOLLLLLLING</h1>";

        return @"<tr class='divLoadData'><td valign='top'><span id='ContentPlaceHolder1_GRD_Orders_LBL_PurchaseDate_1'>16/10/2013 01:17:37</span></td><td class='left_align'><p>
                            <a id='ContentPlaceHolder1_GRD_Orders_HPL_AmazonOrderId_1' href='EditOrder.aspx?id=002-1854263-3127419'>002-1854263-3127419</a>
                            <span id='ContentPlaceHolder1_GRD_Orders_LBL_IntegrationStatus_1' title='Pedido notificado a Navision a fecha 16/10/2013 16:23:10' class='label label-success'>Notificado</span></p>
                        
                                <span id='ContentPlaceHolder1_GRD_Orders_RPT_OrderItems_1_LBL_Name_0' title='CASA FRAN [Perfect Paperback] [2013] Fernando J. López' style='font-weight: bold;'>Las vidas que inventamos [Perfect Paperback] [2013] Fernando J. López</span>
                                <br />
                                Unidades:
                                <span id='ContentPlaceHolder1_GRD_Orders_RPT_OrderItems_1_LBL_Quantity_0'>100</span>
                                &nbsp; Sku:
                                <span id='ContentPlaceHolder1_GRD_Orders_RPT_OrderItems_1_LBL_Sku_0'>9788467008852</span>
                                &nbsp; Proveedor:
                                <span id='ContentPlaceHolder1_GRD_Orders_RPT_OrderItems_1_LBL_Provider_0'>THINK-TANK</span>
                                <br />
                            
                    </td><td valign='top'>
                        <span id='ContentPlaceHolder1_GRD_Orders_LBL_Status_1'>Unshipped</span>
                    </td><td valign='top'>
                        <span id='ContentPlaceHolder1_GRD_Orders_LBL_ShippingService_1'>Standard</span>
                    </td><td valign='top'>
                        <span id='ContentPlaceHolder1_GRD_Orders_LBL_OrderTotal_1'>31.46</span>&nbsp;<span id='ContentPlaceHolder1_GRD_Orders_LBL_OrderTotalCurrency_1'>USD</span>
                    </td>
		</tr>";

        //RecordCount = RecordCount + 10;
        //string Sql = "SELECT Title, DateCreated, Slug FROM be_Posts ORDER BY Title OFFSET " + FirstCount + " ROWS FETCH NEXT 10 ROWS ONLY";
        //FirstCount = RecordCount;
        //StringBuilder sb = new StringBuilder();
        //dt = new DataTable();
        //da = new SqlCeDataAdapter(Sql, con);
        //con.Open();
        //da.Fill(dt);

        //DataView dv = dt.DefaultView;

        //foreach (DataRowView row in dv)
        //{
        //    sb.AppendFormat("<p>Post Title" + " <strong>" + row["Title"] + "</strong>");
        //    sb.AppendFormat("<p>Post Date" + " <strong>" + row["DateCreated"] + "</strong>");
        //    sb.AppendFormat("<p>Slug" + " <strong>" + row["Slug"] + "</strong>");
        //    sb.AppendFormat("<hr/>");
        //}

        //sb.AppendFormat("<divstyle='height:15px;'></div>");
        //con.Close();
        //return sb.ToString();

    }

    #endregion
}