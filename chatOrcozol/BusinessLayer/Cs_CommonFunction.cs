using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Net.Mail;


namespace chatOrcozol.BusinessLayer
{
    public static class Cs_CommonFunction
    {

        public static string RelativePath
        {
            get
            {
                return ConfigurationManager.AppSettings["RelativePath"];
            }
        }
        public static void SetUserSession(Cs_User ObjCs_User)
        {
            HttpContext.Current.Session["UserID"] = ObjCs_User.UserID;
            HttpContext.Current.Session["UserImage"] = ObjCs_User.Image;
            HttpContext.Current.Session["UserName"] = ObjCs_User.FirstName + " " + ObjCs_User.LastName;


            SortedList<int, Cs_User> listaUsuarios = ( SortedList<int, Cs_User>)HttpContext.Current.Application["listaUsuarios"];
            if (!listaUsuarios.Keys.Contains(ObjCs_User.UserID))
            {
                listaUsuarios.Add(ObjCs_User.UserID, ObjCs_User);
                HttpContext.Current.Application["listaUsuarios"] = listaUsuarios;
            }

            //List<Cs_OnlineUser> list_User = (List<Cs_OnlineUser>)HttpContext.Current.Application["Cs_OnlineUser"];
            //list_User.Add(new Cs_OnlineUser() { UserID = ObjCs_User.UserID.ToString(), UserName = ObjCs_User.UserName });
            //HttpContext.Current.Application["Cs_OnlineUser"] = list_User;
        }



        public static void SetClientSession(tbCliente cliente)
        {
            HttpContext.Current.Session["clienteId"] = cliente.idCliente;
            HttpContext.Current.Session["clienteNome"] = cliente.cliente;
            HttpContext.Current.Session["clientecpf"] = cliente.cpf;
            HttpContext.Current.Session["clienteEmail"] = cliente.email;


            List<tbCliente> list_User = (List<tbCliente>)HttpContext.Current.Application["tbCliente"];
            list_User.Add(cliente);
            HttpContext.Current.Application["tbCliente"] = list_User;
        }

        public static void RemoveClientLst(int idCliente)
        {
            List<tbCliente> list_User = (List<tbCliente>)HttpContext.Current.Application["tbCliente"];
            List<tbCliente> novaLista = new List<tbCliente>();
            foreach (tbCliente c in list_User)
            {
                if (c.idCliente != idCliente)
                    novaLista.Add(c);
                else
                    InsereListaIdClienteIdUsuario(idCliente, Convert.ToInt32(GetUserId()));

            }

            HttpContext.Current.Application["tbCliente"] = novaLista;
            Cs_Chat.ChatUsuarioUnreadByClientId(idCliente);
        }

        public static Cs_Sala GetClienteSala(int idCliente)
        {
            SortedList<int, Cs_Sala> listaClientesSalas = (SortedList<int, Cs_Sala>)HttpContext.Current.Application["listaClientesSalas"];
            if (listaClientesSalas.Keys.Contains(idCliente))
            {
                Cs_Sala sala = new Cs_Sala();
                listaClientesSalas.TryGetValue(idCliente, out sala);
                return sala;
            }
            else
            {
                //throw new Exception("Erro");
                return new Cs_Sala();
            }
         }

        public static void AtualizaClienteSala(Cs_Sala sala)
        {
            SortedList<int, Cs_Sala> listaClientesSalas = (SortedList<int, Cs_Sala>)HttpContext.Current.Application["listaClientesSalas"];
            if (listaClientesSalas.Keys.Contains(sala.idCliente))
            {
                listaClientesSalas.Remove(sala.idCliente);
                listaClientesSalas.Add(sala.idCliente, sala);
            }
            else
            {
                listaClientesSalas.Add(sala.idCliente, sala);
            }

            HttpContext.Current.Application["listaClientesSalas"] = listaClientesSalas;

        }


        public static void RemoveClienteSala(int id)
        {
            SortedList<int, Cs_Sala> listaClientesSalas = (SortedList<int, Cs_Sala>)HttpContext.Current.Application["listaClientesSalas"];
            if (listaClientesSalas.Keys.Contains(id))
            {
                listaClientesSalas.Remove(id);
            }
            HttpContext.Current.Application["listaClientesSalas"] = listaClientesSalas;
        }

        public static void InsereClienteSala(Cs_Sala sala)
        {
            SortedList<int, Cs_Sala> listaClientesSalas = (SortedList<int, Cs_Sala>)HttpContext.Current.Application["listaClientesSalas"];
            if (listaClientesSalas.Keys.Contains(sala.idCliente))
            {
                listaClientesSalas.Remove(sala.idCliente);
                listaClientesSalas.Add(sala.idCliente, sala);
            }
            else
            {
                listaClientesSalas.Add(sala.idCliente, sala);
            }

            HttpContext.Current.Application["listaClientesSalas"] = listaClientesSalas;
            
        }
        

        private static void InsereListaIdClienteIdUsuario(int idCl, int idUs)
        {
            SortedList<int, int> lstUsCli = (SortedList<int, int>)HttpContext.Current.Application["listaIdClienteIdUsuario"];
            if (lstUsCli.ContainsKey(idCl))
            {
                int UsId = 0;
                lstUsCli.TryGetValue(idCl, out UsId);
                if (UsId > 0)
                {
                    if (idUs != UsId)
                        throw new Exception("Erro!");
                }
                else
                    throw new Exception("Erro!");
            }
            else
                lstUsCli.Add(idCl, idUs);

            HttpContext.Current.Application["listaIdClienteIdUsuario"] = lstUsCli;
        }

