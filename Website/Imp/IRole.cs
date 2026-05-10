using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Website.Class;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
  public  interface IRole
    {
        int add(Role_Class add);
        void Chargement_GDV(GridView GV_apv);
        void search(GridView GV_apv, string code);
        void afficherDetails(int code, Role_Class pr);
        void afficherDetails(string code, Role_Class pr);
        int edit(Role_Class cl, int id);
        int supprimer(int id);
        void chargerRolePerm(DropDownList ddw);
        void chargerRole(DropDownList lst);
        int count();
    }
}
