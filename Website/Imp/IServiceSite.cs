using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface IServiceSite
    {
        int addServ(ServiceSite_Class add);
        void Chargement_GDV(GridView GV_apv,string code);
        void Chargement_GDV(ListView Lst_apv,string code);
        void search(GridView GV_apv, string cd, string code);
        void afficherDetails(int code, ServiceSite_Class pr);
        int edit(ServiceSite_Class cl, int id);
        int supprimer(int id);
        int count();
        int count(string cod);
        void chargerService(DropDownList ddw, string code, string intitule);
    }
}
