
using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Drawing;

namespace Website.Imp
{
  public  interface ICategorie
    {
        int addCate(Categorie_Class add);
        void Chargement_GDV(GridView GV_apv, string code);
        void Chargement_GDV(ListView GV_apv, string code, int cd);
        void search(ListView GV_apv, string cd, string code);
        void search(GridView GV_apv,string cd ,string code);
        void afficherDetails(int code, Categorie_Class pr);
        void afficherDetails(string code, Categorie_Class pr);
        int edit(Categorie_Class cl, int id);
        int supprimer(int id);
        void chargerCat(DropDownList ddw);
        void chargerCat(DropDownList ddw, string str, string txtaffiche);
        int count(string code);
        void afficherDetails(string code, int id, Categorie_Class pr);
        int Modifier(Categorie_Class cl, int id);
        void Chargement_Listview(ListView GV_apv, string code, string etat, string statu, int cd);
        void searchList(ListView GV_apv, string code, string txtsrch, string etat, string statu, int cd);
        void afficherDetailsName(string code, Categorie_Class pr);
        void afficherDetails(string code, string nam, int id, Categorie_Class pr);
    }
}
