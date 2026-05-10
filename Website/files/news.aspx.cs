using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting;
using System.Security.Cryptography;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using LinCom.Imp;

namespace Website.files
{
    public partial class news : System.Web.UI.Page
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
        static string img2, img1, img1ph,ph,mydate;
        Tag_Class ta = new Tag_Class();
        ITag objta=new TagImp();
        TagBlog_Class tabl=new TagBlog_Class();
        ITagBlog objtabl=new TagBlogImp();

        ServiceSite_Class pc = new ServiceSite_Class();
        ServiceSite_Class pce = new ServiceSite_Class();

        IServiceSite objpc = new ServiceSiteImp();

        ICommonCode co = new CommonCode();

        DataTable dt = new DataTable();
        DataTable dat = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            if (!IsPostBack)
            {
                rempli();
                initial_msg();
                HttpCookie idperso = Request.Cookies["iduser"];
                HttpCookie role = Request.Cookies["role"];
                HttpCookie usrnm = Request.Cookies["usernm"];
                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addnews"));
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

                if (ViewState["Record"] == null)
                {//depense
                    dat.Columns.Add("Tag");
                 
                    ViewState["Record"] = dat;
                }
            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;

            msg_succes1.Visible = false;
            msg_error1.Visible = false;
        }
        void rempli()
        {
            objc.chargerCat(drpd_categ_bog,"domaine", "Selectionner la catégorie");
            objta.chargerTag(drpd_tag);
            objpc.chargerService(drpd_types,"activite","Selectionner le Type d'activité");
            //objta.Chargement_GDV(gdvtag);
        }
        public string GenerateSlug(string title)
        {
            return title.ToLower()
                        .Replace(" ", "-")
                        .Replace(",", "")
                        .Replace("'", "")
                        .Replace("?", "")
                        .Replace("!", "")
                        .Replace(".", "")
                        .Replace(":", "");
        }

        void Tabtagblog()
        {
            //try
            //{
                if (drpd_tag.SelectedValue == "-1" )
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Selectionner le tag";


                }
                else
                {
                // if (nscno == null)
                //  {//ajout normal
                gdvtag.Visible = true;
                     int i = gdvtag.Rows.Count;
                        dat = (DataTable)ViewState["Record"];
                        dat.Rows.Add(drpd_tag.SelectedItem);
                    gdvtag.DataSource = dat;
                    gdvtag.DataBind();
                   
                        drpd_tag.SelectedValue = "-1";
                      
                    //  }

                }

                return;
            //}
            //catch (Exception ec)
            //{
               
