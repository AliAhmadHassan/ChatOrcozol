using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using chatOrcozol.BusinessLayer;
using System.Web.Routing;

namespace chatOrcozol
{
    public class Global : System.Web.HttpApplication
    {

        
        protected void Application_Start(object sender, EventArgs e)
        {

            

            //Initialize users
            List<tbCliente> clientesOnline = new List<tbCliente>();
            HttpContext.Current.Application["tbCliente"] = clientesOnline;

            SortedList<int, List<Cs_Chat>> listaChat = new SortedList<int,List<Cs_Chat>>();
            HttpContext.Current.Application["listaChat"] = listaChat;

            SortedList<int, int> listaIdClienteIdUsuarioChat = new SortedList<int, int>();
            HttpContext.Current.Application["listaIdClienteIdUsuario"] = listaIdClienteIdUsuarioChat;

            SortedList<int, Cs_User> listaUsuarios = new SortedList<int, Cs_User>();
            HttpContext.Current.Application["listaUsuarios"] = listaUsuarios;

            SortedList<int, Cs_Sala> listaClientesSalas = new SortedList<int, Cs_Sala>();
            HttpContext.Current.Application["listaClientesSalas"] = listaClientesSalas;

            
          
            RegisterRoutes(RouteTable.Routes);
        }
        public static void RegisterRoutes(RouteCollection routeCollection)
        {
            routeCollection.MapPageRoute("Home", "Home", "~/Index.aspx");
        }
        protected void Session_Start(object sender, EventArgs e)
        {
            Session.Timeout = 3600;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {
        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}