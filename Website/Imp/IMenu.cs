using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Class
{
   public interface IMenu
    {
        int add(Menu_Class ad);
        void Chargement_GDV(GridView GV_apv);
        void search(GridView GV_apv, string code);
        void afficherDetails(int code, Menu_Class pr);
        void afficherDetails(string code, Menu_Class pr);
        int edit(Menu_Class cl, int id);
        int supprimer(int id);
        void chargerMenu(DropDownList lst);
        int count();
    }
}