        public static List<tbCliente> GetClientOnLine()
        {
            List<tbCliente> list_User = (List<tbCliente>)HttpContext.Current.Application["tbCliente"];
            return list_User;
        }

        

        public static List<int> GetClientInChat(int idUsuario)
        {
            List<int> userOnline = new List<int>();
            SortedList<int, int> lstUsCli = (SortedList<int, int>)HttpContext.Current.Application["listaIdClienteIdUsuario"];

            for (int i = 0; i < lstUsCli.Count; i++)
            {
                int usuario = lstUsCli.Values[i];
                if (usuario == idUsuario)
                {
                    userOnline.Add(lstUsCli.Keys[i]);
                }
            }

            return userOnline;

        }

        public static int GetUserInChat(int idCliente)
        {
            int userTalking = 0;
            SortedList<int, int> lstUsCli = (SortedList<int, int>)HttpContext.Current.Application["listaIdClienteIdUsuario"];

            if (lstUsCli.ContainsKey(idCliente))
            {
                lstUsCli.TryGetValue(idCliente, out userTalking);
            }

            return userTalking;
        }

        public static string GetUserName()
        {
            if (HttpContext.Current.Session["UserName"] != null)
                return HttpContext.Current.Session["UserName"].ToString();
            else
                return string.Empty;
        }

        public static string GetName()
        {
            if (HttpContext.Current.Session["clienteNome"] != null)
                return HttpContext.Current.Session["clienteNome"].ToString();
            else
                return string.Empty;
        }

        public static string GetNameUser(int userID)
        {
            string nome = string.Empty;
            try
            {
                SortedList<int, Cs_User> listaUsuarios = (SortedList<int, Cs_User>)HttpContext.Current.Application["listaUsuarios"];
                
                Cs_User obj = new Cs_User();
                listaUsuarios.TryGetValue(userID, out obj);
                if (obj != null)
                    nome = obj.UserName;

                return nome;
            }
            catch
            {
                return nome;
            }
            
        }

        public static string GetUserId()
        {
            if (HttpContext.Current.Session["UserID"] != null)
                return HttpContext.Current.Session["UserID"].ToString();
            else
                return string.Empty;
        }

        public static string GetId()
        {
            if (HttpContext.Current.Session["clienteId"] != null)
                return HttpContext.Current.Session["clienteId"].ToString();
            else
                return string.Empty;
        }

        public static void retornaUsuarioChat(int idCliente, out int idUsuario, out string nomeUsuario)
        {
            idUsuario = GetUserInChat(idCliente);
            nomeUsuario = GetNameUser(idUsuario);   
        }

        public static bool IsClienteLoggedIn()
        {
            if (HttpContext.Current.Session["clienteId"] != null)
                return true;
            else
                return false;
        }

        public static bool IsUserLoggedIn()
        {
            if (HttpContext.Current.Session["UserID"] != null)
                return true;
            else
                return false;
        }

        public static bool SalaComUsuario(int idCliente)
        {
            try
            {
                Cs_Sala sal = GetClienteSala(idCliente);
                if (sal.User_Id > 0)
                    return true;
                else
                    return false;
                
            }
            catch
            {
                return true;
            }
        }


        //public static void CleanUserSession()
        //{
        //    try
        //    {
        //        ////string UserID = HttpContext.Current.Session["UserID"].ToString();
        //        ////List<Cs_Chat> list_Chat = (List<Cs_Chat>)HttpContext.Current.Application["ChildChat"];
        //        ////List<Cs_Chat> list_Chat1 = (from p in list_Chat
        //        ////                            where p.Status == 0 && p.To == UserID
        //        ////                            select p).ToList();
        //        ////list_Chat = (from p in list_Chat
        //        ////             where p.To != UserID
        //        ////             select p).ToList();
        //        ////HttpContext.Current.Application["ChildChat"] = list_Chat;

        //        //HttpContext.Current.Session.RemoveAll();
        //        //HttpContext.Current.Session.Clear();
        //        //HttpContext.Current.Session.Abandon();
        //    }
        //    catch (Exception ex)
        //    {
        //    }
        //}

        public static void RemoveClientOnLine(int id)
        {
            #region
            {
                RemoveClienteSala(id);
            }
            #endregion

            #region
            {
                List<tbCliente> list_User = (List<tbCliente>)HttpContext.Current.Application["tbCliente"];
                List<tbCliente> novaLista = new List<tbCliente>();
                foreach (tbCliente cl in list_User)
                {
                    if (cl.idCliente != id)
                        novaLista.Add(cl);
                }
                HttpContext.Current.Application["tbCliente"] = novaLista;
            }
            #endregion

            #region
            {
                SortedList<int, int> lstUsCli = (SortedList<int, int>)HttpContext.Current.Application["listaIdClienteIdUsuario"];
                //for (int i = 0; i < lstUsCli.Count; i++)
                //{
                if (lstUsCli.Keys.Contains(id))
                {
                    lstUsCli.Remove(id);
                }
                //}
                HttpContext.Current.Application["listaIdClienteIdUsuario"] = lstUsCli;
            }
            #endregion


            #region
            {
                SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
                if (listaChat.Keys.Contains(id))
                    listaChat.Remove(id);
                HttpContext.Current.Application["listaChat"] = listaChat;
            }
            #endregion
        }
    }
}
