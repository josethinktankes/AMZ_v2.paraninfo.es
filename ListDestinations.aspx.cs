using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Text;
using System.IO;
using AmazonRepricingClasses.BLL;
using AmazonRepricingClasses.DTO;
using AmazonRepricingClasses.Utils;

public partial class ListDestinations : System.Web.UI.Page
{
    private User _activeUser
    {
        get { return (User)Session["ActiveUser"]; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (_activeUser != null)
            {
                List();
            }
            else
            {
                // Perdida de session
                Response.Redirect("/Default.aspx");
            }
        }
    }


    private void List()
    {
        DestinationBLL bll = new DestinationBLL();

        List<Destination> results = bll.List(_activeUser.Seller.Id);


        if (results != null && results.Count == 0)
        {
            Notificador.Mostrar(HttpContext.GetGlobalResourceObject("NotifierMessagesResource", "ListProducts_NoResults").ToString());
            GRD_Libros.DataSource = null;
            GRD_Libros.DataBind();
        }
        else
        {
            GRD_Libros.DataSource = results;
            GRD_Libros.DataBind();

            MakeAccessible(GRD_Libros);
        }
    }

    protected void GRD_Libros_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Destination destination = (Destination)e.Row.DataItem;

            LinkButton LNK_SelectDestination = (LinkButton)e.Row.FindControl("LNK_SelectDestination");
            LinkButton LNK_ViewResume = (LinkButton)e.Row.FindControl("LNK_ViewResume");
            LinkButton LNK_ConfigureDestination = (LinkButton)e.Row.FindControl("LNK_ConfigureDestination");
            Literal LBL_ProductsResume = (Literal)e.Row.FindControl("LBL_ProductsResume");
            Literal LBL_ScoreProductsResume = (Literal)e.Row.FindControl("LBL_ScoreProductsResume");
            Label LBL_Blocked = (Label)e.Row.FindControl("LBL_Blocked");

            LNK_SelectDestination.Text = destination.Name;
            LNK_SelectDestination.CommandArgument = destination.Id.ToString();
            LNK_ConfigureDestination.CommandArgument = destination.Id.ToString();
            LNK_ViewResume.CommandArgument = destination.Id.ToString();

            ProductBLL bll = new ProductBLL(_activeUser.Seller, destination);

            //int countProducts = bll.GetNumberOfProducts();
            //int countActiveProducts = bll.GetNumberOfProducts(Constants.ProductStates.ACTIVE);
            //int countActiveProductsWithStock = bll.GetNumberOfProducts(Constants.ProductStates.ACTIVE, true);
            //int countScoreProducts = bll.GetNumberOfScoreProducts(Constants.ProductStates.ACTIVE);
            //int countScoreProductsWithStock = bll.GetNumberOfScoreProductsWithStock(Constants.ProductStates.ACTIVE);
            
            //LBL_ProductsResume.Text = string.Format("Dispone de <b>{0} productos publicados</b>, {2} de ellos con stock para este mercado de un total de {1} productos cargados en la herramienta.", countActiveProducts, countProducts, countActiveProductsWithStock);
            //LBL_ScoreProductsResume.Text = string.Format("<b>{0} de sus productos publicados disponen del mejor precio venta en este mercado de los cuales {1} tienen disponibilidad.</b>", countScoreProducts, countScoreProductsWithStock);

