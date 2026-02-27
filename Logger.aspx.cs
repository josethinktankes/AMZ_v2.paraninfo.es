using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class Logger : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            string file = "C:\\Procesos\\AMZ\\AMZFileSystemWatcher\\log\\log_" + DateTime.Now.ToString("ddMMyyyy") + ".txt";

            if (File.Exists(file))
            {
                string[] lines = File.ReadAllLines(file);

                foreach (string line in lines)
                {
                    LBL_ActivityLog.Text += line + "<br/>";
                }

                LBL_ActivityLogError.Text = file;
            }
            else
            {
                LBL_ActivityLogError.Text = "No se encuentra \"" + file +"\"";
            }
        }
    }
}