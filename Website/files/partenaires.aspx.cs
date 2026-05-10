using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Input;

namespace Website.files
{
    public partial class partenaires : System.Web.UI.Page
    {
        private int info;
        string nscno, code;
        Partenaire_Class pc = new Partenaire_Class();
        Partenaire_Class iv = new Partenaire_Class();
        IPartenaire obj = new PartenaireImp();
       
        Role_Class rol = new Role_Class();
        IRole objrol = new RoleImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        static int idrole, idpers, n;
        static string img, cni;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addpartenaire"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");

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
        protected void init_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }
     
        public void adCmn()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    pc.PARTEN_name = txt_nm.Value;
                    pc.email_system = txt_email.Value;
                    pc.SITE_system = txt_WebSite.Value;
                    pc.tel = txt_phone.Value;
                    pc.STATUS = drpd_status.SelectedValue;


                    if (!photo.HasFile)
                    {
                        img = "No Image";
                    }
                    else
                    {
                        img = Path.GetFileName(photo.FileName);
                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (photo.PostedFile.ContentLength < 104857600)
                            {
                                photo.SaveAs(Server.MapPath("~/files/patner/") + Path.GetFileName(photo.FileName));
                                pc.logo = img;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir une taille de moins de 100MB";

                            }
                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette photo ne figure pas les extentions valides";

                        }
                    }

                    pc.logo = img;

                    info = obj.add(pc);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listpartenaire.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Partenaire Existe deja";

                    }
                }
            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Investisseur Existe deja";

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
                    pc.PARTEN_name = txt_nm.Value;
                    pc.email_system = txt_email.Value;
                    pc.SITE_system = txt_WebSite.Value;
                    pc.tel = txt_phone.Value;
                    pc.STATUS = drpd_status.SelectedValue;

                    if (!photo.HasFile)
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno), iv);
                        img = iv.logo;
                    }
                    else
                    {
                        img = Path.GetFileName(photo.FileName);
                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (photo.PostedFile.ContentLength < 104857600)
                            {
                                photo.SaveAs(Server.MapPath("~/files/patner/") + Path.GetFileName(photo.FileName));
                                pc.logo = img;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir une taille de moins de 100MB";

                            }
                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette photo ne figure pas les extentions valides";

                        }
                    }

                    pc.logo = img;

                    info = obj.edit(pc, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listpartenaire.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Partenaire Existe deja";

                    }

                }
            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Partenaire Existe deja";

            }
        }
        protected void btn_enreg_Click(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCmn();

            }
            else
                upte();

        }

        protected void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), pc);
                txt_nm.Value= pc.PARTEN_name;
                txt_email.Value=pc.email_system;
                txt_WebSite.Value= pc.SITE_system ;
                txt_phone.Value= pc.tel;
                drpd_status.SelectedValue= pc.STATUS;
            }
        }
        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCmn();

            }
            else
                upte();
        }


    }
}