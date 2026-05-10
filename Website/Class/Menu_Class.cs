using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website.Class
{
    public class Menu_Class
    {
        public long Code_Menu { get; set; }
        public string INTITULE_MENU { get; set; }
        public string Url_Menu { get; set; }
        public string Image_Menu { get; set; }
        public Nullable<int> Code_Parent { get; set; }
        public Nullable<int> Active { get; set; }
    }
}