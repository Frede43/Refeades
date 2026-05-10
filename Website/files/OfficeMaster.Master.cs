using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website.files
{
    public partial class OfficeMaster : System.Web.UI.MasterPage
    {
        IPersonnel objpe = new PersonnelImp();
        Personnel_Class pc = new Personnel_Class();
        IPermission objper = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ParamettreSite_Class par = new ParamettreSite_Class();
        IParamettreSite objpar = new ParamettreSiteImp();

        CompanySetting_Class comp = new CompanySetting_Class();
        ICompanySetting objcomp = new CompanysettingImp();

        string cdpswd; static string img;
        static int idrole, idpers, n;
        static string date = DateTime.Now.ToString("dd/MM/yyyy"), usr, pwd;

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];

            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                //n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addpersonnel"));
                //if (n <= 0) Response.Redirect("~/file/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                datasystemcl();
            }
        }
        void datasystemcl()
        {
            objpe.afficherDetails(Convert.ToInt64(idpers), pc);
            imgusr.ImageUrl = "~/files/logo/" + pc.PHOTO;
            nm.InnerText = pc.NMPERS;
            objcomp.afficherDetails(comp);

            objpar.afficherDetails(par);
            //titreinst.InnerText = comp.system_name;
            //poste.InnerText = pc.NIV_EUDE;


        }
        protected void prof_ServerClick(object sender, EventArgs e)
        {
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {

                Response.Cookies["iduser"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["role"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["usernm"].Expires = DateTime.Now.AddDays(-1);

                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
                Response.Cache.SetNoStore();

                Response.Redirect("~/loginconnect.aspx");
            }

        }
        public bool AfficherMenu(string menuValue)
        {

            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            bool rep = false;
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {

                try
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);

                    try
                    {
                        n = Convert.ToInt32(objper.count(Convert.ToInt32(idrole), menuValue));
                        if (n > 0)
                            rep = true;
                        else
                            rep = false;


                    }
                    catch (Exception ex)
                    {
                        Response.Write(ex.Message);
                    }

                }
                catch (Exception e)
                {
                }
                //   return menuValue;
            }
            return rep;
            //     }

        }
    }
}