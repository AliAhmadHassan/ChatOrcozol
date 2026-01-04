using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using chatOrcozol.BusinessLayer;

namespace chatOrcozol
{
    public partial class chatCliente : System.Web.UI.Page, System.Web.UI.ICallbackEventHandler
    {
        private string _callBackStatus;

        [System.Web.Services.WebMethod]
        public static void AbandonSession()
        {
            string id = Cs_CommonFunction.GetId();
            BasePage.logOutSala(id.ToInt32());
            Cs_CommonFunction.RemoveClientOnLine(id.ToInt32());
            BasePage.logOut();
            HttpContext.Current.Session.Abandon();
        }

        protected void sairClick(object sender, EventArgs e)
        {
            try
            {
                string id = Cs_CommonFunction.GetId();
                BasePage.logOutSala(id.ToInt32());
                Cs_CommonFunction.RemoveClientOnLine(id.ToInt32());
                BasePage.logOut();
                HttpContext.Current.Session.Abandon();
                Response.Redirect("~/Devedor.aspx");
            }
            catch
            {
                Response.Redirect("~/Devedor.aspx");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Cs_CommonFunction.IsClienteLoggedIn())
                    carregarNome();
                else
                    Response.Redirect("~/Devedor.aspx");
            }
        }

        protected void Timer1_OnTick(object sender, EventArgs e)
        {
            
            using (dbChatDataContext db = new dbChatDataContext())
            {
                
                tbSala sala = db.tbSalas.Where(x => x.idSala == cUsuario.idSala).SingleOrDefault();


                if (sala != null && HttpContext.Current != null)
                {
                    if (!sala.ativo)
                    {
                        BasePage.logOut();
                        Response.Redirect("devedor.aspx");
                    }

                }
                else
                {
                    BasePage.logOut();
                    Response.Redirect("devedor.aspx");
                }

            }
        }

        private void carregarNome()
        {
            
            lblNome.Text = Cs_CommonFunction.GetName() ;
            hid.Value = Cs_CommonFunction.GetId();
            hidNm.Value = lblNome.Text;
        }

        #region ICallbackEventHandler Members

        string System.Web.UI.ICallbackEventHandler.GetCallbackResult()
        {
            return _callBackStatus;
        }

        void System.Web.UI.ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
        {
            _callBackStatus = "failed";

            string id = Cs_CommonFunction.GetId();
            

            _callBackStatus = "success";
        }

        #endregion
    }
}