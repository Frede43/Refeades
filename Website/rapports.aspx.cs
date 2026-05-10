using Website.Class;
using Website.Imp;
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

namespace Website
{
    public partial class rapports : System.Web.UI.Page
    {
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
        //private void LoadString()
        //{
        //    Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //    Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
        //    rm = new ResourceManager("Website.App_GlobalResources.Lang", Assembly.GetExecutingAssembly()); //we configure resource manages for mapping with resource files in App_GlobalResources folder.
        //    ci = Thread.CurrentThread.CurrentCulture;

        //    accuei.InnerText = rm.GetString("Home", ci); //Name is the resource manager string name that should mathch with Name solumn of resorce files and if that matches then the value against the name will be translated as mentioned for each languages.
        //    rappor.InnerText = rm.GetString("Report", ci); //same as//
        //    repor.InnerText = rm.GetString("repor", ci); //same as//
        //    txt_srch.Attributes.Add("placeholder", rm.GetString("txt_srch", ci));
        //    btnsearch.InnerText = rm.GetString("btnsearch", ci); //same as//

        //    chiff.InnerText = rm.GetString("chiff", ci);//same as//
        //    membe.InnerText = rm.GetString("membe", ci);//same as//
        //    persimpact.InnerText = rm.GetString("persimpact", ci);//same as//
        //    annexp.InnerText = rm.GetString("annexp", ci);//same as//

        //    footer#
        //    reportact.InnerText = rm.GetString("reportact", ci);//same as//
        //    raportact.InnerText = rm.GetString("raportact", ci);//same as//

        //    accuei.InnerText = rm.GetString("Home", ci); //Name is the resource manager string name that should mathch with Name solumn of resorce files and if that matches then the value against the name will be translated as mentioned for each languages.
        //    progm.InnerText = rm.GetString("Program", ci); //same as//
        //    footer#



        //}
        public void getDataGDV()
        {
            objblo.Chargement_GDV(lvRapports, 0, "rapport", 7);
           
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
            if (txt_srch.Value == "")
                objblo.Chargement_GDV(lvRapports, 0, "rapport", 7);
            else objblo.searchlist(lvRapports, "rapport", 0, 2, txt_srch.Value);

        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                objblo.afficherDetails(index, "rapport", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, index, "rapport");

                Response.Redirect("~/viewrapport.aspx?id=" + index);

            }

        }
    }
}
