using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace chatOrcozol
{
    public static class Ext
    {

        public static Int32 ToInt32(this string s)
        {
            int valor = 0;
            int.TryParse(s,out valor);
            return valor;
        }
    }
}