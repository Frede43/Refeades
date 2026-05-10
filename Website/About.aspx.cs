using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Antlr.Runtime.Tree.TreeWizard;
using Website.Class;
using Website.Imp;
using Website.files;

namespace Website
{
    public partial class about : System.Web.UI.Page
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
        protected void listservice_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewsecte")
            {

                Response.Redirect("~/detailsection.aspx?id=" + index);
            }
        }
        void getdata()
        {
            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            sectabout.Style["background-image"] = Page.ResolveUrl("~/files/site/" + par.photo_about);
            // videopresen.Src = "~/file/videos/" + par.video_presentation;
            //   phbgpub.Style["background-image"] = Page.ResolveUrl("~/file/site/" + par.photo_about);

            txt_historique.InnerHtml = par.about_contexte;
            txtvision.InnerHtml = par.about_vision;
            txttitre.InnerHtml = comp.system_name;
            sectabout1.Src = "~/files/site/" + par.photo_about;
            txthistoire.Src = "~/files/site/" + par.about_contexte_photo;
            txtemail.InnerText = comp.email_system;
            txtphone.InnerText = comp.tel;
            txtcoordonee.InnerHtml = comp.titre_system;

            objcat.Chargement_GDV(listhistorique, "horaire", 0);
            objcat.Chargement_GDV(listfaq, "faq", 0);


            //mission
            objmi.Chargement_GDV(listmis);

            //domaine
            objcha.afficherDetails("ambassadeur", cha);


            //informations sur about : A Propos (About)
            txtnmamb.InnerHtml = comp.system_name;
            imgamb.Src = "~/files/site/" + par.about_contexte_photo;
            txtprofilamb.InnerHtml = par.about_intervention;
           
          
        }

    }
}