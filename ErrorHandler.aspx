<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPages/DefaultLayout.master" AutoEventWireup="true" CodeFile="ErrorHandler.aspx.cs" Inherits="ErrorHandler" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="Styles/jquery/jquery.tablesorter.css" rel="stylesheet" />
    <link href="Styles/grid.css" rel="stylesheet" />
    <style>
        .resume-block {
            color: #595959;
            font-size: 12px;
            position: relative;
            top: -20px;
        }

        .ok {
            color: green;
        }

        .ko {
            color: red;
        }
    </style>

    <script src="Scripts/jquery/jquery.tablesorter.js" type="text/javascript" charset="utf-8"></script>
    <script src="Scripts/checkbox.tables.js" type="text/javascript" charset="utf-8"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="innertube">
        <h1>Detalle de ERROR</h1>
        <h2><asp:Literal ID="LIT_Product" runat="server"></asp:Literal></h2>
 
          <div class="container">
                <div class="row">
                    <div class="span12">
                        Código: (<asp:Literal ID="LIT_CodeError" runat="server"></asp:Literal>)
<%--                        <span class="help-block">Código de error </span>--%>
                    </div>
                </div>
            </div>
           <div class="container">
                <div class="row">
                    <div class="span12">
                        Información: (<asp:Literal ID="LIT_ResponseError" runat="server"></asp:Literal>)
<%--                        <span class="help-block">Informacion obtenida al intento de publicación</span>--%>
                    </div>
               </div>
                </div>
           <div class="container">
                <div class="row">
                    <div class="span12">
                        Fecha procesado: (<asp:Literal ID="LIT_LAstProcessing" runat="server"></asp:Literal>)
                        <span class="help-block">Fecha último intento de publicación </span>
                    </div>
                </div>
            </div>
<%--           <div class="container">
                <div class="row">
                    <div class="span12">
                        <hr />
                    </div>
                </div>
            </div>--%>
           <div class="container">
                <div class="row">
                    <div class="span7">
                    </div>
                    <div class="span1">
                    </div>
                    <div class="span2">
                        <span class="badge">Activos</span>
<%--                        <asp:Label ID="LBL_Activos" runat="server" CssClass="label-success">Activos</asp:Label>--%>
                    </div>
                    <div class="span2">
                        <span class="badge">Inactivos</span>
<%--                        <asp:Label ID="LBL_InActivos" runat="server"  CssClass="label-warning">Inactivos</asp:Label>--%>
                    </div>
                </div>
            </div>
           <div class="container">
                <div class="row">
                    <div class="span7">
                        Proveedores: 
                        <span class="help-block">Listado de proveedores del producto </span>
                    </div>
                    <div class="span1"></div>
                    <div class="span2">
                        <label class="info">
                            <asp:Literal ID="LIT_ActiveProvider" runat="server"></asp:Literal>
                        </label>
                    </div>
                    <div class="span2">
                        <label class="info">
                            <asp:Literal ID="LIT_BlockedProvider" runat="server"></asp:Literal>
                        </label>
                    </div>
                </div>
            </div>

        <hr />
        <div class="container">
                <div class="row">
                    <div class="span5">
                    <h1>Campos utilizados para generar FEED</h1>
                    </div>
                    <div class="span7">
                    <h2>Por defecto se utilizan los valores actuales del producto en caso de existir</h2>
                    </div>
               </div>
        </div>

<%--        <hr />--%>
        <div class="form-horizontal"  ID="frm_Publicar" runat="server">
        <div class="container">
                 <div class="row">
                    <div class="span4">
                         <h2>Coincidencias AWS</h2>
                        <div class="well">
                         <div id="myCarousel" class="carousel slide">
                            <ol class="carousel-indicators">
                                    <li data-target="#myCarousel" data-slide-to="0" class="active"></li>
                                    <li data-target="#myCarousel" data-slide-to="1"></li>
                                    <li data-target="#myCarousel" data-slide-to="2"></li>
                                </ol>
                                <!-- Carousel items -->
                                <div class="carousel-inner">
        
                                <div class="item active">
                                    <div class="row-fluid">
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                    </div><!--/row-fluid-->
                                </div><!--/item-->
                               <div class="item">
                                    <div class="row-fluid">
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                      <div class="span3"><a href="#x" class="thumbnail"><img src="https://images-eu.ssl-images-amazon.com/images/I/51dlcPfJjGL._SL160_.jpg" alt="Image" " style="max-width:100%;"></a></div>
                                    </div><!--/row-fluid-->
                                </div><!--/item-->
    
      
                                </div><!--/carousel-inner-->
     
                                <a class="left carousel-control" href="#myCarousel" data-slide="prev">‹</a>
                                <a class="right carousel-control" href="#myCarousel" data-slide="next">›</a>

                          </div>
                            </div>
                        </div>
<%--                    <div class="span2">
                    </div>--%>
                    <div class="span8">
                       <div class="control-group" runat="server" id="divProperties">
                        </div>
                    </div>
               </div>
<%--                  <div class="row">
                    <div class="span12">
                       <label class="info">
                            Tipo de producto: 
                        </label>
                    <asp:DropDownList ID="DDL_ProductType" CssClass="input-medium" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DDL_ProductType_SelectedIndexChanged">
                    </asp:DropDownList>
                     </div>
               </div>--%>
            </div>

        </div>
        <div class="navbar table-filters">
            <div class="navbar-inner">
                <div class="navbar-form pull-left">
                    <asp:LinkButton ID="BTN_Filtrar" CssClass="btn" runat="server" OnClick="BTN_GetProperties_Click"><span>Get AWS Properties</span></asp:LinkButton>
                    <asp:LinkButton ID="BTN_Publicar" CssClass="btn" runat="server" OnClick="BTN_Publicar_Click"><span>Publicar</span></asp:LinkButton>
                </div>
                
            </div>
        </div>
    </div>
</asp:Content>

