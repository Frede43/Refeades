using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface IMission
    {
        int add(Mission_Class add);
        void Chargement_GDV(GridView GV_apv);
        void Chargement_GDV(ListView Lst_apv);
        void search(GridView GV_apv, string code);
        void afficherDetails(int code, Mission_Class pr);
        int edit(Mission_Class cl, int id);
        int supprimer(int id);
        int count();
    }
}
