using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Website.Class
{
    public class Comment_Class
    {
        public long blogcomment_id { get; set; }
        public Nullable<long> blog_id { get; set; }
        public string name { get; set; }
        public string comment { get; set; }
        public string DatePub { get; set; }
        public string status { get; set; }
        public string etat { get; set; }
        public string MOIS { get; set; }
        public string ANNEE { get; set; }
        public Nullable<int> like { get; set; }
        public Nullable<int> dislike { get; set; }
        public string lu { get; set; }
        public string photo { get; set; }
    }
}