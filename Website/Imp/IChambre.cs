using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Website.Class;

namespace Website.Imp
{
    internal interface IChambre
    {
        int addChambre(Chambre_Class add);
        void Chargement_GDV(GridView GV_apv, string code);
        void Chargement_GDV(ListView GV_apv, string code, string cod, int cd);
        void search(GridView GV_apv, string cd, string code);
        void afficherDetails(int code, Chambre_Class pr);
        void afficherDetails(string code, Chambre_Class pr);
        int edit(Chambre_Class cl, int id);
        int supprimer(int id);
        void chargerCat(DropDownList ddw);
        void chargerCat(DropDownList ddw, string str);
        void afficherDetails(string code, int id, Chambre_Class pr);
        int count(string code, string cd, int dc);
        void search(ListView GV_apv, string cd, string code);
    }
}
