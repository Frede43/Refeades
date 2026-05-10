using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class equipe : System.Web.UI.Page
    {

        Personnel_Class cat = new Personnel_Class();
        IPersonnel obj = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ParamettreSite_Class par = new ParamettreSite_Class();
        IParamettreSite objpar = new ParamettreSiteImp();

        int info; static int idrole, idpers, n;
        protected void Page_Load(object sender, EventArgs e)
        {
          

            if (!IsPostBack)
            {
                getDataGDV();

            }
        }
        public void getDataGDV()
        {
            obj.Chargement_GDV(listperso,"en poste",0);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            sectblog.Style["background-image"] = Page.ResolveUrl("~/files/logo/" + par.photo_equipe);

           
        }


    }
}