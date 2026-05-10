using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class gallerie : System.Web.UI.Page
    {
        ServiceSite_Class pc = new ServiceSite_Class();
        ServiceSite_Class pce = new ServiceSite_Class();

        IServiceSite obj = new ServiceSiteImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        CompanySetting_Class comp = new CompanySetting_Class();
        ICompanySetting objcomp = new CompanysettingImp();
        ParamettreSite_Class par = new ParamettreSite_Class();
        IParamettreSite objpar = new ParamettreSiteImp();
        static int idrole, idpers, n, info;
        protected void Page_Load(object sender, EventArgs e)
        {
            //HttpCookie idperso = Request.Cookies["iduser"];
            //HttpCookie role = Request.Cookies["role"];
            //HttpCookie usrnm = Request.Cookies["usernm"];
            //if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            //{
            //    idrole = Convert.ToInt32(role.Value);
            //    idpers = Convert.ToInt32(idperso.Value);

            //    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listblogsite"));
            //    if (n <= 0) Response.Redirect("~/file/oups.aspx");



            //}
            //else Response.Redirect("~/loginconnect.aspx");
            //if (Session["Lang"] == null)
            //{
            //    Session["Lang"] = Request.UserLanguages[0];
            //}
            if (!IsPostBack)
            {
                getDataGDV();
                //LoadString();

            }
        }
        

        //}
        public void getDataGDV()
        {
            obj.Chargement_GDV(lvGalerie, "galerie");

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            sectreport.Style["background-image"] = Page.ResolveUrl("~/files/report/" + par.photo_rapport);

            //txtmembr.InnerText = par.chiffre_membre;
            //txtpersimpact.InnerText = par.chiffre_persimpacte;
            //txtanneexist.InnerText = par.chiffre_anneexperience;
            //txtparternkit.InnerText = objpart.count().ToString();

        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            //if (txt_srch.Value == "")
            //    objblo.Chargement_GDV(lvRapports, 0, "rapport", 7);
            //else objblo.searchlist(lvRapports, "rapport", 0, 2, txt_srch.Value);

        }
       
    }
}
