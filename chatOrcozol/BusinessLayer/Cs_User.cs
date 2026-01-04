using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;

namespace chatOrcozol.BusinessLayer
{
    public class Cs_User
    {
        public int UserID;
        public string Image;
        public string UserName;
        public string FirstName;
        public string LastName;
        public string Password;
        public string CellNumber;
        public string Email;
        public char Sex;
        public string Country;
        public string State;
        public string City;
        public string OLineDescritpion;
        public string About;
        public string Special;
        public string Occupation;
        public string Study;
        public string Zip;
        public string Status;
        public string HereFor = string.Empty;
        public string OnlineProfile;

        
    }
}