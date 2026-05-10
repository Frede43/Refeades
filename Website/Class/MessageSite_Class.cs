using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website.Class
{
    public class MessageSite_Class
    {
        public long message_site_id { get; set; }
        public string name_exp { get; set; }
        public string tel_exp { get; set; }
        public string mail_exp { get; set; }
        public string message { get; set; }
        public string timestamp { get; set; }
        public string vied { get; set; }
        public string reply { get; set; }
        public string other { get; set; }
        public string type_msg { get; set; }
        public string dateenvoie_msg { get; set; }
        public string datevue_msg { get; set; }
        public string status_msg { get; set; }
    }
}