            //}
        }

        void addBlog()
        {
            try
            {
                if (drpd_categ_bog.SelectedValue == "-1" || txt_titre.Value == "" || txt_auteur.Value == "" || txt_date.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les Champs";

                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/blog/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);
                        FileInfo ext = new FileInfo(img);


                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (file_upd.PostedFile.ContentLength < 104857600)
                            {


                                if (file_upd2.HasFile)
                                {
                                    file_upd2.SaveAs(Server.MapPath("~/files/blog/") + Path.GetFileName(file_upd2.FileName));
                                    string img3 = Path.GetFileName(file_upd2.FileName);
                                    FileInfo ext2 = new FileInfo(img3);

                                    if (ext2.Extension == ".ico" || ext2.Extension == ".png" || ext2.Extension == ".jpg" || ext2.Extension == ".jpeg")
                                    {
                                        if (file_upd2.PostedFile.ContentLength < 104857600)
                                        {
                                            img2 = img3;
                                        }
                                    }
                                }
                                else img2 = img;


                                bl.titre = txt_titre.Value;
                                bl.Somaire = txt_resume.Value;
                                bl.presentateur = txt_auteur.Value;
                                bl.DatePub =txt_date.Value;
                                bl.status = drpd_status.SelectedValue;
                                bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                                bl.description = txt_Resumedescript.Value;
                                bl.NombreVues = 0;
                                bl.photo = img2;
                                bl.video = img;
                                bl.TYPEBLOG = "blog";
                                bl.TYPEEVENT = Convert.ToInt32(drpd_types.SelectedValue);
                                bl.Tag = drpd_types.SelectedItem.ToString();
                                bl.Addededby = idpers;
                                bl.Mois = Convert.ToDateTime(txt_date.Value).Month.ToString();
                                bl.Annee = Convert.ToDateTime(txt_date.Value).Year.ToString();
                                bl.Slug = co.GenerateSlug(txt_titre.Value);
                                bl.Url = "";
                                bl.name = co.GenerateSlug(txt_titre.Value);


                                info = obj.addBlog(bl);

                                int ro = gdvtag.Rows.Count;
                                if (ro > 0) { adDetailTag(0); }
                                Response.Redirect("~/files/listnews.aspx");
                                //if (info == 1)
                                //{
                                //    Response.Redirect("~/file/listnews.aspx");
                                //}
                                //else
                                //{
                                //    Response.Redirect("~/file/listnews.aspx");
                                //}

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

        protected void linkdomaine_Click(object sender, EventArgs e)
        {
            blog.Visible = false;
            domn.Visible = true;
            tagform.Visible = false;
            typeactivite.Visible = false;

        }

        protected void btndomain_ServerClick(object sender, EventArgs e)
        {
            adCat();
        }

        protected void linktag_Click(object sender, EventArgs e)
        {
            blog.Visible = false;
            domn.Visible = false;
            tagform.Visible = true;
            typeactivite.Visible = false;
        }

        protected void bntenregtag_ServerClick(object sender, EventArgs e)
        {
            adTAG();
        }

        protected void btnretour_ServerClick(object sender, EventArgs e)
        {
            blog.Visible = true;
            domn.Visible = false;
            tagform.Visible = false;
            typeactivite.Visible = false;
        }

        protected void drpd_tag_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpd_tag.SelectedValue != "-1")
                Tabtagblog();
        }

        protected void linkajouttag_Click(object sender, EventArgs e)
        {
            Tabtagblog();
        }
        protected void bntenregactiv_ServerClick(object sender, EventArgs e)
        {
            addTypeactivite();
        }

        protected void btnretourtag_ServerClick(object sender, EventArgs e)
        {
            blog.Visible = true;
            domn.Visible = false;
            tagform.Visible = false;
            typeactivite.Visible = false;

        }

        protected void retour_activ_ServerClick(object sender, EventArgs e)
        {
            blog.Visible = true;
            domn.Visible = false;
            tagform.Visible = false;
            typeactivite.Visible = false;

        }

        protected void linktype_Click(object sender, EventArgs e)
        {
            blog.Visible = false;
            domn.Visible = false;
            tagform.Visible = false;
            typeactivite.Visible = true;
        }
        private void addTypeactivite()
        {
            try
            {
                if (txt_typeactiv.Value == "")
                {
                    msg_succes3.Visible = false; msg_error3.Visible = true; msg_error3.Text = "Renseignez tous les champs";
                }
                else
                {
                    pc.NMSERV = txt_typeactiv.Value;
                    pc.DESCRIPTION = "";
                    pc.STATUS = "publié";
                    pc.PHOTO = "No Image";
                    pc.TYPESERVICE = "activite";
                    info = objpc.addServ(pc);
                    if (info == 1)
                    {
                        objpc.chargerService(drpd_types, "activite", "Selectionner le Type d'activité");
                        blog.Visible = true;
                        domn.Visible = false;
                        tagform.Visible = false;
                        typeactivite.Visible = false;
                    }
                    else
                    {
                        msg_succes3.Visible = false; msg_error3.Visible = true; msg_error3.Text = "Ce type existe deja";
                    }
                }
            }
            catch (SqlException e)
            {
                msg_succes3.Visible = false; msg_error3.Visible = true; msg_error3.Text = "Ce type existe deja";
            }
        }


        public void adCat()
        {
            //try
            //{
                if (txt_nm.Value == "")
                {
                    msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Renseignez tous les champs";
                }
                else
                {
                    if (filedom.HasFile)
                    {
                        filedom.SaveAs(Server.MapPath("~/files/domain/") + Path.GetFileName(filedom.FileName));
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

                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = ph;
                    prov.typedom = "domaine";
                prov.status = "publié";
                prov.docdom = "No Doc";
                prov.name = co.GenerateSlug(txt_nm.Value);

                    info = objcat.addCate(prov);
                    if (info == 1)
                    {
                    objc.chargerCat(drpd_categ_bog,"domaine", "Selectionner la catégorie");
                    blog.Visible = true;
                        domn.Visible = false;
                    tagform.Visible = false;
                    typeactivite.Visible = false;
                    }
                    else
                    {
                        msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce domaine Existe deja";

                    }
                }

            //}
            //catch (SqlException e)
            //{
            //    msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce domaine Existe deja";

            //}

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }
        protected void gdvtag1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "del")
            {
                try
                {
                    info = objtabl.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        objtabl.Chargement_GDV(gdvtag1, Convert.ToInt64(nscno), 0);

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

       
        public void adTAG()
        {
            //try
            //{
            if (txttag.Value == "")
            {
                msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Renseignez tous les champs";
            }
            else
            {
                ta.NMTAG = txttag.Value;
               
                info = objta.addServ(ta);
                if (info == 1)
                {
                    objta.chargerTag(drpd_tag);
                    blog.Visible = true;
                    domn.Visible = false;
                    tagform.Visible = false;
                    typeactivite.Visible = false;

                }
                else
                {
                    msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce domaine Existe deja";

                }
            }

            //}
            //catch (SqlException e)
            //{
            //    msg_succes1.Visible = false; msg_error1.Visible = true; msg_error1.Text = "Ce domaine Existe deja";

            //}

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        public void adDetailTag(int d)
        {
            //try
            //{
                if (d == 0)
                {
                    int i = gdvtag.Rows.Count;

                    if (i > 0)
                    {
                        foreach (GridViewRow row in this.gdvtag.Rows)
                        {
                            if (row.RowType == DataControlRowType.DataRow)
                            {
                                long index = obj.numfich(idpers);
                                tabl.IDEDU = index;
                                objta.afficherDetails(row.Cells[0].Text, ta);
                                tabl.IDTAG = (int?)ta.IDTAG;

                                objtabl.addServ(tabl);
                            }
                        }
                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Vous devez ajouter au moins un tag sur cette publication";

                    }
                }
                else if (d==1)
                {
                    if (nscno!=null)
                    {
                        int i = gdvtag.Rows.Count;

                        if (i > 0)
                        {
                            foreach (GridViewRow row in this.gdvtag.Rows)
                            {
                                if (row.RowType == DataControlRowType.DataRow)
                                {
                                    long index = obj.numfich(idpers);
                                    tabl.IDEDU = Convert.ToInt64(nscno);
                                    objta.afficherDetails(row.Cells[0].Text, ta);
                                    tabl.IDTAG = (int?)ta.IDTAG;

                                    objtabl.addServ(tabl);
                                }
                            }
                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Vous devez ajouter au moins un tag sur cette publication";

                        }
                    }
                  
                }
                         

            //}
            //catch (Exception ec)
            //{
               
            //}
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

                        file_upd.SaveAs(Server.MapPath("~/files/blog/") + Path.GetFileName(file_upd.FileName));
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
                        obj.afficherDetails(Convert.ToInt32(nscno), "blog",bg);
                        img1 = bg.video;
                        //  img1ph= bg.photo;
                    }
                    if (file_upd2.HasFile)
                    {
                        file_upd2.SaveAs(Server.MapPath("~/files/blog/") + Path.GetFileName(file_upd2.FileName));
                        string img3 = Path.GetFileName(file_upd2.FileName);
                        FileInfo ext2 = new FileInfo(img3);

                        if (ext2.Extension == ".ico" || ext2.Extension == ".png" || ext2.Extension == ".jpg" || ext2.Extension == ".jpeg")
                        {
                            if (file_upd2.PostedFile.ContentLength < 104857600)
                            {
                                img2 = img3;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir une taille de moins de 100MB";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette Image 2 ne figure pas les extentions valides suivantes : .png, .jfif, .jpg, .gif, .jpeg";

                        }

                    }
                    else
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno),"blog", bg);
                        img2 = bg.photo;
                        //  img1ph= bg.photo;
                    }
                    if (txt_date.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno), "blog", bg);
                        mydate = bg.DatePub;
                        //  img1ph= bg.photo;
                    }
                    else mydate = txt_date.Value;

                    bl.titre = txt_titre.Value;
                    bl.Somaire = txt_resume.Value;
                    bl.presentateur = txt_auteur.Value;
                    bl.DatePub = (mydate);
                    bl.status = drpd_status.SelectedValue;
                    bl.IDCAT = Convert.ToInt32(drpd_categ_bog.SelectedValue);
                    bl.description = txt_Resumedescript.Value;
                    bl.NombreVues = 0;
                    bl.photo = img2;
                    bl.video = img1;
                    bl.TYPEEVENT = Convert.ToInt32(drpd_types.SelectedValue);
                    bl.Tag = drpd_types.SelectedItem.ToString();
                    bl.Slug = GenerateSlug(txt_titre.Value);
                    bl.Url = "";
                    bl.name = co.GenerateSlug(txt_titre.Value);


                    info = obj.edit(bl, Convert.ToInt32(nscno));
                    int ro = gdvtag.Rows.Count;
                    if (ro > 0) { adDetailTag(1); }
                    Response.Redirect("~/files/listnews.aspx");
                    //if (info == 1)
                    //{
                    //    Response.Redirect("~/file/listnews.aspx");
                    //}
                    //else
                    //{
                    //    Response.Redirect("~/file/listnews.aspx");
                    //}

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
                obj.afficherDetails(Convert.ToInt32(nscno),"blog", bl);
                // msg.Text = bl.IdCategBlog.ToString();
                drpd_categ_bog.SelectedValue = bl.IDCAT.ToString();
                txt_titre.Value = bl.titre;
                txt_resume.Value = bl.Somaire;
                txt_auteur.Value = bl.presentateur;
                txt_Resumedescript.Value= bl.description;

                drpd_types.SelectedValue = bl.TYPEEVENT.ToString();
                txt_date.Value = bl.DatePub.ToString();
                drpd_status.SelectedValue = bl.status;
                gdvtag1.Visible= true;
               

                objtabl.Chargement_GDV(gdvtag1, Convert.ToInt64(nscno),0);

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