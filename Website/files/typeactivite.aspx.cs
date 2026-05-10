using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website.files
{
    public partial class typeactivite : System.Web.UI.Page
    {
        private int info;
        string nscno; static string ph;
        ServiceSite_Class pc = new ServiceSite_Class();
        ServiceSite_Class pce = new ServiceSite_Class();

        IServiceSite obj = new ServiceSiteImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        static int idrole, idperson, percent, nbrejour, nbrejouractu, n; static long idpers;

        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (!IsPostBack)
            {
                initial_msg();

                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idperson = Convert.ToInt32(idperso.Value);
                    objpers.afficherDetails("principal", pers, 2);
                    idpers = pers.IDPERS;

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addtypeactivite"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");


                }
                else Response.Redirect("~/loginconnect.aspx");

                if (nscno == null)
                {
                    bntenreg.InnerText = "Enregistrer";
                    // Response.Redirect("~/sima/province.aspx/");

                }
                else

                {
                    bntenreg.InnerText = "Modifier";
                    afficher();
                }

            }
        }

        private void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), pc);
                txt_nm.Value = pc.NMSERV;
              
            }
        }

        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }
        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                addserv();

            }
            else
                upte();
        }

        private void upte()
        {
            try
            {
               
                pc.NMSERV = txt_nm.Value;
                pc.DESCRIPTION = "";
                pc.STATUS = "publié";
                pc.PHOTO = "No Image";
                info = obj.edit(pc, Convert.ToInt32(nscno));
                if (info == 1)
                {
                    Response.Redirect("~/files/listtypeactivite.aspx");
                }
                else
                {
                    Response.Redirect("~/files/listtypeactivite.aspx");

                }


            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce type Existe deja";

            }
        }

        private void addserv()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                   
                    pc.NMSERV = txt_nm.Value;
                    pc.DESCRIPTION = "";
                    pc.STATUS = "publié";
                    pc.PHOTO = "No Image";
                    pc.TYPESERVICE = "activite";
                    info = obj.addServ(pc);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listtypeactivite.aspx");
                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce type d'activite existe deja";
                    }
                }
            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce type d'activite existe deja";
            }
        }



        protected void initial_ServerClick(object sender, EventArgs e)
        {
            txt_nm.Value = "";
        }
    }
}