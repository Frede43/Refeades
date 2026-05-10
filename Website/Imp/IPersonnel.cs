using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Website.Model;
using Website.Class;
using Website.Imp;


namespace Website.Imp
{
   public interface IPersonnel
    {
        int addPers(Personnel_Class add);
        void Chargement_GDV(GridView GV_apv);
        void Chargement_GDV(ListView GV_apv, string code, int cd);
        void search(GridView GV_apv, string code);
        void afficherDetails(string code, Personnel_Class pr,int cd);
        void afficherDetails(long code, Personnel_Class pr);
        int editUsr(Personnel_Class ad, long id, int cd);
        int editP(Personnel_Class add, long id, int cd);
        int afficherInfo(long code, Personnel_Class pr);
        int supprimer(long id);
        void chargerPers(DropDownList lst, int code, string type);
        void chargerPers(DropDownList lst);
        int Connect(Personnel_Class pr, string usernm, string pwsd);
        int forgot(Personnel_Class pr, string code);
        int count();
    }
}
