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
    public partial class role : System.Web.UI.Page
    {
        private int info;
        string nscno;
        Role_Class prov = new Role_Class();
        IRole obj = new RoleImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        static int id, idpers, rol, n, idrole;
        static string nme;
        string nm, usrnm;

        protected void Page_Load(object sender, EventArgs e)
        {
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                //n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addrole"));
                //if (n <= 0) Response.Redirect("~/files/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");

            nscno = Request.QueryString["id_role"];
            if (!IsPostBack)
            {
                initial_msg();
                if (nscno == null)
                {
                    btn_enreg.InnerText = "Enregistrer";
                    // Response.Redirect("~/sima/province.aspx/");
                }
                else

                {
                    btn_enreg.InnerText = "Modifier";
                    afficher();
                }

            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;

        }

        public void adPrv()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    prov.nom_role = txt_nm.Value.ToLower();
                    info = obj.add(prov);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listrole.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Role Existe deja";

                    }


                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce role Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        public void upte()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    prov.nom_role = txt_nm.Value.ToLower();
                    info = obj.edit(prov, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listrole.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/files/listrole.aspx");

                    }

                }
            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Role Existe deja";

            }
        }
        protected void btn_enreg_Click(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adPrv();

            }
            else
                upte();

        }

        protected void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), prov);
                txt_nm.Value = prov.nom_role;

            }
        }

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adPrv();

            }
            else
                upte();
        }
    }
}