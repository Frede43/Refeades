using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website.Class
{
    public class Blog_Class
    {
        public long IDEDU { get; set; }
        public Nullable<int> IDCAT { get; set; }
        public string titre { get; set; }
        public string Somaire { get; set; }
        public string description { get; set; }
        public string photo { get; set; }
        public string presentateur { get; set; }
        public string video { get; set; }
        public string status { get; set; }
        public Nullable<int> NombreVues { get; set; }
        public string DatePub { get; set; }
        public string TYPEBLOG { get; set; }
        public string Tag { get; set; }
        public string Pdf { get; set; }
        public Nullable<long> Addededby { get; set; }
        public string Mois { get; set; }
        public string Annee { get; set; }
        public Nullable<int> TYPEEVENT { get; set; }
        public string Slug { get; set; }
        public string Url { get; set; }
        public string name { get; set; }
    }
}