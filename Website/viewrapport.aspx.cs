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
    public partial class viewrapport : System.Web.UI.Page
    {
        private int info;
        string nscno;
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


        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            if (!IsPostBack)
            {
                if (nscno != null)
                {
                    initial_msg(); 
                    //LoadString();

                }
                else Response.Redirect("~/rapports.aspx");



            }
        }
        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewrap")
            {
                objblo.afficherDetails(index, "rapport", blo);
                bol.NombreVues = blo.NombreVues + 1;
                objblo.editadd(bol, index, "rapport");
                Response.Redirect("~/viewrapport.aspx?id=" + index);
            }
        }
      
        void initial_msg()
        {
            //blog
            objblo.Chargement_GDV(listv, 0, "rapport", 5);

            objblo.afficherDetails(Convert.ToInt32(nscno), "rapport", blo);
            // obj.Chargement_GDV(listv1, (int)pc.IDCAT, 1);
            txttitle.InnerText = "Date de Publication : " + blo.DatePub;
            txttitle1.InnerText = blo.titre;
            txttitle2.InnerText = blo.titre;
            imgreport.Src = "~/files/report/" + blo.Pdf;
            txtresume.InnerText = blo.Somaire;

            objpar.afficherDetails(par);

            txtmembr.InnerText = par.chiffre_membre;
            txtpersimpact.InnerText = par.chiffre_persimpacte;
            txtanneexist.InnerText = par.chiffre_anneexperience;
            txtparternkit.InnerText = objpart.count().ToString();

            // sectblogdetail.Attributes.Add("style", "background-image(~/file/site/)"+ pc.video);
            //sectblogdetail.Style["background-image"] = "~/file/site/"+pc.video;

            sectblogdetail.Style["background-image"] = Page.ResolveUrl("~/files/report/" + blo.video);
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                objblo.Chargement_GDV(listv, 0, "rapport", 5);
            else objblo.searchlist(listv, "rapport", 0, 0, txt_srch.Value);
        }

    }
}