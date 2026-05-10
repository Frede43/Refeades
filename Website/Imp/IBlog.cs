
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
   public  interface IBlog
    {

        int addBlog(Blog_Class add);
        void Chargement_GDV(GridView GV_apv, string code);
        void afficherDetails(int code, string cod, Blog_Class pr);
        int edit(Blog_Class cl, long id);
        int editadd(Blog_Class add, long id, string code);
        int supprimer(long id);
        int count(string code, int id, int cd);
        void search(GridView GV_apv, string idc, int cat, int cd, string code);
        void searchlist(ListView GV_apv, string idc, int cat, int cd, string code);
        void Chargement_GDV(ListView GV_apv, int ct, string code, int cd);
        long numfich(long idper);
        void chargerBlog(DropDownList ddw, string str, string txtaffiche, int cd);
        void afficherDetails(string slugcode, string cod, Blog_Class pr);
    }
}
