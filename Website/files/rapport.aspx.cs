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
using LinCom.Imp;

namespace Website.files
{
    public partial class rapport : System.Web.UI.Page
    {
        Blog_Class bg = new Blog_Class();
        Blog_Class bl = new Blog_Class();
        IBlog obj = new BlogImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objc = new CategorieImp();
        int info;
        string nscno; static int idrole, idpers, n;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ICommonCode co = new CommonCode();
        static string img2, img1, img1ph,mydate;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            if (!IsPostBack)
            {
                initial_msg();

                HttpCookie idperso = Request.Cookies["iduser"];
                HttpCookie role = Request.Cookies["role"];
                HttpCookie usrnm = Request.Cookies["usernm"];
                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addrapport"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");


                }
                else Response.Redirect("~/loginconnect.aspx");
                if (nscno == null)
                {
                    btn_enreg.InnerText = "Enregistrer";
                }
                else
                {
                    btn_enreg.InnerText = "Modifier"; edit();
                }
              
               
            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;

            objc.chargerCat(drpd_categ_bog);
            objc.afficherDetails("rapport", cat);
            drpd_categ_bog.SelectedValue = cat.IDCAT.ToString();

          
        }
      
        void addBlog()
        {
            try
            {
                if (txt_titre.Value == "" || txt_auteur.Value == "" || txt_date.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les Champs";

                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/report/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);
                        FileInfo ext = new FileInfo(img);


                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (file_upd.PostedFile.ContentLength < 104857600)
                            {


                                if (file_upd2.HasFile)
                                {
                                    file_upd2.SaveAs(Server.MapPath("~/files/report/") + Path.GetFileName(file_upd2.FileName));
                                    string img3 = Path.GetFileName(file_upd2.FileName);
                                    FileInfo ext2 = new FileInfo(img3);

                                    if (ext2.Extension == ".pdf" )
                                    {
                                        if (file_upd2.PostedFile.ContentLength < 104857600)
                                        {
                                            img2 = img3;
                                        }
                                    }
                                }
                                else img2 = img;


                                bl.titre = txt_titre.Value;
                                bl.name = co.GenerateSlug(txt_titre.Value);
                                bl.Somaire = txt_resume.Value;
                                bl.presentateur = txt_auteur.Value;
                                bl.DatePub = Convert.ToDateTime(txt_date.Value).ToLongDateString();
                                bl.status = drpd_status.SelectedValue;
                                bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                                bl.NombreVues = 0;
                                bl.photo = img;
                                bl.video = img;
                                bl.TYPEBLOG = "rapport";
                                bl.Tag = "";
                                bl.Pdf = img2;
                                bl.Mois = Convert.ToDateTime(txt_date.Value).Month.ToString();
                                bl.Annee = Convert.ToDateTime(txt_date.Value).Year.ToString();
                                info = obj.addBlog(bl);
                                if (info == 1)
                                {
                                    Response.Redirect("~/files/listrapport.aspx");
                                }
                                else
                                {
                                    Response.Redirect("~/files/listrapport.aspx");
                                }

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La video doit avoir une taille de moins de 100MB";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette Image ne figure pas les extentions valides suivantes : .png, .jfif, .jpg, .gif, .jpeg";

                        }

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Assurez vous que vous avez chargé la photo en respectant les extentions(les formats)";

                    }
                }

            }
            catch (SqlException e)
            {
            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }
        void updte()
        {
            try
            {
                if (drpd_categ_bog.SelectedValue == "-1" || txt_titre.Value == "" || txt_auteur.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les Champs";

                }
                else
                {
                    if (file_upd.HasFile)
                    {

                        file_upd.SaveAs(Server.MapPath("~/files/report/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);
                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (file_upd.PostedFile.ContentLength < 104857600)
                            {
                                img1 = img;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir une taille de moins de 100MB";

                            }
                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette Image 1 ne figure pas les extentions valides suivantes : .png, .jfif, .jpg, .gif, .jpeg";

                        }

                    }
                    else
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno),"rapport", bg);
                        img1 = bg.video;
                        //  img1ph= bg.photo;
                    }
                    if (file_upd2.HasFile)
                    {
                        file_upd2.SaveAs(Server.MapPath("~/files/report/") + Path.GetFileName(file_upd2.FileName));
                        string img3 = Path.GetFileName(file_upd2.FileName);
                        FileInfo ext2 = new FileInfo(img3);

                        if (ext2.Extension == ".pdf" )
                        {
                            if (file_upd2.PostedFile.ContentLength < 104857600)
                            {
                                img2 = img3;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Le dc doit avoir une taille de moins de 100MB";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette Image 2 ne figure pas les extentions valides suivantes : .png, .jfif, .jpg, .gif, .jpeg";

                        }

                    }
                    else
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno),"rapport", bg);
                        img2 = bg.Pdf;
                        //  img1ph= bg.photo;
                    }
                    if (txt_date.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno), "rapport", bg);
                        mydate = bg.DatePub;
                        //  img1ph= bg.photo;
                    }
                    else mydate = txt_date.Value;

                    bl.titre = txt_titre.Value;
                    bl.name = co.GenerateSlug(txt_titre.Value);
                    bl.Somaire = txt_resume.Value;
                    bl.presentateur = txt_auteur.Value;
                    bl.DatePub = Convert.ToDateTime(mydate).ToLongDateString();
                    bl.status = drpd_status.SelectedValue;
                    bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                    bl.NombreVues = 0;
                    bl.photo = img1;
                    bl.video = img1;
                    bl.Pdf = img2;
                    info = obj.edit(bl, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listrapport.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/files/listrapport.aspx");
                    }

                }

            }
            catch (SqlException e)
            {
            }

        }

        protected void btn_enreg_Click(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                addBlog();
            }
            else
            {
                updte();
            }

        }

        protected void edit()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno),"rapport", bl);
                // msg.Text = bl.IdCategBlog.ToString();
                drpd_categ_bog.SelectedValue = bl.IDCAT.ToString();
                txt_titre.Value = bl.titre;
                txt_resume.Value = bl.Somaire;
                txt_auteur.Value = bl.presentateur;
                txt_date.Value = bl.DatePub.ToString();
                drpd_status.SelectedValue = bl.status;

            }

        }

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                addBlog();
            }
            else
            {
                updte();
            }
        }
    }
}