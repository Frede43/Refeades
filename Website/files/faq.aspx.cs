using LinCom.Imp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website.files
{
    public partial class faq : System.Web.UI.Page
    {

        private int info;
        string nscno;
        Categorie_Class prov = new Categorie_Class();
        Categorie_Class pro = new Categorie_Class();
        ICategorie obj = new CategorieImp();
        static int idrole, idpers, n;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ICommonCode co=new CommonCode();
        static string ph, doc;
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

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addfaq"));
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

        public void adCat()
        {
            try
            {
                if (txt_nm.Value == "" && txt_descript.Value=="")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = "";
                    prov.typedom = "faq";
                    prov.status = drpd_status.SelectedValue;
                    prov.docdom = "";
                    prov.name = co.GenerateSlug(txt_nm.Value);

                    info = obj.addCate(prov);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listfaq.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cet Horaire Existe deja";

                    }
                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cet Horaire Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        public void upte()
        {
            try
            {
                if (txt_nm.Value == "" || txt_descript.Value=="")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = "";
                    prov.docdom = "";
                    prov.status = drpd_status.SelectedValue;
                    prov.name = co.GenerateSlug(txt_nm.Value);


                    info = obj.edit(prov, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listfaq.aspx");

                    }
                    else
                    {
                       Response.Redirect("~/files/listfaq.aspx");
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Vous n'avez rien changer";

                    }
                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cette questions Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }
        protected void btn_enreg_Click(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCat();

            }
            else
                upte();

        }

        protected void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), prov);
                txt_nm.Value = prov.NMCAT;
                txt_descript.Value = prov.DESCRPITCAT;
                drpd_status.SelectedValue = prov.status;

            }
        }

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCat();

            }
            else
                upte();
        }
    }
}