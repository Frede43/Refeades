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
    public partial class projetactivite : System.Web.UI.Page
    {
        Blog_Class bg = new Blog_Class();
        Blog_Class bl = new Blog_Class();
        IBlog obj = new BlogImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objc = new CategorieImp();
        Categorie_Class prov = new Categorie_Class();
        ICategorie objcat = new CategorieImp();
        int info;
        string nscno; static int idrole, idpers, n;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ICommonCode co = new CommonCode();
        static string img2, img1, img1ph, ph, mydate,doc;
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

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addprojetactivite"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");


                }
                else Response.Redirect("~/loginconnect.aspx");
                if (nscno == null)
                {
                    btn_enreg.InnerText = "Enregistrer";
                }
                else
                {
                    edit();
                    btn_enreg.InnerText = "Modifier";
                }


            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
            msg_succes1.Visible = false;
            msg_error1.Visible = false;
            objc.chargerCat(drpd_categ_bog,"projet", "Selectionner la catégorie du projet");
        }

        protected void linkdomaine_Click(object sender, EventArgs e)
        {
            blog.Visible = false;
            domn.Visible = true;
        }
        protected void btnretour_ServerClick(object sender, EventArgs e)
        {
            blog.Visible = true;
            domn.Visible = false;
        }
        protected void btndomain_ServerClick(object sender, EventArgs e)
        {
            adCat();
        }
        public void adCat()
        {
            try
            {
                if (txt_nm.Value == "")
            {
                msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Renseignez tous les champs";
            }
            else
            {
                if (filedom.HasFile)
                {
                    filedom.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(filedom.FileName));
                    string img = Path.GetFileName(filedom.FileName);

                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".png" || ext.Extension == ".jpeg" || ext.Extension == ".gif" || ext.Extension == ".jpg" || ext.Extension == ".jfif")
                    {
                        if (filedom.PostedFile.ContentLength < 104857600)
                        {
                            ph = img;

                        }
                        else
                        {
                            msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Votre Photo est volumineuse! Il faut qu'elle pese 100Mb";

                        }

                    }
                    else
                    {
                        msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "La photo doit avoir ces extentions : .png, .jfif, .jpg, .gif, .jpeg ";

                    }


                }
                else ph = "No Image";

                if (file_doc.HasFile)
                {
                    file_doc.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_doc.FileName));
                    string img = Path.GetFileName(file_doc.FileName);

                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".pdf")
                    {
                        if (file_doc.PostedFile.ContentLength < 104857600)
                        {
                            doc = img;

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Votre Document est volumineux! Il faut qu'il pese 100Mb";

                        }

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Le document doit avoir ces extentions : .pdf ";

                    }


                }
                else doc = "No Doc";

                prov.NMCAT = txt_nm.Value;
                prov.DESCRPITCAT = txt_descript.Value;
                prov.Img = ph;
                prov.typedom = "projet";
                prov.status = drpd_statusproje.SelectedValue;
                prov.docdom = doc;
                    prov.name = co.GenerateSlug(txt_nm.Value);


                info = objcat.addCate(prov);
                if (info == 1)
                {
                    objc.chargerCat(drpd_categ_bog, "projet", "Selectionner la catégorie");
                    blog.Visible = true;
                    domn.Visible = false;

                }
                else
                {
                    msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce Projet Existe deja";

                }
            }

        }
            catch (SqlException e)
            {
                msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce domaine Existe deja";

            }

    //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
}

        void addBlog()
        {
            try
            {
                if (drpd_categ_bog.SelectedValue == "-1" || txt_titre.Value == "" || txt_date.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les Champs";

                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);
                        FileInfo ext = new FileInfo(img);


                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (file_upd.PostedFile.ContentLength < 104857600)
                            {
                                bl.titre = txt_titre.Value;
                                bl.Somaire = txt_resume.Value;
                                bl.presentateur = "";
                                bl.DatePub = Convert.ToDateTime(txt_date.Value).ToLongDateString();
                                bl.status = drpd_status.SelectedValue;
                                bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                                bl.NombreVues = 0;
                                bl.photo = img;
                                bl.video = img;
                                bl.TYPEBLOG = "projet";
                                bl.Tag = "Projet";
                                bl.Mois = Convert.ToDateTime(txt_date.Value).Month.ToString();
                                bl.Annee = Convert.ToDateTime(txt_date.Value).Year.ToString();
                                bl.name = co.GenerateSlug(txt_titre.Value);


                                info = obj.addBlog(bl);
                                if (info == 1)
                                {
                                    Response.Redirect("~/files/listprojetactivite.aspx");
                                }
                                else
                                {
                                    Response.Redirect("~/filess/listprojetactivite.aspx");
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
                if (drpd_categ_bog.SelectedValue == "-1" || txt_titre.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les Champs";

                }
                else
                {
                    if (file_upd.HasFile)
                    {

                        file_upd.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_upd.FileName));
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
                        obj.afficherDetails(Convert.ToInt32(nscno), "projet", bg);
                        img1 = bg.video;
                        //  img1ph= bg.photo;
                    }

                    if (txt_date.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno), "projet", bg);
                        mydate = bg.DatePub;
                        //  img1ph= bg.photo;
                    }
                    else mydate = txt_date.Value;


                    bl.titre = txt_titre.Value;
                    bl.Somaire = txt_resume.Value;
                    bl.presentateur = "";
                    bl.DatePub = Convert.ToDateTime(mydate).ToLongDateString();
                    bl.status = drpd_status.SelectedValue;
                    bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                    bl.NombreVues = 0;
                    bl.photo = img1;
                    bl.video = img1;
                    bl.Tag = "Projet";
                    bl.name = co.GenerateSlug(txt_titre.Value);


                    info = obj.edit(bl, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listprojetactivite.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/files/listprojetactivite.aspx");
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
                obj.afficherDetails(Convert.ToInt32(nscno), "projet", bl);
                // msg.Text = bl.IdCategBlog.ToString();
                drpd_categ_bog.SelectedValue = bl.IDCAT.ToString();
                txt_titre.Value = bl.titre;
                txt_resume.Value = bl.Somaire;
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