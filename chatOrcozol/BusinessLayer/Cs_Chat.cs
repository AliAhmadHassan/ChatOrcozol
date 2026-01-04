using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace chatOrcozol.BusinessLayer
{
    public class Cs_Chat
    {
        public int ChatId;
        public int iFrom;
        public string From;
        public string FromName;
        public string Message;
        public int idSala;
        public int iTo;
        public string To;
        public string ToName;
        
        public int Status;
        public bool clienteLeu = false;
        public bool usuarioLeu = false;

        public int idCliente;
        public int idUsuario;

        public DateTime dtMsg;

        #region BD
        internal int SaveChatUser()
        {
            using (dbChatDataContext db = new dbChatDataContext())
            {
                try
                {
                    tbChatHistorico chat = new tbChatHistorico();
                    chat.dt = this.dtMsg;
                    chat.iFrom = this.iFrom;
                    chat.fromName = this.FromName;
                    chat.idSala = this.idSala;
                    chat.msg = this.Message;
                    chat.iTo = this.iTo;
                    chat.toName = this.ToName;
                    chat.Us_ID = this.iFrom;
                    //chat.idCliente = this.iFrom;
                    db.tbChatHistoricos.InsertOnSubmit(chat);
                    db.SubmitChanges();
                    this.ChatId = chat.idChatHistorico;
                    return ChatId;
                }
                catch
                {
                    return 0;
                }
            }
        }

        internal int SaveChatCliente()
        {
            using (dbChatDataContext db = new dbChatDataContext())
            {
                try
                {
                    tbChatHistorico chat = new tbChatHistorico();
                    chat.dt = this.dtMsg;
                    chat.iFrom = this.iFrom;
                    chat.fromName = this.FromName;
                    chat.idCliente = this.iFrom;
                    chat.msg = this.Message;
                    chat.iTo = this.iTo;
                    chat.idSala = this.idSala;
                    chat.toName = this.ToName;
                    //chat.Us_ID = this.iTo;
                    db.tbChatHistoricos.InsertOnSubmit(chat);
                    db.SubmitChanges();
                    
                    return chat.idChatHistorico;
                }
                catch
                {
                    return 0;
                }
            }
        }
        #endregion BD


        public static void ChatUsuarioUnreadByClientId(int idCliente)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];

            
            List<Cs_Chat> l = new List<Cs_Chat>();
            if (listaChat.TryGetValue(idCliente, out l))
            {
                foreach (Cs_Chat c in l)
                {
                    c.usuarioLeu = false;
                    lista.Add(c);
                }
            }
            listaChat.Remove(idCliente);
            listaChat.Add(idCliente, lista);

        }

        public static List<Cs_Chat> GetChatByUserId(int idUsuario)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
            List<int> lCli = Cs_CommonFunction.GetClientInChat(idUsuario);

            for (int i = 0; i < lCli.Count; i++)
            {
                List<Cs_Chat> l = new List<Cs_Chat>();
                listaChat.TryGetValue(lCli[i], out l);
                foreach (Cs_Chat c in l)
                {
                    if (c.usuarioLeu == false)
                    {
                        lista.Add(c);
                        atualizaUsuarioChat(lCli[i], c.ChatId);
                    }
                }
            }

            return lista;

        }

        public static List<Cs_Chat> GetAllChatForRoomId(int idSala)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            using (dbChatDataContext db = new dbChatDataContext())
            {
                var dados = (from p in db.tbChatHistoricos
                            where p.idSala == idSala
                            select p).ToList();

                foreach (tbChatHistorico c in dados)
                {
                    Cs_Chat ch = new Cs_Chat();
                    ch.ChatId = c.idChatHistorico;
                    ch.clienteLeu = true;
                    ch.dtMsg = c.dt;
                    ch.From = c.fromName;
                    ch.FromName = c.fromName;
                    ch.idCliente = c.idCliente.HasValue ? c.idCliente.Value : 0 ;
                    ch.idSala = c.idSala;
                    ch.idUsuario = c.Us_ID.HasValue ? c.Us_ID.Value : 0;
                    ch.iFrom = c.iFrom;
                    ch.iTo = c.iTo;
                    ch.Message = c.msg;
                        //ch.Status
                    ch.To = c.iTo.ToString();
                    ch.ToName = c.toName;
                    ch.usuarioLeu = false;
                    lista.Add(ch);
                }
            }
            return lista;
        }

        public static List<Cs_Chat> GetLastChat(int idCliente)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            using (dbChatDataContext db = new dbChatDataContext())
            {
                
                var dados = (from p in db.tbSalas
                             where p.idCliente == idCliente
                             select p).OrderByDescending(x => x.idSala).ToList();

                if (dados.Count > 0)
                {
                    for (int i = 0; i < dados.Count; i++)
                    {
                        List<Cs_Chat> l = GetAllChatForRoomId(dados[i].idSala);
                        foreach (Cs_Chat c in l)
                            lista.Add(c);
                        if (lista.Count > 30)
                            break;
                    }
                    
                }
            }
            return lista;
        }


        public static List<Cs_Chat> retornaChat(int id)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
            if (listaChat.ContainsKey(id))
            {
                int idx = listaChat.IndexOfKey(id);
                lista = listaChat.Values[idx];

            }
            return lista;

        }

        public static void atualizaUsuarioChat(int idCl, int idChat)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];

            for (int idx = 0; idx < listaChat.Count; idx++)
            {
                listaChat.TryGetValue(idCl, out lista);
                List<Cs_Chat> novaLista = new List<Cs_Chat>();
                foreach (Cs_Chat c in lista)
                {
                    if (c.ChatId == idChat)
                    {
                        c.usuarioLeu = true;
                    }
                    novaLista.Add(c);
                }

                listaChat.Remove(idCl);
                listaChat.Add(idCl, novaLista);
            }
            HttpContext.Current.Application["listaChat"] = listaChat;

        }

        public static void atualizaClienteChat(int id, int chatId)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
            if (listaChat.ContainsKey(id))
            {
                listaChat.TryGetValue(id, out lista );
                
                List<Cs_Chat> novaLista = new List<Cs_Chat>();
                foreach (Cs_Chat c in lista)
                {
                    if (c.ChatId == chatId)
                    {
                        c.clienteLeu = true;
                    }
                    novaLista.Add(c);
                }

                listaChat.Remove(id);
                listaChat.Add(id, novaLista);
            }
            HttpContext.Current.Application["listaChat"] = listaChat;

        }

        public static List<Cs_Chat> retornaChatClienteNaoLido(int id)
        {
            List<Cs_Chat> lista = new List<Cs_Chat>();
            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
            if (listaChat.ContainsKey(id))
            {
                List<Cs_Chat> auxlista = new List<Cs_Chat>();
                listaChat.TryGetValue(id, out auxlista);
                foreach (Cs_Chat c in auxlista)
                {
                    if (!c.clienteLeu)
                    {
                        lista.Add(c);
                        atualizaClienteChat(id, c.ChatId);
                    }

                }
            }
            else
            {

                
            }

            return lista;

        }

        public static List<Cs_Chat> carregaDoBanco(int id)
        {
            List<Cs_Chat> listaChat = new List<Cs_Chat>();
            try
            {
                using (dbChatDataContext db = new dbChatDataContext())
                {
                    var dados = (from p in db.tbChatHistoricos
                                where
                                (p.iFrom == id || p.iTo == id)
                                select p).ToList();
                    
                    for (int i = 0; i < dados.Count(); i++)
                    {
                        Cs_Chat c = new Cs_Chat();
                        c.ChatId = dados[i].idChatHistorico;
                        c.clienteLeu = true;
                        c.dtMsg = dados[i].dt;
                        c.From = dados[i].iFrom.ToString();
                        c.FromName = dados[i].fromName;
                        c.idCliente = dados[i].idCliente.Value;
                        c.idUsuario = dados[i].Us_ID.Value;
                        c.iFrom = dados[i].iFrom;
                        c.iTo = dados[i].iTo;
                        c.Message = dados[i].msg;
                        //c.Status = 
                        c.To = dados[i].iTo.ToString();
                        c.ToName = dados[i].toName;
                        c.usuarioLeu = false;
                        listaChat.Add(c);
                    }
                                
                }
                return listaChat;
            }
            catch
            {
                return listaChat;
            }
        }

        public static void insereChat(int id, Cs_Chat c)
        {

            SortedList<int, List<Cs_Chat>> listaChat = (SortedList<int, List<Cs_Chat>>)HttpContext.Current.Application["listaChat"];
            if (listaChat.ContainsKey(id))
            {

                List<Cs_Chat> lista = new List<Cs_Chat>();
                if (listaChat.TryGetValue(id, out lista))
                {
                    
                    lista.Add(c);
                    //foreach (Cs_Chat ch in lista)
                    //{
                    //    if (ch.ChatId == c.ChatId)
                    //        continue;
                    //    else
                    //        lstChat.Add(c);
                    //}
                    listaChat.Remove(id);
                    listaChat.Add(id, lista);
                    //List<int> lstIdC = new List<int>();
                    //for (int i = 0; i < lista.Count; i++)
                    //{
                    //    Cs_Chat csCh = lista[i];
                    //    lstIdC.Add(csCh.ChatId);
                    //}
                    //if (!lstIdC.Contains(c.ChatId))
                    //{
                    //    lista.Add(c);
                    //}
                }
                else
                    throw new Exception("ERRO!");
            }
            else
            {
                List<Cs_Chat> lstChat = new List<Cs_Chat>();
                lstChat.Add(c);
                listaChat.Add(id, lstChat);
            }

        }
        
    }
}