            if (destination.Blocked || _activeUser.Seller.Blocked)
            {
                LBL_Blocked.Visible = true;
                LBL_Blocked.Text = "Bloqueado";

                LBL_Blocked.ToolTip = _activeUser.Seller.Blocked ? "Vendedor bloqueado" : "Mercado bloqueado";
            }
            else
            {
                LBL_Blocked.Visible = false;
            }

        }
    }

    protected void GRD_Libros_RowCommand(Object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Admin")
        {
            int destinationID = int.Parse(e.CommandArgument.ToString());

            try
            {
                Response.Redirect("EditDestination.aspx?id=" + destinationID);
            }
            catch (Exception ex)
            {
                Notificador.Mostrar(ex.Message);
            }
        }
        else if (e.CommandName == "Resume")
        {
            try
            {
                int destinationID = int.Parse(e.CommandArgument.ToString());

                Destination destination = new DestinationBLL().Get(destinationID);

                var viewRow = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);

                Literal LBL_ProductsResume = (Literal)viewRow.FindControl("LBL_ProductsResume");
                Literal LBL_ScoreProductsResume = (Literal)viewRow.FindControl("LBL_ScoreProductsResume");
                LinkButton LNK_ViewResume = (LinkButton)viewRow.FindControl("LNK_ViewResume");

                ProductBLL bll = new ProductBLL(_activeUser.Seller, destination);

                int countProducts = bll.GetNumberOfProducts();
                int countActiveProducts = bll.GetNumberOfProducts(Constants.ProductStates.ACTIVE);
                int countActiveProductsWithStock = bll.GetNumberOfProducts(Constants.ProductStates.ACTIVE, true);
                int countScoreProducts = bll.GetNumberOfScoreProducts(Constants.ProductStates.ACTIVE);
                int countScoreProductsWithStock = bll.GetNumberOfScoreProductsWithStock(Constants.ProductStates.ACTIVE);

                LBL_ProductsResume.Text = string.Format("Dispone de <b>{0} productos publicados</b>, {2} de ellos con stock para este mercado de un total de {1} productos cargados en la herramienta.", countActiveProducts, countProducts, countActiveProductsWithStock);
                LBL_ScoreProductsResume.Text = string.Format("<b>{0} de sus productos publicados disponen del mejor precio venta en este mercado de los cuales {1} tienen disponibilidad.</b>", countScoreProducts, countScoreProductsWithStock);
                LNK_ViewResume.Visible = false;
            }
            catch (Exception ex)
            {
                Notificador.Mostrar("Se ha producido un error al cargar el resumen de totales por mercado: " + ex.Message);
            }
        }
        else if (e.CommandName == "Select")
        {
            int destinationID = int.Parse(e.CommandArgument.ToString());

            try
            {
                DestinationBLL destinationBLL = new DestinationBLL();

                Destination activeDestination = destinationBLL.Get(destinationID);

                if (activeDestination != null)
                {

                    //decimal updatedExchangeRatio = AmazonRepricingClasses.Utils.Currency.GetCurrencyExchangeRatio(_activeUser.Seller.Currency, activeDestination.Currency);

                    //if((updatedExchangeRatio <= (activeDestination.ExchangeRatio + decimal.Parse("0,20"))) && (updatedExchangeRatio >= (activeDestination.ExchangeRatio - decimal.Parse("0,20"))))
                    //{
                    //    activeDestination.ExchangeRatio = updatedExchangeRatio;
                    //    destinationBLL.Update(activeDestination);
                    //}
                    //else
                    //{
                    //    updatedExchangeRatio = activeDestination.ExchangeRatio.Value;
                    //}
                    //Session.Add("ActiveDestination", activeDestination);
                    //Session.Add("ActiveExchangeRatio", updatedExchangeRatio);

                    Session.Add("ActiveDestination", activeDestination);
                    Session.Add("ActiveExchangeRatio", activeDestination.ExchangeRatio.Value);

                    Response.Redirect("ListProducts.aspx");
                }
                else
                {
                    Notificador.Mostrar("No se ha podido cargar la entidad Destination con ID=" + destinationID.ToString());
                }

                
                
            }
            catch (Exception ex)
            {             
                Notificador.Mostrar("Se ha producido un error al cargar el mercado seleccionado: " + ex.Message);
            }
        }
    }

    public override void VerifyRenderingInServerForm(Control control) { }

    
    private void MakeAccessible(GridView grid)
    {
        if (grid.Rows.Count > 0)
        {
            //This replaces <td> with <th> and adds the scope attribute
            grid.UseAccessibleHeader = true;

            //This will add the <thead> and <tbody> elements
            grid.HeaderRow.TableSection = TableRowSection.TableHeader;
        }
    }


    
}
