using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControls_Notificador : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public void Mostrar(string mensaje)
    {
        Mensaje = mensaje;

    }
    
    //public void Mostrar(string mensaje, TipoMensaje tipoMensaje = TipoMensaje.Notice)
    //{
    //    Mensaje = mensaje;

    //    switch (tipoMensaje)
    //    {
    //        case TipoMensaje.Error:
    //            TipoMensajeNotificador = "modal_alert ma_error";
    //            break;

    //        case TipoMensaje.Notice:
    //            TipoMensajeNotificador = "modal_alert ma_warning";
    //            break;

    //        case TipoMensaje.Success:
    //            TipoMensajeNotificador = "modal_alert ma_ok";

    //            break;
    //    }
    //}

    public void Iniciar()
    {
        Mensaje = string.Empty;
    }

    private string TipoMensajeNotificador
    {
        set
        {
            HiddenFieldTipoMensaje.Value = value;
        }
    }

    private string Mensaje
    {
        set { HiddenFieldMensaje.Value = value; }
    }
}
