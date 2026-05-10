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
   public interface IPermission
    {
        int add(Permission_Class add);
        void Chargement_GDV(GridView GV_apv);
        void search(GridView GV_apv, string code);
        void afficherDetails(int code, Permission_Class pr);
        void afficherDetails(int code, long menu, Permission_Class pr);
        int edit(int code, long menu, Permission_Class pr);
        int supprimer(int id);
        void chargerPermiss(DropDownList lst, int code);
        int count();
        int count(int code, string menu);
    }
}
