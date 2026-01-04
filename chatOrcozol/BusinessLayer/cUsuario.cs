using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Configuration;
using System.Security;
using System.Security.Authentication;


namespace chatOrcozol.BusinessLayer
{
    public enum tipoUsuario
    {
        usuario,
        cliente,
    }
    public class cUsuario
    {
        public int idUsuario;
        public string nomeUsuario;
        public tipoUsuario tipo;
        public int sala;
        public string sCpf;
        public string sEmail;
        public DateTime dtEntrada;


        public static bool logarUsuario(cUsuario usuario)
        {
            try
            {
                string strUsuario = usuario.idUsuario + ";" + usuario.nomeUsuario + ";" + usuario.sala + ";" + usuario.tipo.ToString() + ";" + usuario.sCpf + ";" + usuario.sEmail + ";" + usuario.dtEntrada;

                FormsAuthentication.SetAuthCookie(strUsuario, true);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static int IdUsuario
        {
            get
            {
                int usuarioId = 0;

                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    usuarioId = HttpContext.Current.User.Identity.Name.Split(';')[0].ToInt32();
                }

                return usuarioId;
            }
        }

        public static string nome
        {
            get
            {
                string nomeUsuario = string.Empty;

                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    nomeUsuario = HttpContext.Current.User.Identity.Name.Split(';')[1];
                }

                return nomeUsuario;
            }
        }

        public static int idSala
        {
            get
            {
                int id = 0;

                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    id = HttpContext.Current.User.Identity.Name.Split(';')[2].ToInt32();
                }

                return id;
            }
        }

        public static tipoUsuario tipUsuario
        {
            get
            {
                string sT = string.Empty;
                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    sT = HttpContext.Current.User.Identity.Name.Split(';')[3].ToString();
                }

                switch (sT)
                {
                    case "cliente": return tipoUsuario.cliente;
                    case "usuario": return tipoUsuario.usuario;
                    default: throw new Exception("ERRO");
                }
            }
        }

        public static string cpf
        {
            get
            {
                string s = string.Empty;
                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    s = HttpContext.Current.User.Identity.Name.Split(';')[4].ToString();
                }

                return s;
            }
        }
        public static string email
        {
            get
            {
                string s = string.Empty;
                if (HttpContext.Current.Request.IsAuthenticated)
                {
                    s = HttpContext.Current.User.Identity.Name.Split(';')[5].ToString();
                }

                return s;
            }
        }

    }
}