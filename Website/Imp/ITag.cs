using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface ITag
    {
        int addServ(Tag_Class add);
        void Chargement_GDV(GridView GV_apv);
        void Chargement_GDV(ListView Lst_apv);
        void search(GridView GV_apv, string cd);
        void afficherDetails(int code, Tag_Class pr);
        int edit(Tag_Class cl, int id);
        int supprimer(int id);
        int count();
        void chargerTag(DropDownList ddw);
        void afficherDetails(string code, Tag_Class pr);
    }
}
