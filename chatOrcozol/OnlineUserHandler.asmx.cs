using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using chatOrcozol.BusinessLayer;
using System.Data;
using chatOrcozol;


namespace chatOrcozol
{
    /// <summary>
    /// Summary description for OnlineUserHandler
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    [Serializable]
    public class OnlineUserHandler : System.Web.Services.WebService
    {

        private static object ThisLock = new object();

        
        [WebMethod(EnableSession = true)]
        public string GetUserName(int id)
        {
            bool sj = System.Web.Security.FormsAuthentication.IsEnabled;

            string nome = string.Empty;
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                return string.Empty;
            }
            using (dbChatDataContext db = new dbChatDataContext())
            {
                var dados = db.tbClientes.Where(x=>x.idCliente == id).SingleOrDefault();
                if( dados != null)
                    if( dados.idCliente > 0)
                        nome = dados.cliente;
                

            }

            
            return nome;
        }

        [WebMethod(EnableSession = true)]
        public List<Cs_OnlineUser> GetOnlineUsers()
        {
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                return new List<Cs_OnlineUser>();
            }
            List<int> listaTalking = Cs_CommonFunction.GetClientInChat(Convert.ToInt32(Cs_CommonFunction.GetUserId()));

            List<tbCliente> list_User = new List<tbCliente>();
            list_User = Cs_CommonFunction.GetClientOnLine();
            List<Cs_OnlineUser> lst = new List<Cs_OnlineUser>();
            foreach (tbCliente c in list_User)
            {
                Cs_OnlineUser uOnLine = new Cs_OnlineUser();
                uOnLine.UserID = c.idCliente.ToString();
                uOnLine.UserImage = "";
                uOnLine.UserName = c.cliente;
                uOnLine.UserStatus = "1";
                uOnLine.UserTalking = 0;
                uOnLine.UserCpf = c.cpf;
                uOnLine.UserEmail = c.email;
                lst.Add(uOnLine);
            }
            using (dbChatDataContext db = new dbChatDataContext())
            {
                var dados = (from p in db.tbClientes
                             where
                             listaTalking.Contains(p.idCliente)
                             select p).ToList();

                foreach (tbCliente c in dados)
                {
                    Cs_OnlineUser uOnLine = new Cs_OnlineUser();
                    uOnLine.UserID = c.idCliente.ToString();
                    uOnLine.UserImage = "";
                    uOnLine.UserName = c.cliente;
                    uOnLine.UserCpf = c.cpf;
                    uOnLine.UserEmail = c.email;
                    uOnLine.UserStatus = "1";
                    uOnLine.UserTalking = 1;
                    lst.Add(uOnLine);
                }
            }

