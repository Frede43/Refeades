using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.files;
using Website.Imp;

namespace Website
{
    public partial class home : System.Web.UI.Page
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
        ParamettreSite_Class pr = new ParamettreSite_Class();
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
        IChambre objcha = new ChambreImp();
        Chambre_Class cha = new Chambre_Class();
        

        static string lan;
        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;


        static int n;

     

        static int id, idpers, rol, idrole;

     
        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["Lang"] == null)
            //{
            //    Session["Lang"] = Request.UserLanguages[0];
            //}

            if (!IsPostBack)
            {
                getdata();
                //LoadString();
               // parcour();
                //lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Website.MasterSite.lag; 


            }
        }
        //private void LoadString()
        //{
        //    // Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //    Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //    rm = new ResourceManager("Website.App_GlobalResources.Lang", Assembly.GetExecutingAssembly()); //we configure resource manages for mapping with resource files in App_GlobalResources folder.
        //    ci = Thread.CurrentThread.CurrentCulture;

        //    //sommnous.InnerText = rm.GetString("sommnous", ci); //Name is the resource manager string name that should mathch with Name solumn of resorce files and if that matches then the value against the name will be translated as mentioned for each languages.
        //    //activte.InnerText = rm.GetString("activte", ci); //same as//
        //    txt1secthme.InnerText = rm.GetString("txthme1", ci); //same as//
        //    txt2secthme.InnerText = rm.GetString("txt2secthme", ci); //same as//
        //    txt3secthme.InnerText = rm.GetString("txt3secthme", ci); //same as//
        //    txt1secthme1.InnerText = rm.GetString("txt1secthme1", ci); //same as//
        //    txt2secthme1.InnerText = rm.GetString("txt2secthme1", ci); //same as//
        //    txt3secthme1.InnerText = rm.GetString("txt3secthme1", ci); //same as//
        //    txt1secthme2.InnerText = rm.GetString("txt1secthme2", ci); //same as//
        //    txt2secthme2.InnerText = rm.GetString("txt2secthme2", ci); //same as//
        //    txt3secthme2.InnerText = rm.GetString("txt3secthme2", ci); //same as//
        //    somnous.InnerText = rm.GetString("sommnous", ci);//same as//
        //    lirplus.InnerText = rm.GetString("lirplus", ci);//same as//
        //    lireplus1.InnerText = rm.GetString("lirplus", ci);//same as//
        //    contatcus.InnerText = rm.GetString("contatus", ci);//same as//
        //    contactus1.InnerText = rm.GetString("contatus", ci);//same as//
        //    contatcus3.InnerText = rm.GetString("contatus", ci);//same as//
        //    lireplus2.InnerText = rm.GetString("lirplus", ci);//same as//
        //    lireplus3.InnerText = rm.GetString("lirplus", ci);//same as//
        //    parternkit.InnerText = rm.GetString("parternkit", ci);//same as//
        //    abouttheme.InnerText = rm.GetString("abouttheme", ci);//same as//
        //    nosproje.InnerText = rm.GetString("nosproje", ci);//same as//
        //    mosprjet.InnerText = rm.GetString("nosproje", ci);//same as//
        //    nmprojet.InnerText = rm.GetString("nmprojet", ci);//same as//
        //    projeterrain.InnerText = rm.GetString("projeterrain", ci);//same as//
        //    teamkit.InnerText = rm.GetString("teamkit", ci);//same as//
        //    descptextteam.InnerText = rm.GetString("descptextteam", ci);//same as//
        //    temoignagekit.InnerText = rm.GetString("temoignagekit", ci);//same as//
        //    descripttemoignag.InnerText = rm.GetString("descripttemoignag", ci);//same as//
        //    mesenvoye1.InnerText = rm.GetString("mesenvoye1", ci);//same as//
        //                                                          //visio.InnerText = rm.GetString("visio", ci);//same as//
        //                                                          //missio.InnerText = rm.GetString("missio", ci);//same as//

        //    // chiff.InnerText = rm.GetString("chiff", ci);//same as//
        //    membe.InnerText = rm.GetString("membe", ci);//same as//
        //    persimpact.InnerText = rm.GetString("persimpact", ci);//same as//
        //    annexp.InnerText = rm.GetString("annexp", ci);//same as//

        //    //footer#
        //    progrm.InnerText = rm.GetString("progrm", ci);//same as//
        //    progrmdesc.InnerText = rm.GetString("progrmdesc", ci);//same as//
        //    //plusprogrm.InnerText = rm.GetString("plusprogrm", ci);//same as//
        //    //contatus.InnerText = rm.GetString("contatus", ci);//same as//
        //    activte1.InnerText = rm.GetString("activte1", ci);//same as//
        //    recentactivte.InnerText = rm.GetString("recentactivte", ci);//same as//
        //    //voirplusblog.InnerText = rm.GetString("lirplus", ci);//same as//
        //    activblog.InnerText = rm.GetString("activblog", ci);//same as//
        //    activerecentblog.InnerText = rm.GetString("activerecentblog", ci);//same as//
        //                                                                      // vrplusblog.InnerText = rm.GetString("lirplus", ci);//same as//
        //    mesenvoye.InnerText = rm.GetString("mesenvoye", ci);//same as//
        //    mesenvoyedescr.InnerText = rm.GetString("mesenvoyedescr", ci);//same as//
        //    //txt_nm.Attributes.Add("placeholder", rm.GetString("txt_nm", ci));
        //    //txt_tel.Attributes.Add("placeholder", rm.GetString("txt_tel", ci));
        //    //txt_email.Attributes.Add("placeholder", rm.GetString("txt_email", ci));
        //    //txt_message.Attributes.Add("placeholder", rm.GetString("txt_message", ci));
        //    //message.Attributes.Add("placeholder", rm.GetString("message", ci));
        //    //btn_enreg.InnerText = rm.GetString("btn_enreg", ci);//same as//

        //    txtabout.InnerText = rm.GetString("txtabout", ci);//same as//
        //                                                      // txtabout.InnerText = rm.GetString("txtvision", ci);//same as//
        //    conta.InnerText = rm.GetString("conta", ci); //same as//
        //    phon.InnerText = rm.GetString("phon", ci);//same as//
        //    emai.InnerText = rm.GetString("txt_email", ci);//same as//

        //    //txtvision.InnerText = rm.GetString("txtvision", ci);//same as//
        //    //txthme.InnerText = rm.GetString("txthme", ci);//same as//
        //    //txthme1.InnerText = rm.GetString("txthme1", ci);//same as//
        //    //txthme2.InnerText = rm.GetString("txthme2", ci);//same as//
        //    //txtpub.InnerText = rm.GetString("txtpub", ci);//same as//

        //}
        //protected void parcour()
        //{//depense
        //    foreach (ListViewDataItem row in this.lsitprojetacti.Items)
        //    {
        //        //if (row.ItemType == DataControlRowType.)
        //        //{
        //        try
        //        {
        //            Label lbldescrit = (Label)row.FindControl("lbldescat");
        //            Label lbldescript = (Label)row.FindControl("lbldescript");

        //            if (lbldescrit.Text != "" || lbldescrit.Text != null)
        //            {
        //                lbldescrit.Text = lbldescrit.Text.Substring(0, 50) + "...";

        //            }
        //            else lbldescript.Text = "";
        //        }
        //        catch (Exception e)
        //        {
        //            Label lbldescrit = (Label)row.FindControl("lbldescat");
        //            lbldescrit.Text = "";
        //        }

        //        //// Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //        //Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //        //rm = new ResourceManager("Website.App_GlobalResources.Lang", Assembly.GetExecutingAssembly()); //we configure resource manages for mapping with resource files in App_GlobalResources folder.
        //        //ci = Thread.CurrentThread.CurrentCulture;

        //        //lblnmserv.Text = rm.GetString("lblnmserv", ci);//same as//
        //        //lbldescript.Text = rm.GetString("lbldescript", ci);//same as//
        //    }

        //}
        protected void lsitprojetacti_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeacti")
            {
                Response.Redirect("~/detailprojet.aspx?name=" + index);
            }
        }
        protected void listproje_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeact")
            {
                Response.Redirect("~/detailprojet.aspx?name=" + index);
            }
        }

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            //messageenvoye();
        }
        protected void btn_enreg_ServerClick1(object sender, EventArgs e)
        {
           // messageenvoye();
        }
        protected void listsection_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewsecte")
            {

                Response.Redirect("~/detailsection.aspx?id=" + index);
            }
        }


        //private void messageenvoye()
        //{
        //    try
        //    {
        //        if (txt_nm.Value == "" || txt_message.Value == "")
        //        {
        //            msg.Text = "Renseignez au moins votre nom, tel et message";
        //        }
        //        else
        //        {
        //            mes.name_exp = txt_nm.Value;
        //            mes.tel_exp = "";
        //            mes.mail_exp = txt_email.Value;
        //            mes.message = txt_message.Value;
        //            mes.timestamp = "";
        //            mes.vied = "no";
        //            mes.reply = "";
        //            mes.other = "";
        //            mes.type_msg = "privé";
        //            mes.dateenvoie_msg = DateTime.Now.ToString();
        //            mes.datevue_msg = "";
        //            mes.status_msg = "envoyé";

        //            info = objmes.addMessage(mes);
        //            if (info == 1)
        //            {
        //                Response.Write("<script LANGUAGE=JavaScript>alert('Votre message a été bien envoyé.!!!')</script>");

        //                //  msg.Text = "Votre message a été bien envoyé";
        //                txt_nm.Value = "";
        //                // txt_tel.Value = "";
        //                txt_email.Value = "";
        //                txt_message.Value = "";
        //            }
        //            else
        //            {
        //                Response.Write("<script LANGUAGE=JavaScript>alert('Votre message est non envoyé.!!!')</script>");

        //                // msg.Text = "Votre message n'a pas été bien envoyé";
        //            }
        //        }

        //    }
        //    catch (SqlException e)
        //    {
        //        Response.Write("<script LANGUAGE=JavaScript>alert('Probleme Technique.!!!')</script>");

        //    }
        //}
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

        }
        protected void listservice_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewserv" || e.CommandName == "viewsev")
            {
                Response.Redirect("~/detailserviceconsulaire.aspx?id=" + index);
            }
        }
        protected void listprogrm_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewprogram")
            {
                Response.Redirect("~/detailprogramme.aspx?id=" + index);
            }
        }
        protected void listevent_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewblog" || e.CommandName == "view4" || e.CommandName == "view5" || e.CommandName == "view6")
            {
                objblo.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, index, "blog");

                Response.Redirect("~/detail.aspx?id=" + index);
            }
        }
        //protected void OnPagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        //{
        //    (listprogrm.FindControl("DataPager1") as DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        //    objblo.Chargement_GDV(listprogrm, 0, "programme", 3);
        //}

        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
            objpar.afficherDetails(pr);
            objcha.afficherDetails("ambassadeur", cha);

            img_home.Src = "~/files/site/" + pr.photo_home;
            img_hom.Src = "~/files/site/" + pr.photo_home;
            sectbackbg.Style["background-image"] = Page.ResolveUrl("~/files/site/" + pr.about_contexte_photo);
          
           // img_home_1.ImageUrl = "~/files/site/" + pr.photo_home1;

            txt_home.InnerText = pr.mes_home;
            txt_home_1.InnerText = pr.mes_home1;
            txt_home_2.InnerText = pr.mes_home2;
           

            //txtvideo.HRef = "~/files/videos/" + pr.video_presentation;
            //txtvideo1.HRef = "~/files/videos/" + pr.video_presentation;
            //txtvideo2.HRef = "~/files/videos/" + pr.video_presentation;

            img_home1.Src = "~/files/site/" + pr.photo_home2;
            img_hom1.Src = "~/files/site/" + pr.photo_home2;
           // img_home1_1.ImageUrl = "~/files/site/" + pr.photo_home3;
           // txt_home1.InnerText = pr.mes_titr;
          //  txt_home1_1.InnerText = pr.mes_titr1;
          //  txt_home1_2.InnerText = pr.mes_titr2;
          //  sectbackbg1.Style["background-image"] = Page.ResolveUrl("~/files/site/" + pr.photo_home2);


            img_home2.Src = "~/files/site/" + pr.photo_home4;
            img_hom2.Src = "~/files/site/" + pr.photo_home4;
            //img_home2_1.ImageUrl = "~/files/site/" + pr.photo_home5;
          //  txt_home2.InnerText = pr.mes_titre;
          //  txt_home2_1.InnerText = pr.mes_titre1;
         //   txt_home2_2.InnerText = pr.mes_titre2;
         //   sectbackbg2.Style["background-image"] = Page.ResolveUrl("~/files/site/" + pr.photo_home4);


            //informations sur about : historique
            txtnmamb.InnerHtml = comp.system_name;
            imgamb.Src = "~/files/site/" + pr.about_contexte_photo;
           // txtposteamb.InnerHtml = pr.mot_publicite;
           // txtquoteamb.InnerHtml = comp.titre_system;//d'autres contacte
            txtprofilamb.InnerHtml = pr.about_contexte;
            txtvision.InnerHtml = pr.about_vision;

            // objcat.Chargement_GDV(listservice, "serviceconsulaire",0);
            objcat.Chargement_GDV(listdoma, "domaine", 0);
            //  objcat.Chargement_GDV(listhistorique, "horaire",0);
            // txtintervention.InnerHtml = par.about_intervention;
            //txtabout.InnerText = par.about_contexte;

            //section 

            objmi.Chargement_GDV(listmission);
            //objmi.Chargement_GDV(listmiss);


            //sectcontact.Style["background-image"] = Page.ResolveUrl("~/file/pub/" + par.photo_publicite);
            //secthme.Src = "~/file/site/" + par.photo_home;
            //secthme1.Src = "~/file/site/" + par.photo_home1;
            //secthme2.Src = "~/file/site/" + par.photo_home2;
            //imgabout2.Src = "~/file/logo/" + comp.logo;
            //imgabout2.Src = "~/file/site/kitlogo.jpg";
            //imgabout2.Src = "~/file/site/kitlogo.jpg";
            //imgabout1.Src = "~/file/site/" + par.photo_home;
            //secthme.Src = "~/file/site/" + par.photo_home;
            //objcat.Chargement_GDV(lsitprojetacti, "projet");
            ////    secthme.Style["background-image"] = Page.ResolveUrl("~/file/site/" + par.photo_home);
            ////   txthme.InnerText = par.mes_home;
            ////   secthme1.Style["background-image"] = Page.ResolveUrl("~/file/site/" + par.photo_home1);
            ////   txthme1.InnerText = par.mes_home1;

            ////   secthme2.Style["background-image"] = Page.ResolveUrl("~/file/site/" + par.photo_home2);
            ////   txthme2.InnerText = par.mes_home2;

            ////    sectabout.Style["background-image"] = Page.ResolveUrl("~/file/logo/" + comp.logo);
            ////    sectchiffre.Style["background-image"] = Page.ResolveUrl("~/file/site/" + par.photo_home);
            ////   sectpub.Style["background-image"] = Page.ResolveUrl("~/file/pub/" + par.photo_publicite);
            ////  txtabout.InnerText = par.about_contexte;

            //videopresentation.Src = "~/file/videos/" + par.video_presentation;
            //chmbsecto.InnerText = objcha.count("Chambre sectorielle", "enfant").ToString();
            //chmbtrans.InnerText = objcha.count("Chambre transversale", "enfant").ToString();
            //chmbprov.InnerText = objcha.count("Chambre provinciale", "enfant").ToString();
            //parten.InnerText = objpart.count().ToString();

            ////     txtvision.InnerText = par.about_vision;
            ////txtmembr.InnerText = par.chiffre_membre;
            ////txtpersimpact.InnerText = par.chiffre_persimpacte;
            ////txtanneexist.InnerText = par.chiffre_anneexperience;
            ////txtparternkit.InnerText = objpart.count().ToString();
            ////    txtpub.InnerText = par.mot_publicite;
            ////mission
            ////  objmi.Chargement_GDV(listmis);
            ////personnel-teams
            ////  objpers.Chargement_GDV(listpersonnel, "membre");
            ////programme
            ////   objblo.Chargement_GDV(listprogrm, 0, "programme", 3);
            ////blog
            objblo.Chargement_GDV(listblog, 0, "blog", 3);
           // objblo.Chargement_GDV(listcommunique, 0, "communique", 3);
          //  objblo.Chargement_GDV(listopportunite, 0, "opportunite", 3);
            ////event
            ////   objblo.Chargement_GDV(listevent, 0, "blog", 4);
            ////temoignage
            ////   objblo.Chargement_GDV(listtestmony, 0, "temoignage", 7);
            ////
            ////projet
             objcat.Chargement_GDV(listproje, "projet",3);
             objcat.Chargement_GDV(listprojecloture, "projet",4);

           // txtemail.InnerText = comp.email_system;
           // txtphone.HRef = "tel:" + comp.tel;
          //  txtphone.InnerText = comp.tel;

            ////txtadresse.InnerText = comp.adresse;
        }

    }
}