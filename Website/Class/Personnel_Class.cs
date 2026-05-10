using Website.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website.Class
{
    public class Personnel_Class
    {
        public long IDPERS { get; set; }
        public string MATRIPERS { get; set; }
        public string DTENSC { get; set; }
        public string NMPERS { get; set; }
        public string NTLTE { get; set; }
        public string NIV_EUDE { get; set; }
        public string CNI { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string adresse_complete { get; set; }
        public Nullable<int> ADD_by { get; set; }
        public string DATEENREG { get; set; }
        public string etat { get; set; }
        public Nullable<int> id_role { get; set; }
        public string PHOTO { get; set; }
        public string DATEEMBAUCHE { get; set; }
        public Nullable<int> ACCES { get; set; }
        public string Statusconnect { get; set; }
        public string statuapp { get; set; }
        public string QUOTE { get; set; }
    }
}