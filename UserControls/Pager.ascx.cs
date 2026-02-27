using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Collections.Specialized;


public class PagerEventArgs : EventArgs
{
    public int page;

    public PagerEventArgs(int page)
    {
        this.page = page;
    }
}

public partial class UserControls_Pager : System.Web.UI.UserControl
{
    public delegate void PagerEventHandler(object sender, PagerEventArgs p);
    public event PagerEventHandler Paging;

    #region Properties

    
    private int resultCount;

    /// <summary>
    /// Numero total de resultados
    /// </summary>
    public int ResultCount
    {
        get { return resultCount; }
        set { resultCount = value; }
    }
    
    
    private int resultPerPage;

    /// <summary>
    /// Numero de resultados por página
    /// </summary>
    public int ResultPerPage
    {
        get { return resultPerPage; }
        set { resultPerPage = value; }
    }

    
    private int currentPage;

    /// <summary>
    /// Pagina seleccionada del paginador
    /// </summary>
    public int CurrentPage
    {
        get { return currentPage; }
        set { currentPage = value; }
    }

    
    private bool showSummary;

    /// <summary>
    /// Indica si debe mostrarse la leyenda resumen del paginador
    /// </summary>
    public bool ShowSummary
    {
        get { return showSummary; }
        set { showSummary = value; }
    }

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {

    }


    #region Paging by Event
    /// <summary>
    /// Presenta un paginador que eleva el evento Paging al WebForm contenedor cuando el usuario pulsa sobre alguno de sus elementos.
    /// El WebForm contendor deberá definir:
    /// 1. Definir método manejador del evento Paging:
    ///   [Pager].Paging += new UserControls_Paginador.PagerEventHandler([Pager]_Paging); NOTA: sustituir [Pager] por el nombre del control
    /// 2. Método manejador del evento Paging:
    /// public void [Pager]_Paging(object sender, PaginadorEventArgs p) // NOTA: en p.page esta el valor de la pagina seleccionada por el usuario
    /// </summary>
    public void ShowPager(int resultCount, int resultPerPage, int currentPage, bool showSummary)
    {
        this.resultCount = resultCount;
        this.resultPerPage = resultPerPage;
        this.currentPage = currentPage;
        this.showSummary = showSummary;

        ShowPager();
    }

    
    private void ShowPager()
    {
        int paginaInicial = 1;
        int paginaFinal = 0;
        int pageRange = 10;

        int pageCount;
        if ((ResultPerPage > 0) && (ResultCount % ResultPerPage) == 0)
        {
            pageCount = ResultCount / ResultPerPage;
        }
        else pageCount = ResultCount / ResultPerPage + 1;

        BLT_Pager.DisplayMode = BulletedListDisplayMode.LinkButton;

        BLT_Pager.Items.Clear();

        // Si hay mas de una pagina y la pagina seleccionada no es la primera mostramos el enlace Anterior
        if ((pageCount > 1) && (CurrentPage > 1))
        {
            BLT_Pager.Items.Add(new ListItem("Anterior", (currentPage - 2).ToString()));
        }

        if ((currentPage - pageRange) > 0)
        {
            paginaInicial = currentPage - pageRange;
        }

        if (pageCount < (currentPage + pageRange - 1))
        {
            paginaFinal = pageCount;
        }
        else
        {
            paginaFinal = currentPage + pageRange - 1;
        }

        for (int i = paginaInicial; i <= paginaFinal; i++)
        {
            if (i == currentPage)
            {
                ListItem item = new ListItem(i.ToString(), "", false);
                item.Attributes.Add("class", "selected");
                BLT_Pager.Items.Add(item);
            }
            else
            {
                BLT_Pager.Items.Add(new ListItem(i.ToString(), (i - 1).ToString()));
            }
        }
        if ((pageCount > 1) && (currentPage < pageCount))
        {
            BLT_Pager.Items.Add(new ListItem("Siguiente", currentPage.ToString()));
        }

        BLT_Pager.DataBind();

        if (showSummary && BLT_Pager.Items.Count > 0)
        {
            PagerSummaryContainer.Visible = true;

            int primerResultadoPaginacion = ((currentPage - 1) * resultPerPage) + 1;
            int ultimoResultadoPaginacion = ((currentPage - 1) * resultPerPage) + resultPerPage;

            if (ultimoResultadoPaginacion > resultCount)
            {
                ultimoResultadoPaginacion = resultCount;
            }

            LBL_Resumen.Text = string.Format("Mostrando resultados del {0} al {1} de {2}.", primerResultadoPaginacion, ultimoResultadoPaginacion, resultCount);
        }
        else
        {
            PagerSummaryContainer.Visible = false;
        }
    }

    #endregion

    #region Paging by Querystring

    public void ShowPager(int resultCount, int resultPerPage, int currentPage, bool showSummary, string requestUrl, NameValueCollection parameters)
    {
        int firstPageToShow = 1;
        int lastPageToShow = 0;
        int pageRange = 10;

        int pageCount = resultCount / resultPerPage;

        BLT_Pager.DisplayMode = BulletedListDisplayMode.HyperLink;

        StringBuilder output = new StringBuilder();

        output.Append("<ul class=\"pager\">");

        if ((pageCount > 1) && (currentPage > 1))
        {
            output.AppendFormat("<li><a href=\"{0}page={1}\">{2}</a></li>", CreateUrl(requestUrl, parameters), currentPage - 2, "Anterior");
        }

        if ((currentPage - pageRange) > 0)
        {
            firstPageToShow = currentPage - pageRange;
        }

        if (pageCount < (currentPage + pageRange - 1))
        {
            lastPageToShow = pageCount;
        }
        else
        {
            lastPageToShow = currentPage + pageRange - 1;
        }

        for (int i = firstPageToShow; i <= lastPageToShow; i++)
        {
            if (i == currentPage)
            {
                output.AppendFormat("<li class=\"selected\"><a href='#'>{0}</a></li>", i);
            }
            else
            {
                output.AppendFormat("<li><a href=\"{0}page={1}\">{2}</a></li>", CreateUrl(requestUrl, parameters), (i - 1), i);
            }
        }
        if ((pageCount > 1) && (currentPage < pageCount))
        {
            output.AppendFormat("<li><a href=\"{0}page={1}\">{2}</a></li>", CreateUrl(requestUrl, parameters), currentPage, "Siguiente");
        }
        output.Append("</ul>");

        if (showSummary)
        {
            int primerResultadoPaginacion = ((currentPage - 1) * resultPerPage) + 1;
            int ultimoResultadoPaginacion = ((currentPage - 1) * resultPerPage) + resultPerPage;

            if (ultimoResultadoPaginacion > resultCount)
            {
                ultimoResultadoPaginacion = resultCount;
            }

            output.Append("<div id=\"PagerSummaryContainer\">");
            output.AppendFormat("<span>Mostrando resultados del {0} al {1} de {2}.</span>", primerResultadoPaginacion, ultimoResultadoPaginacion, resultCount);
            output.Append("</div>");
        }

        PagerContainer.InnerHtml = output.ToString();
    }

    protected string CreateUrl(string url, NameValueCollection parameters)
    {
        url += "?";

        foreach (string key in parameters.AllKeys)
        {
            url += string.Format("{0}={1}&", key, parameters[key]);
        }

        return url;
    }

    #endregion

    #region Events

    protected void Pager_Click(object sender, BulletedListEventArgs e)
    {
        BulletedList BLT_Pager = (BulletedList)sender;
        int page = int.Parse(BLT_Pager.Items[e.Index].Value);
        this.Paging(this, new PagerEventArgs(page));

    }

    #endregion
}