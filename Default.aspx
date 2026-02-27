<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" EnableEventValidation="false" %>

<%@ Register Src="UserControls/Notificador.ascx" TagName="Notificador" TagPrefix="uc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <meta name="robots" content="noindex">
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.8.1.min.js"></script>
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="bootstrap/js/pending/bootstrap-modal.js"
        type="text/javascript"></script>
    <script src="https://accounts.google.com/gsi/client" async defer></script>

    <script type="text/javascript">

        var getUrlParameter = function getUrlParameter(sParam) {
            var sPageURL = window.location.search.substring(1),
                sURLVariables = sPageURL.split('&'),
                sParameterName,
                i;

            for (i = 0; i < sURLVariables.length; i++) {
                sParameterName = sURLVariables[i].split('=');

                if (sParameterName[0] === sParam) {
                    return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
                }
            }
        };
        const parseJwt = (token) => {
            try {
                return JSON.parse(atob(token.split('.')[1]));
            } catch (e) {
                return null;
            }
        };

        function onSignIn(CredentialResponse) {
            var gl = getUrlParameter('gl');
            if (gl == '1') {
                console.log('Logged in as: ' + CredentialResponse.credential);
            } else {
                const responsePayload = parseJwt(CredentialResponse.credential);

                console.log("ID: " + responsePayload.sub);
                console.log('Full Name: ' + responsePayload.name);
                console.log('Given Name: ' + responsePayload.given_name);
                console.log('Family Name: ' + responsePayload.family_name);
                console.log("Email: " + responsePayload.email);
                var response = 'Default.aspx?gl=1&eg=' + responsePayload.email;
                window.location.replace(response);

            }
        }
            </script>
 
    
    
       <style type="text/css">
        /* Override some defaults */
        html, body
        {
            background-color: #eee;
        }
        body
        {
            padding-top: 40px;
        }
        .container
        {
            width: 300px;
        }
        
        /* The white background content wrapper */
        .container > .content
        {
            background-color: #fff;
            padding: 20px;
            margin: 0 -20px;
            -webkit-border-radius: 10px 10px 10px 10px;
            -moz-border-radius: 10px 10px 10px 10px;
            border-radius: 10px 10px 10px 10px;
            -webkit-box-shadow: 0 1px 2px rgba(0,0,0,.15);
            -moz-box-shadow: 0 1px 2px rgba(0,0,0,.15);
            box-shadow: 0 1px 2px rgba(0,0,0,.15);
        }
        
        .login-form
        {
            margin-left: 65px;
        }
        
        legend
        {
            margin-right: -50px;
            font-weight: bold;
            color: #404040;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <uc1:Notificador ID="Notificador" runat="server" />
    <div class="container">
        <div class="content">
            <div class="row">
                <div class="login-form">
                    <h2>
                        AMZ</h2>
                    <form action="">
                    <fieldset>
<%--                       <div class="clearfix">
                            <asp:TextBox ID="TXT_Email" runat="server" ValidationGroup="Login" placeholder="Usuario"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFV_Email" runat="server" CssClass="" ControlToValidate="TXT_Email"
                                Display="Static" ValidationGroup="Login" Text="Introduce tu email"></asp:RequiredFieldValidator>
                        </div>
                        <div class="clearfix">
                            <asp:TextBox ID="TXT_Password" runat="server" TextMode="Password" ValidationGroup="Login"
                                placeholder="Contraseña"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RFV_Password" runat="server" CssClass="rojo" ControlToValidate="TXT_Password"
                                Display="Static" ValidationGroup="Login" Text="Introduce tu contraseña"></asp:RequiredFieldValidator>
                        </div>
                        <asp:LinkButton ID="LNK_Entrar" runat="server" CssClass="btn btn-primary" Text="Acceder"
                            ValidationGroup="Login" OnClick="LNK_Entrar_Click"></asp:LinkButton>--%>

                        <div id="DIV_info" runat="server">
                        <strong><asp:Literal ID="LIT_acceso" runat="server"></asp:Literal></strong>
                        </div>
                        <div id="g_id_onload"
                                 data-client_id="805754897349-l1uk7ag8vj8vdmt5n9t56939t4nr8534.apps.googleusercontent.com"
                                 data-callback="onSignIn">
                        </div>
                        <div  style="padding-top:10px;" class="g_id_signin" data-type="standard"></div>
                    </fieldset>
                    </form>
                </div>
            </div>
        </div>
    </div>
    <!-- /container -->
    <!-- Modal -->
    <div id="myModal" class="modal hide fade" tabindex="-1" role="dialog" aria-labelledby="myModalLabel"
        aria-hidden="true">
        <div class="modal-dialog modal-lg">
 <div class="modal-content">
            <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">
                ×</button>
            <h3 id="myModalLabel">
                Opciones disponibles</h3>
        </div>
        <div class="modal-body">
            <div class="row-fluid">
               <div class="span4">
                    <p>Selecciona la cuenta de vendedor:</p>
                    <asp:GridView ID="GRD_Sellers" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_Sellers_RowDataBound" OnRowCommand="GRD_Sellers_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Cuenta vendedor">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_Seller" runat="server" CommandName="Select"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
               </div>
               <div class="span4">
                   <p>Informacion de productos:</p>
                    <asp:GridView ID="GRD_Files" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_Files_RowDataBound" OnRowCommand="GRD_Files_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Ficheros de proveedores">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_File" runat="server" CommandName="Select"></asp:LinkButton>
                                    <asp:Label runat="server" ID="LBL_Alerta"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
<%--                   <p>Proveedores:</p>--%>
                    <asp:GridView ID="GRD_Provider" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_Provider_RowDataBound" OnRowCommand="GRD_Provider_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Listado de proveedores">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_Proveedor" runat="server" CommandName="Select"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:GridView ID="GRD_sinli" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_sinli_RowDataBound" OnRowCommand="GRD_sinli_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Listado de pedidos SINLI">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_Sinli" runat="server" CommandName="Select"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                                  </div>
               <div class="span4">
<%--                   <p>Informacion de Impuestos:</p>--%>

                    <asp:GridView ID="GRD_IVA" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_IVA_RowDataBound" OnRowCommand="GRD_IVA_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Configuración de Impuestos">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_Iva" runat="server" CommandName="Select"></asp:LinkButton>
                                    <asp:Label runat="server" ID="LBL_AlertaIVA"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
               </div>
               <div class="span4">
<%--                   <p>Rotacion Claves SP-Api</p>--%>

                    <asp:GridView ID="GRD_Rotacion" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRD_Rotacion_RowDataBound" OnRowCommand="GRD_Rotacion_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Fechas Rotación Claves sp-api">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_SellerRotacion" runat="server" CommandName="Select"></asp:LinkButton>
                                    <asp:Label runat="server" ID="LBL_AlertaSellerRotacion"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
               </div>
               <div class="span4">
<%--                   <p>Datos empresas de envío</p>--%>

                    <asp:GridView ID="GRDCarrier" runat="server" GridLines="none" AutoGenerateColumns="false"
                        CssClass="table table-striped" OnRowDataBound="GRDCarrier_RowDataBound" OnRowCommand="GRDCarrier_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderText="Datos empresas de envío">
                                <ItemTemplate>
                                    <i class="icon-share-alt"></i>
                                    <asp:LinkButton ID="LNK_Carriers" runat="server" CommandName="Select"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
               </div>
               
            </div>
        </div>
        <div class="modal-footer">
            <button class="btn btn-primary" data-dismiss="modal" aria-hidden="true">
                Salir</button>
        </div>
 </div>           </div>
    </div>
    <script type="text/javascript">
        function showModal() {
            $('#myModal').modal('show');
        }
    </script>
    </form>
</body>
</html>
