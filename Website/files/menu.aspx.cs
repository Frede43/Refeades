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
    public partial class menu : System.Web.UI.Page
    {
        private int info;
        string nscno;
        Menu_Class prov = new Menu_Class();
        IMenu obj = new MenuImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        static int id, idpers, idrole, rol, n;
        static string nme;
        string nm, usrnm;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            if (!IsPostBack)
            {
                HttpCookie idperso = Request.Cookies["iduser"];
                HttpCookie role = Request.Cookies["role"];
                HttpCookie usrnm = Request.Cookies["usernm"];
                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addmenu"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");

                }
                else Response.Redirect("~/loginconnect.aspx");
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
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous le nom du Menu";
                }
                else
                {
                    if (drpd_etat.SelectedValue == "0")
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Vous ne pouvez pas creer un menu desactivé";

                    }
                    else
                    {
                        prov.INTITULE_MENU = txt_nm.Value.ToLower();
                        prov.Active = Convert.ToInt32(drpd_etat.SelectedValue);

                        info = obj.add(prov);
                        if (info == 1)
                        {
                            Response.Redirect("~/files/listmenu.aspx");

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Menu Existe deja";

                        }
                    }



                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cette Province Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        public void upte()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous le nom du Menu";
                }
                else
                {
                    prov.INTITULE_MENU = txt_nm.Value;
                    prov.Active = Convert.ToInt32(drpd_etat.SelectedValue);

                    info = obj.edit(prov, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listmenu.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/files/listmenu.aspx");

                    }


                }


            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cette Province Existe deja";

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
                txt_nm.Value = prov.INTITULE_MENU;
                drpd_etat.SelectedValue = prov.Active.ToString();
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