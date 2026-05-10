using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class PageMaster : System.Web.UI.MasterPage
    {

        private int info, inf, pu, pumin, pumax;
        string nscno; float qte;
        static string img, etalong, etacar, typenm;
        // HttpCookie langu = new HttpCookie("langu");
        ResourceManager rm;
        CultureInfo ci;

        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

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
        Partenaire_Class part = new Partenaire_Class();
        IPartenaire objpart = new PartenaireImp();
        ServiceSite_Class serv = new ServiceSite_Class();
        IServiceSite objserv = new ServiceSiteImp();

        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;

        static int n;

        public static string lag;
        static int id, idpers, rol, idrole;
        protected void Page_Load(object sender, EventArgs e)
        {
           
            if (!IsPostBack)
            {

                getdata();
                // LoadString(); //This function is used to translate languages based on selected languages
                // sharefacebook();
               
            }
        }
     
        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            //int index = Convert.ToInt32(e.CommandArgument);
            //if (e.CommandName == "view" || e.CommandName == "view0" || e.CommandName == "view1" || e.CommandName == "view2")
            //{
            //    objblo.afficherDetails(index, "blog", blo);
            //    bol.NombreVues = blo.NombreVues + 1;
            //    objblo.editadd(bol, index, "blog");

            //    Response.Redirect("~/newsdetail.aspx?id=" + index);
            //}

        }
        void sharefacebook()
        {
            //HtmlMeta tag = new HtmlMeta();
            //tag.Name = "title";
            //tag.Content = "This is the Title";
            //Page.Header.Controls.Add(tag);
            ////  HtmlMeta tag = new HtmlMeta();
            //tag.Name = "description";
            //tag.Content = "This is a short summary of the page.";
            //Page.Header.Controls.Add(tag);
            //HtmlLink link = new HtmlLink();
            //link.Href = "http://www.murrayhilltech.com/images/LogoColorNoText.jpg";
            //link.Attributes["rel"] = "image_src";
            //Page.Header.Controls.Add(link);
        }
        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);

            titlenm.Text = comp.system_name;
            titlenm1.InnerText = comp.system_name;
            titlenm2.InnerText = comp.system_name;
            titlenm3.InnerText = comp.system_name;
            txtpub.InnerText = par.mot_publicite;
            txtemail.InnerText = comp.email_system;
            txtemail1.InnerText = comp.email_system;
            // txtphone.InnerText = comp.tel;

            // Affichage du logo dans le topbar et le footer
            if (!string.IsNullOrEmpty(comp.logo))
            {
                logoTopbar.Src = ResolveUrl("~/files/logo/" + comp.logo);
                logoFooter.Src = ResolveUrl("~/files/logo/" + comp.logo);
            }
            //partenaire
            // objpart.Chargement_GDV(listpart);
            txtadresse.InnerText = comp.adresse;
            txtadresse1.InnerText = comp.adresse;
            txtphone1.InnerText = comp.tel;
            txtphone.InnerText = comp.tel;
            txtpub.InnerText = par.mot_publicite;
            facbkaccount.HRef = comp.Idfcbk;
           // facbkaccount1.HRef = comp.Idfcbk;
            instaaccount.HRef = comp.IdStragram;
            twitteraccount.HRef = comp.Idtwitter;
          //  twitteraccount1.HRef = comp.Idtwitter;
            linkedinaccount.HRef = comp.IdLinkedIn;
          //  linkedinaccount1.HRef = comp.IdLinkedIn;

            objpart.Chargement_GDV(listpartenaire);
            objpart.Chargement_GDV(listpartenaire1);
            objserv.Chargement_GDV(listgalarie, "galerie");
            //// txtemail1.InnerText = comp.email_system;
            // txttwiter.HRef = comp.Idtwitter;
            // txtfacebook.HRef = comp.Idfcbk;
            // txtinstagram.HRef = comp.IdStragram;
            // txtlinkedin.HRef = comp.IdLinkedIn;
            // txtyoutube.HRef = comp.Idyoutube;

            // //blog
            // objblo.Chargement_GDV(listblo, 0, "blog", 6);


        }

    }
}