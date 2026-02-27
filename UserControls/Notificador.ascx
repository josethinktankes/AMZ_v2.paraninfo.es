<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Notificador.ascx.cs" Inherits="UserControls_Notificador" %>

<link href="Styles/jquery/jquery.messagebar.css" rel="stylesheet" />
<script type="text/javascript" src="Scripts/jquery/jquery.messagebar.js"></script>
<script type="text/javascript">

    $().ready(function () {

        if ($('#<%=HiddenFieldMensaje.ClientID %>').val() != '') {
            var textoMostrar = $('#<%=HiddenFieldMensaje.ClientID %>').val();
            //var estilo = $('#<%=HiddenFieldTipoMensaje.ClientID %>').val();

            //$.jGrowl(textoMostrar, { theme: estilo, sticky: true, position: 'center' });
            $('#message_bar').displayMessage({ message: textoMostrar });
            $('#<%=HiddenFieldMensaje.ClientID %>').val('');
        }
    });

</script>
<div id="message_bar"></div>
<asp:HiddenField runat="server" ID="HiddenFieldTipoMensaje" />
<asp:HiddenField runat="server" ID="HiddenFieldMensaje" />