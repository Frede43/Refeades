using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public interface ITagBlog
    {
        int addServ(TagBlog_Class add);
        void Chargement_GDV(GridView GV_apv ,long id, int cd);
        void Chargement_GDV(ListView GV_apv, long id,int cd);
        void search(GridView GV_apv, string cd);
        void afficherDetails(int code, TagBlog_Class pr);
        int edit(TagBlog_Class cl, int id);
        int supprimer(int id);
        int count();
    }
}
