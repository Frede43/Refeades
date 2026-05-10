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
    public interface IComment
    {
        int addBlog(Comment_Class add);
        void Chargement_GDV(GridView GV_apv, string code, long id, int cd);
        void afficherDetails(int code, string cod, Comment_Class p, int cd);
        int editadd(Comment_Class add, long id, string code,int cd);
        int supprimer(long id);
        int count(string code, int id, int cd);
        void search(GridView GV_apv, string idc, int cat, int cd, string code);
        void searchlist(ListView GV_apv, string idc, int cat, int cd, string code);
        void Chargement_GDV(ListView GV_apv, int ct, string code, long id, int cd);
    }
}
