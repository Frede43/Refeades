using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface IMessageSite
    {
        int addMessage(MessageSite_Class add);
        void Chargement_GDV(GridView GV_apv, int cd);
        void search(GridView GV_apv, string code, int cd);
        void afficherDetails(int code, MessageSite_Class pr, string me, int cd);
        int edit(MessageSite_Class add, long id, int cd);
        int supprimer(int id);
        int count(string code, int cd);
        void afficherDetails(long v, MessageSite_Class pr);
        void Chargement_GDV(ListView GV_apv, String v, int cd);
    }
}
