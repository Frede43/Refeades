using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class news : System.Web.UI.Page
    {

        private int info, inf, pu, pumin, pumax;
        string nscno; float qte;
        static string img, etalong, etacar, typenm;

        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        Categorie_Class cat = new Categorie_Class();
        ICategorie objcat = new CategorieImp();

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
        Tag_Class ta = new Tag_Class();
        ITag objta = new TagImp();
        ResourceManager rm;
        CultureInfo ci;
        ServiceSite_Class pc = new ServiceSite_Class();
        ServiceSite_Class pce = new ServiceSite_Class();

        IServiceSite objpc = new ServiceSiteImp();

        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;



        static int n;


        static int id, idpers, rol, idrole;

        protected void drpd_categ_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpd_categ.SelectedValue != "-1")
            {
                objblo.Chargement_GDV(listblog, Convert.ToInt32(drpd_categ.SelectedValue), "blog", 1);
            }
            else objblo.Chargement_GDV(listblog, 0, "blog", 7);
        }

        //protected void drpd_type_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (drpd_type.SelectedValue!="-1")
        //    {
        //        objblo.searchlist(listblog,"blog",0,2,drpd_type.SelectedItem.ToString());
        //    }
        //    else objblo.Chargement_GDV(listblog, 0, "blog", 7);
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                getdata(); 
                //LoadString();
            }
        }
        public string GenerateSlug(string title)
        {
            return title.ToLower()
                        .Replace(" ", "-")
                        .Replace(",", "")
                        .Replace("'", "")
                        .Replace("?", "")
                        .Replace("!", "")
                        .Replace(".", "")
                        .Replace(":", "");
        }

        protected void OnPagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        {
            (listblog.FindControl("DataPager1") as DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
            objblo.Chargement_GDV(listblog, 0, "blog", 7);
        }

        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "view" || e.CommandName == "view0" || e.CommandName == "view1" || e.CommandName == "view2")
            {
                objblo.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, blo.IDEDU, "blog");

                Response.Redirect("~/details.aspx?name=" + index);
            }
            if ( e.CommandName == "view10")
           
            {
              
                objblo.afficherDetails(Convert.ToInt32(index), "blog", blo);
                // Tu récupères l'activité par l'ID
               // var activite = objblo.afficherDetails(index); // méthode à adapter selon ton code

                if (blo != null)
                {
                 
                    string slug = blo.Slug; // par exemple "mon-article"
                  //  string url = GetRouteUrl("DetailRoute", new { Slug = slug });

                 //   Response.Redirect(url);
                }
            }

        }
        protected string GetDetailUrl(string slug)
        {
            return GetRouteUrl("DetailRoute", new { Slug = slug });
        }
        protected void listcategorie_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewcat")
            {
                objblo.Chargement_GDV(listblog, index, "blog", 1);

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

        //protected void listevent_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        //{
        //    (listevent.FindControl("DataPager1") as DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        //   // objblo.Chargement_GDV(listevent, 0, "blog", 7);

        //}
        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            sectblog.Style["background-image"] = Page.ResolveUrl("~/files/blog/" + par.photo_blog);
           
            //event
            // objblo.Chargement_GDV(listevent, 0, "blog", 7);


            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);

            //blog
            objblo.Chargement_GDV(listblog, 0, "blog", 7);
            //event
            // objblo.Chargement_GDV(listevent, 0, "blog", 8);
            //blog
        //    objblo.Chargement_GDV(listblog, 0, "blog", 5);

          //  objcat.Chargement_GDV(listproje, "projet", 1);

            //categorie
            //objcat.Chargement_GDV(listcategorie, "domaine");
           // objpc.chargerService(drpd_type, "activite", "Selectionner le type d'actualité") ;
            //tag
            //   objta.Chargement_GDV(listtag);
            objcat.chargerCat(drpd_categ,"domaine","Selectionner le domaine d'activité");
        }
        protected void lsitprojetacti_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeacti")
            {
                Response.Redirect("~/detailprojet.aspx?name=" + index);
            }
        }
        protected void voirtouract_ServerClick(object sender, EventArgs e)
        {
            objblo.Chargement_GDV(listblog, 0, "blog", 7);
        }
        protected void voirtouractblog_ServerClick(object sender, EventArgs e)
        {
            //event
            objblo.Chargement_GDV(listblog, 0, "blog", 4);
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                objblo.Chargement_GDV(listblog, 0, "blog", 7);
            else objblo.searchlist(listblog, "blog", 0, 2, txt_srch.Value);
       
        
        }

    }
}