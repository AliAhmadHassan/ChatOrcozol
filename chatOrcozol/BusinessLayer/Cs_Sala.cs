using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace chatOrcozol.BusinessLayer
{
    public class Cs_Sala
    {
        public int idSala;
        public DateTime salaDt;
        public int idCliente;
        public int User_Id;
        public bool ativo;
        public string nomeUsuario;
        public string nomeCliente;
        public DateTime dtDesativacao;


        public int insereSala(Cs_Sala c)
        {
            using (dbChatDataContext db = new dbChatDataContext())
            {
                var salas = (from p in db.tbSalas
                           where
                           p.ativo == true
                           && p.idCliente == c.idCliente
                           select p).ToList();

                if (salas != null)
                {
                    foreach(tbSala sala in salas)
                        inativaSala(sala.idSala);
                }

                return insere(c);

            }
        }

        private int insere(Cs_Sala c)
        {
            using (dbChatDataContext db = new dbChatDataContext())
            {
                tbSala sala = new tbSala();
                sala.ativo = true;
                sala.idCliente = c.idCliente;
                sala.nomeCliente = c.nomeCliente;
                sala.salaDt = DateTime.Now;
                db.tbSalas.InsertOnSubmit(sala);
                db.SubmitChanges();

                return sala.idSala;
            }
        }

        public void inativaSala(int idSala)
        {
            using (dbChatDataContext db = new dbChatDataContext())
            {
                tbSala sala = db.tbSalas.Where(x => x.idSala == idSala).SingleOrDefault();
                if (sala != null)
                {
                    sala.dtDesativacao = DateTime.Now;
                    sala.ativo = false;
                    db.SubmitChanges();
                }
            }
        }
    }
}