using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface IPartenaire
    {
        int add(Partenaire_Class add);
        void Chargement_GDV(GridView GV_apv);
        void search(GridView GV_apv, string code);
        void afficherDetails(int code, Partenaire_Class pr);
        int edit(Partenaire_Class cl, int id);
        int supprimer(int id);
        int count();
        void Chargement_GDV(ListView GV_apv);
    }
}
