using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace chatOrcozol
{
    public partial class Redir : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Request.QueryString.Count > 0)
            {
                string id = Request.QueryString["US"].ToString();
                //Response.Redirect("http://localhost:65061/WSiteCobNet/Logados/Discador.aspx?Us=" + id);


                Response.Redirect("http://192.168.20.162/Logados/Discador.aspx?Us=" + id);
            }

        }
    }
}