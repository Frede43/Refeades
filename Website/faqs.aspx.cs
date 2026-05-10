using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.files;
using Website.Imp;

namespace Website
{
    public partial class faqs : System.Web.UI.Page
    {
        private int info, inf, pu, pumin, pumax;
        string nscno; float qte;
        static string img, etalong, etacar, typenm;

        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ResourceManager rm;
        CultureInfo ci;
        CompanySetting_Class comp = new CompanySetting_Class();
        ICompanySetting objcomp = new CompanysettingImp();

        MessageSite_Class mes = new MessageSite_Class();
        IMessageSite objmes = new MessageSiteImp();
        ParamettreSite_Class par = new ParamettreSite_Class();
        IParamettreSite objpar = new ParamettreSiteImp();
        Mission_Class mi = new Mission_Class();
        IMission objmi = new MissionImp();
        Blog_Class blo = new Blog_Class();
        Blog_Class bol = new Blog_Class();
        IBlog objblo = new BlogImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;
        Partenaire_Class part = new Partenaire_Class();
        IPartenaire objpart = new PartenaireImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objcat = new CategorieImp();
        Chambre_Class cha = new Chambre_Class();
        IChambre objcha = new ChambreImp();

        static int n;


        static int id, idpers, rol, idrole;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Lang"] == null)
            {
                Session["Lang"] = Request.UserLanguages[0];
            }


            if (!IsPostBack)
            {
                getdata();
                //LoadString();
            }
        }
        
        void getdata()
        {
            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
        
            objcat.Chargement_GDV(listfaq, "faq", 0);

            objcha.afficherDetails("ambassadeur", cha);
            sectabout.Style["background-image"] = Page.ResolveUrl("~/files/site/" + par.photo_about);
            sectabout1.Src = "~/files/site/" + par.photo_about;
        }

    }
}