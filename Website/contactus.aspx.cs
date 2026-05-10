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
using Website.Imp;

namespace Website
{
    public partial class contactus : System.Web.UI.Page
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
                //lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Session["Lang"].ToString();
                //  lbllang.Text = Website.MasterSite.lag; 


            }
        }
    
      
        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            messageenvoye();
        }
        protected void btn_enreg_ServerClick1(object sender, EventArgs e)
        {
            messageenvoye();
        }
        protected void btnenreg_ServerClick(object sender, EventArgs e)
        {
            messageenvoye();
        }


        private void messageenvoye()
        {
            try
            {
                if (txt_nm.Value == "" || message.Value == "" || txt_message.Value=="")
                {
                    Response.Write("<script LANGUAGE=JavaScript>alert('Renseignez au moins votre nom, téléphone, sujet et corps de votre message.!!!')</script>");

                 
                }
                else
                {
                    mes.name_exp = txt_nm.Value;
                    mes.tel_exp = txtphon.Value;
                    mes.mail_exp = txt_email.Value;
                    mes.message = txt_message.Value;
                    mes.timestamp = "";
                    mes.vied = "no";
                    mes.reply = "";
                    mes.other = "";
                    mes.type_msg = "privé";
                    mes.dateenvoie_msg = DateTime.Now.ToString();
                    mes.datevue_msg = "";
                    mes.status_msg = "envoyé";

                    info = objmes.addMessage(mes);
                    if (info == 1)
                    {
                        // msg.Text = "";
                        Response.Write("<script LANGUAGE=JavaScript>alert('Votre message a été bien envoyé.!!!')</script>");

                        txt_nm.Value = "";
                        txtphon.Value = "";
                        txt_email.Value = "";
                        txt_message.Value = "";
                        message.Value = "";
                    }
                    else
                    {
                        Response.Write("<script LANGUAGE=JavaScript>alert('Votre message est non envoyé.!!!')</script>");

                        // msg.Text = "Votre message n'a pas été bien envoyé";
                    }
                }

            }
            catch (SqlException e)
            {
                Response.Write("<script LANGUAGE=JavaScript>alert('Probleme Technique.!!!')</script>");

                //  msg.Text = "Probleme Technique";
            }
        }
      
        void getdata()
        {

            objcomp.afficherDetails(comp);

            //adress.InnerText = comp.adresse;
            objpar.afficherDetails(par);
           sectcontact.Style["background-image"] = Page.ResolveUrl("~/files/site/" + par.photo_contact);
            txtcontaxt.Src = "~/files/site/" + par.photo_contact;

            //    txtpub.InnerText = par.mot_publicite;
            //mission
            //  objmi.Chargement_GDV(listmis);


            txtemail.InnerText = "mailto:" + comp.email_system;
            txtphone.HRef = "tel:" + comp.tel;
            txtphone.InnerText = comp.tel;

            txtadresse.InnerText = comp.adresse;
          
          
            txtfacbkaccount.InnerText = comp.Idfcbk;
            txttwitteraccount.InnerText = comp.Idtwitter;
            txtlinkedinaccount.InnerText = comp.IdLinkedIn;


        }

    }
}