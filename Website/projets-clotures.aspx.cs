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
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class projets_clotures : System.Web.UI.Page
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
        Partenaire_Class part = new Partenaire_Class();
        IPartenaire objpart = new PartenaireImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objcat = new CategorieImp();

        static string lan;
        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;


        static int n;



        static int id, idpers, rol, idrole;



        protected void Page_Load(object sender, EventArgs e)
        {
          

            if (!IsPostBack)
            {
                getdata();
               // LoadString();
             //   parcour();
                //lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Website.MasterSite.lag; 


            }
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                objcat.Chargement_Listview(listproje, "projet", "cloturé", "publié", 0);
            else objcat.searchList(listproje,"projet",txt_srch.Value,"cloturé","publié", 0);


        }

        protected void listproje_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewprojeact")
            {
                Response.Redirect("~/detailprojet.aspx?id=" + index);
            }
        }

        protected void parcour()
        {//depense
            foreach (ListViewDataItem row in this.listproje.Items)
            {
                //if (row.ItemType == DataControlRowType.)
                //{
                try
                {
                    Label lbldescrit = (Label)row.FindControl("lbldescat");
                    Label lbldescript = (Label)row.FindControl("lbldescript");

                    if (lbldescrit.Text != "" || lbldescrit.Text != null)
                    {
                        lbldescrit.Text = lbldescrit.Text.Substring(0, 50) + "...";

                    }
                    else lbldescript.Text = "";
                }
                catch (Exception e)
                {
                    Label lbldescrit = (Label)row.FindControl("lbldescat");
                    lbldescrit.Text = "";
                }

                //// Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
                //Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
                //rm = new ResourceManager("Website.App_GlobalResources.Lang", Assembly.GetExecutingAssembly()); //we configure resource manages for mapping with resource files in App_GlobalResources folder.
                //ci = Thread.CurrentThread.CurrentCulture;

                //lblnmserv.Text = rm.GetString("lblnmserv", ci);//same as//
                //lbldescript.Text = rm.GetString("lbldescript", ci);//same as//
            }

        }
        protected void lsitprojetacti_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeacti")
            {
                Response.Redirect("~/detailprojet.aspx?name=" + index);
            }
        }

        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view" || e.CommandName == "view0" || e.CommandName == "view1" || e.CommandName == "view2")
            {
                objblo.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, index, "blog");

                Response.Redirect("~/details.aspx?id=" + index);
            }

        }
       
        protected void listevent_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view3" || e.CommandName == "view4" || e.CommandName == "view5" || e.CommandName == "view6")
            {
                objblo.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, index, "blog");

                Response.Redirect("~/details.aspx?id=" + index);
            }
        }
        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            sectprojet.Style["background-image"] = Page.ResolveUrl("~/files/report/" + par.photo_rapport);

            objcat.Chargement_Listview(listproje, "projet","cloturé","publié",0);

            //     txtvision.InnerText = par.about_vision;
          
            //    txtpub.InnerText = par.mot_publicite;
            //mission
            //  objmi.Chargement_GDV(listmis);

           
            //projet
         //   objblo.Chargement_GDV(listproje, 0, "projet", 3);

        }

    }
}