            return lst;
        }

        [WebMethod(EnableSession = true)]
        public void RemoveFromLstOnLine(string idCliente, string nomeCliente)
        {
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                return;
            }
            lock (ThisLock)
            {
                Cs_CommonFunction.RemoveClientLst(Convert.ToInt32(idCliente));

                Cs_Sala soSala = Cs_CommonFunction.GetClienteSala(idCliente.ToInt32());
                List<Cs_Chat> listaToda = Cs_Chat.GetAllChatForRoomId(soSala.idSala);
                if (listaToda.Count == 0)
                    listaToda = Cs_Chat.GetLastChat(idCliente.ToInt32());

                foreach (Cs_Chat c in listaToda)
                    Cs_Chat.insereChat(idCliente.ToInt32(), c);

                if (Cs_CommonFunction.SalaComUsuario(Convert.ToInt32(idCliente)))
                {
                    
                    return;
                }
                else
                {
                    Cs_Sala sala = Cs_CommonFunction.GetClienteSala(idCliente.ToInt32());
                    sala.User_Id = Convert.ToInt32(Cs_CommonFunction.GetUserId());
                    sala.nomeUsuario = Cs_CommonFunction.GetUserName();
                    Cs_CommonFunction.AtualizaClienteSala(sala);
                }
            }
        }

        [WebMethod(EnableSession = true)]
        public Cs_Chat PostChildChat(string value, string to)
        {
            Cs_Chat cs_Chat = new Cs_Chat();
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                return cs_Chat;
            }
            lock (ThisLock)
            {
                value = value + Convert.ToChar(13) + Environment.NewLine;
            
                cs_Chat.From = Cs_CommonFunction.GetUserId();
                cs_Chat.iFrom = Convert.ToInt32(Cs_CommonFunction.GetUserId());
                cs_Chat.FromName = Cs_CommonFunction.GetUserName();
                cs_Chat.Message = value;

                Cs_Sala sala = Cs_CommonFunction.GetClienteSala(to.ToInt32());
                if (sala != null)
                {
                    if (sala.idSala > 0)
                    {
                        cs_Chat.idSala = sala.idSala;
                        string nUsu = string.Empty;

                        cs_Chat.iTo = Convert.ToInt32(to);

                        tbCliente cliente;
                        using (dbChatDataContext db = new dbChatDataContext())
                        {
                            cliente = db.tbClientes.Where(x => x.idCliente == Convert.ToInt32(to)).SingleOrDefault();
                        }
                        cs_Chat.clienteLeu = false;
                        cs_Chat.dtMsg = DateTime.Now;
                        cs_Chat.To = cliente.cliente;
                        cs_Chat.ToName = cliente.cliente;
                        cs_Chat.usuarioLeu = true;
                        cs_Chat.idUsuario = cs_Chat.iFrom;


                        cs_Chat.ChatId = cs_Chat.SaveChatUser();
                        Cs_Chat.insereChat(Convert.ToInt32(to), cs_Chat);
                        return cs_Chat;
                    }
                }
                return cs_Chat;
            }
        }
        

        [WebMethod(EnableSession = true)]
        public Cs_OnlineUser PostClienteChat(string value, string to)
        {
            Cs_OnlineUser cUline = new Cs_OnlineUser();
            cUline.UserStatus = "0";
            if (!Cs_CommonFunction.IsClienteLoggedIn())
            {
                BasePage.logOut();
                return cUline;
            }
            lock (ThisLock)
            {
                Cs_Chat cs_Chat = new Cs_Chat();
                cs_Chat.From = Cs_CommonFunction.GetId();
                cs_Chat.iFrom = Convert.ToInt32(Cs_CommonFunction.GetId());
                cs_Chat.FromName = Cs_CommonFunction.GetName();
                cs_Chat.Message = value;

                int idUs = 0;
                string nUsu = string.Empty;
                Cs_CommonFunction.retornaUsuarioChat(Convert.ToInt32(cs_Chat.From), out idUs, out nUsu);
                cs_Chat.iTo = idUs;
                if (idUs <= 0)
                    return cUline;
                Cs_Sala sala = Cs_CommonFunction.GetClienteSala(cs_Chat.iFrom);
                cs_Chat.idSala = sala.idSala;
                cs_Chat.clienteLeu = true;
                cs_Chat.dtMsg = DateTime.Now;
                cs_Chat.To = nUsu;
                cs_Chat.ToName = nUsu;
                cs_Chat.usuarioLeu = false;
                cs_Chat.idCliente = cs_Chat.iFrom;

                cUline.UserName = cs_Chat.FromName;
                cUline.UserStatus = "1";
                cs_Chat.ChatId = cs_Chat.SaveChatCliente();
                Cs_Chat.insereChat(cs_Chat.idCliente, cs_Chat);
                return cUline;
            }
        }


        [WebMethod(EnableSession = true)]
        public List<Cs_Chat> GetChildMessages()
        {
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                BasePage.logOut();
                
                return new List<Cs_Chat>();
                
            }
            lock (ThisLock)
            {

                List<Cs_Chat> list_Chat = new List<Cs_Chat>();

                string UserID = Session["UserID"].ToString();
                using (dbChatDataContext db = new dbChatDataContext())
                {
                    list_Chat = Cs_Chat.GetChatByUserId(Convert.ToInt32(Cs_CommonFunction.GetUserId()));

                    return list_Chat;

                }


            }
        }

        [WebMethod(EnableSession = true)]
        public string SalaAtiva()
        {
            if (!Cs_CommonFunction.IsUserLoggedIn())
            {
                return "false";
            }
            string ret = "false";
            using (dbChatDataContext db = new dbChatDataContext())
            {
                Cs_Sala s = Cs_CommonFunction.GetClienteSala(Convert.ToInt32( Cs_CommonFunction.GetId()));
                tbSala sala = db.tbSalas.Where(x => x.idSala == s.idSala).SingleOrDefault();
                if (sala != null)
                {
                    if (sala.ativo)
                        return "true";
                    else
                        return ret;
                }
                return ret;
                    
            }
        }

        [WebMethod(EnableSession = true)]
        public List<Cs_Chat> GetChildMessagesCliente()
        {
            
            if (!Cs_CommonFunction.IsClienteLoggedIn())
            {
                BasePage.logOut();
                return new List<Cs_Chat>();
            }
            lock (ThisLock)
            {
                List<Cs_Chat> list_Chat = new List<Cs_Chat>();
                string UserID = Session["clienteID"].ToString();
                
                list_Chat = Cs_Chat.retornaChatClienteNaoLido(Convert.ToInt32(UserID));
                
                return list_Chat;
            }
        }

        //[WebMethod(EnableSession = true)]
        //public void SendFriendRequest(string userID, int privacy)
        //{
        //    if (!Cs_CommonFunction.IsUserLoggedIn())
        //    {
        //        return;
        //    }
        //    _Cs_Friend cs_Friend = new _Cs_Friend();
        //    int CurrentUserID = (int)Session["UserID"];
        //    cs_Friend.SendFriendRequest(userID, CurrentUserID, privacy);
        //}

        //[WebMethod(EnableSession = true)]
        //public void ApproveRejectRequest(string notificationID, string action)
        //{
        //    if (!Cs_CommonFunction.IsUserLoggedIn())
        //    {
        //        return;
        //    }
        //    _Cs_Friend cs_Friend = new _Cs_Friend();
        //    int CurrentUserID = (int)Session["UserID"];
        //    cs_Friend.ApproveRejectRequest(notificationID, action);
        //}


        //[WebMethod(EnableSession = true)]
        //public List<Cs_Post> FetchPost(int count)
        //{
        //    if (!Cs_CommonFunction.IsUserLoggedIn())
        //    {
        //        return new List<Cs_Post>();
        //    }
        //    int userID = Convert.ToInt32(Session["UserID"]);
        //    Cs_Post cs_Post = new Cs_Post();
        //    List<Cs_Post> listPost = cs_Post.FetchPost(userID, count);
        //    return listPost;
        //}


        //[WebMethod(EnableSession = true)]
        //public List<object> SearchFrindList(string searchTerm)
        //{
        //    if (!Cs_CommonFunction.IsUserLoggedIn())
        //    {
        //        return new List<object>();
        //    }
        //    _Cs_Friend cs_friend = new _Cs_Friend();
        //    string userID = Convert.ToString(Session["UserID"]);

        //    DataTable dt = cs_friend.SearchFriend(searchTerm, userID);

        //    List<object> listObject = new List<object>();
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        listObject.Add(new { Image = Cs_CommonFunction.RelativePath + "UserImages/" + dr["Image"].ToString(), UserName = dr["UserName"].ToString(), UserID = dr["UserID"].ToString() });
        //    }
        //    return listObject;
        //    //if (dt.Rows.Count > 0)
        //    //{
        //    //    Table tbl = new Table();
        //    //    tbl.Attributes.Add("Width", "100%");
        //    //    tbl.CssClass = "tblSearch";
        //    //    tbl.CellPadding = 0;
        //    //    tbl.CellSpacing = 0;

        //    //    for (int i = 0; i < dt.Rows.Count; i++)
        //    //    {
        //    //        TableRow tblRow = new TableRow();
        //    //        TableRow tblRow2 = new TableRow();

        //    //        TableCell tblCellImg = new TableCell();
        //    //        tblCellImg.Width = 30;
        //    //        Image img = new Image();
        //    //        img.ID = "usrImg" + i;
        //    //        img.Height = 40;
        //    //        img.Width = 40;
        //    //        if (Convert.ToString(dt.Rows[i]["Image"]) != "")
        //    //        {
        //    //            img.ImageUrl = Cs_CommonFunction.RelativePath + "UserImages/" + Convert.ToString(dt.Rows[i]["Image"]);
        //    //        }
        //    //        else
        //    //        {
        //    //            img.ImageUrl = Cs_CommonFunction.RelativePath + "UserImages/" + "LotusFlower.jpeg";
        //    //        }
        //    //        tblCellImg.Controls.Add(img);

        //    //        TableCell tblCell0 = new TableCell();
        //    //        tblCell0.Width = 20;
        //    //        Label lblName = new Label();
        //    //        lblName.ID = "lnkButton" + i;
        //    //        lblName.Text = Convert.ToString(dt.Rows[i]["UserName"]).Trim();
        //    //        tblCell0.Controls.Add(lblName);

        //    //        TableCell tblCell = new TableCell();
        //    //        tblCell.Width = 20;
        //    //        int sendRequest = 1;

        //    //        if (string.IsNullOrEmpty(Convert.ToString(dt.Rows[i]["RequestStatus"])) || Convert.ToString(dt.Rows[i]["RequestStatus"]) == "3")
        //    //        {
        //    //            if (Convert.ToString(dt.Rows[i]["RequestStatus"]) == "3")
        //    //            {
        //    //                LinkButton lnkSendRequest = new LinkButton();
        //    //                lnkSendRequest.ID = "lnkButton2" + i;
        //    //                lnkSendRequest.ForeColor = System.Drawing.Color.Blue;
        //    //                lnkSendRequest.Text = "Request Sent";
        //    //                lnkSendRequest.Attributes.Add("href", "javascript:void(0);");
        //    //                lnkSendRequest.OnClientClick = "false;";
        //    //                tblCell.Controls.Add(lnkSendRequest);
        //    //            }
        //    //            else
        //    //            {
        //    //                LinkButton lnkSendRequest = new LinkButton();
        //    //                lnkSendRequest.ID = "lnkButton2" + i;
        //    //                lnkSendRequest.ForeColor = System.Drawing.Color.Green;
        //    //                lnkSendRequest.Text = "Send Request";
        //    //                lnkSendRequest.OnClientClick = "return sendFriendRequest(" + Convert.ToString(dt.Rows[i]["UserID"]) + ",this)";
        //    //                tblCell.Controls.Add(lnkSendRequest);
        //    //            }
        //    //        }
        //    //        else
        //    //        {
        //    //            sendRequest = 0;
        //    //        }


        //    //        TableCell tblCell1 = new TableCell();
        //    //        tblCell1.Width = 30;
        //    //        LinkButton lnkViewProfile = new LinkButton();
        //    //        lnkViewProfile.ID = "lnkButton3" + i;
        //    //        lnkViewProfile.Text = "View Profile";
        //    //        lnkViewProfile.OnClientClick = "window.location.href='Profile.aspx?Request=" + sendRequest + "&UserID=" + Convert.ToString(dt.Rows[i]["UserID"]) + "';";
        //    //        tblCell1.Controls.Add(lnkViewProfile);

        //    //        tblRow.Controls.Add(tblCellImg);
        //    //        tblRow.Controls.Add(tblCell0);
        //    //        tblRow.Controls.Add(tblCell);
        //    //        tblRow.Controls.Add(tblCell1);
        //    //        tblRow.Attributes.Add("style", "border:1px solid gray; background-color:silver;");

        //    //        TableCell cell = new TableCell();
        //    //        cell.ID = "cell" + i;
        //    //        cell.ColumnSpan = 4;
        //    //        cell.Text = "<b>City</b>&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[i]["City"]);
        //    //        cell.Text += "<br><b>Country</b>&nbsp;&nbsp;:" + Convert.ToString(dt.Rows[i]["Country"]);


        //    //        tbl.Controls.Add(tblRow);
        //    //    }
        //    //    pnlResult.Controls.Add(tbl);
        //    //}
        //}


        //[WebMethod(EnableSession = true)]
        //public void ReplyMessage(string to, string message)
        //{
        //    if (!Cs_CommonFunction.IsUserLoggedIn())
        //    {
        //        return;
        //    }
        //    Cs_Chat cs_Chat = new Cs_Chat() { From = HttpContext.Current.Session["UserID"].ToString(), FromName = Session["UserName"].ToString(), To = to, Message = message, Status = 0 };
        //    //cs_Chat.ChatId = cs_Chat.SaveUserChat();
        //}

        ////[WebMethod(EnableSession = true)]
        ////public void DeleteMessage(int messageID)
        ////{
        ////    Cs_Chat cs_Chat = new Cs_Chat() { ChatId = messageID };
        ////    cs_Chat.DeleteMessage();
        ////}


    }
}
