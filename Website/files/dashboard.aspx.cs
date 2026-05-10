using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Website.files
{
    public partial class dashboard : System.Web.UI.Page
    {
        private int info, inf, pu, pumin, pumax;
        string nscno; float qte;
        static string img, etalong, etacar, typenm;

        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        CompanySetting_Class comp = new CompanySetting_Class();
        ICompanySetting objcomp = new CompanysettingImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        MessageSite_Class mes = new MessageSite_Class();
        IMessageSite objmes = new MessageSiteImp();
        ParamettreSite_Class par = new ParamettreSite_Class();
        IParamettreSite objpar = new ParamettreSiteImp();
        Mission_Class mi = new Mission_Class();
        IMission objmi = new MissionImp();
        Blog_Class blo = new Blog_Class();
        Blog_Class bol = new Blog_Class();
        IBlog objblo = new BlogImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objcat = new CategorieImp();
        Partenaire_Class iv = new Partenaire_Class();
        IPartenaire objpart = new PartenaireImp();
        string date = DateTime.Now.ToString(), cdprod, nm, usrnm;


        static int n;


        static int id, idpers, rol, idrole;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                getdata();
            }
        }

        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);


          //  txtprogramme.InnerText = objblo.count("programme",0,0).ToString();
            txtblog.InnerText = objblo.count("blog", 0, 0).ToString();
          //  txtmission.InnerText = objmi.count().ToString();
            txtpartenaire.InnerText = objpart.count().ToString();
         //   txtrapport.InnerText = objblo.count("rapport", 0, 0).ToString();
           // txtuser.InnerText = objpers.count().ToString();
            txtmessage.InnerText = objmes.count("",0).ToString();
          
            //message
            objmes.Chargement_GDV(gdv,0);
            nbr.Text = objmes.count("", 0).ToString();


        }
        protected void gdv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gdv.PageIndex = e.NewPageIndex;
            objmes.Chargement_GDV(gdv,0);
        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
       
            if (e.CommandName == "delete")
            {
                try
                {
                    info = objmes.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/dashboard.aspx");
                    }
                    else
                    {
                        //  msg.Text = "Modification echoue";
                        //msg.Text = id.ToString();
                    }


                }
                catch (SqlException ex)
                {
                    // msg.Text = "Cette Province existe deja";
                }
            }
        }

        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                objmes.Chargement_GDV(gdv, 0);
            else objmes.search(gdv,txt_srch.Value,0);
        }

    }
}