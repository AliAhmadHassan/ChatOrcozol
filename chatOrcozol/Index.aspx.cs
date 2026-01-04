using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using chatOrcozol.BusinessLayer;
using System.Data;
using System.IO;
using System.Net;


namespace chatOrcozol
{
    public partial class Index : System.Web.UI.Page
    {

        //private Uri cobUri = new Uri("http://sql/Logados/Discador.aspx?Us=" + cUsuario.IdUsuario);
        //private Uri cobUri = new Uri("http://localhost:65061/WSiteCobNet/logados/discador.aspx?US=" + cUsuario.IdUsuario);

        [System.Web.Services.WebMethod]
        public static void AbandonSession()
        {
            string id = Cs_CommonFunction.GetId();
            
            Cs_CommonFunction.RemoveClientOnLine(id.ToInt32());
            BasePage.logOut();
            HttpContext.Current.Session.Abandon();
        }

        //protected void trocaClick(object sender, EventArgs e)
        //{
        //    frameCobnet.Attributes.Add("src", "http://sql/Logados/Acionamento/Atendimento/PesquisaCliente.aspx");

        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                Response.Redirect("~/Default.aspx");
            }
            if (!IsPostBack)
            {
                carregar();
                Cs_User cs_User = new Cs_User();
                lblUser.Text = cs_User.UserName;
                //imgUser.ImageUrl = Cs_CommonFunction.RelativePath + "UserImages/" + Convert.ToString(Session["UserImage"]);
                //lblUser.Attributes.Add("onclick", "setIUrl('profile.aspx?UserID=" + Session["UserID"] + "');");
                //imgUser.Attributes.Add("onclick", "setIUrl('profile.aspx?UserID=" + Session["UserID"] + "');");
                //lblUser.Attributes.Add("href", "#");
                //LoadNotifications();
            }

            lblUser.Text = Session["UserName"].ToString();

            //string s = "";
            //ClientScript.IsStartupScriptRegistered(Page.GetType(), s);
        }

        private void carregar()
        {
            frameCobnet.Attributes.Add("src", "Redir.aspx?Us=" + cUsuario.IdUsuario);   
        }


        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            chatOrcozol.BusinessLayer.Cs_CommonFunction.RemoveClientOnLine((int)Session["UserID"]);
            BasePage.logOut();
            Response.Redirect("~/Default.aspx");
        }

        //protected void lnkNotification_Click(object sender, EventArgs e)
        //{
        //    Cs_User cs_User = new Cs_User();
        //    DataTable dt = cs_User.GetNotification(Session["UserID"].ToString());
        //    if (dt.Rows.Count > 0)
        //    {
        //        LinkButton lnkFriendRequest = new LinkButton();
        //        lnkFriendRequest.ID = "lnkFriendRequest";
        //        DataRow[] drFreiendRequest = dt.Select("Type=1");
        //        lnkFriendRequest.Text = drFreiendRequest.Count() + " New Friend Request";
        //        lnkFriendRequest.Attributes.Add("href", "RequestNotification.aspx");
        //    }
        //}
    }
}

