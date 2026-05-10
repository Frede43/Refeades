using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Imp;

namespace Website
{
    public partial class details : System.Web.UI.Page
    {
        private int info;
        string nscno;
        Blog_Class pc = new Blog_Class();
        Blog_Class blo = new Blog_Class();
        Blog_Class bol = new Blog_Class();
        IBlog obj = new BlogImp();
        Comment_Class com = new Comment_Class();
        IComment objcom = new CommentImp();
        Categorie_Class cat = new Categorie_Class();
        ICategorie objcat = new CategorieImp();
        Tag_Class ta = new Tag_Class();
        ITag objta = new TagImp();
        TagBlog_Class tabl = new TagBlog_Class();
        ITagBlog objtabl = new TagBlogImp();
        ResourceManager rm;
        CultureInfo ci;
        static string slug;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["name"];
         //  slug = Page.RouteData.Values["Slug"] as string;


            if (!IsPostBack)
            {
                if (nscno != null)
                {
                    initial_msg();
                    //LoadString();
                    PartageReseauxSociaux();

                }
                else Response.Redirect("~/news.aspx");



            }
        }
        void commentaire()
        {

            try
            {
                if (txt_nm.Value == "" || txt_comment.Value == "")
                {
                    Response.Write("<script LANGUAGE=JavaScript>alert('Veuillez renseigner votre nom et commentaire.!!!')</script>");

                }
                else
                {

                    com.blog_id = Convert.ToInt64(nscno);
                    com.name = txt_nm.Value;
                    com.comment = txt_comment.Value;
                    com.DatePub = DateTime.Now.ToString("dd/MM/yyyy");
                    com.status = "envoyé";
                    com.etat = "vu";
                    com.MOIS = DateTime.Now.Month.ToString();
                    com.ANNEE = DateTime.Now.Year.ToString();


                    info = objcom.addBlog(com);

                    if (info > 0)
                    {
                        objcom.Chargement_GDV(listcomment, 0, "", Convert.ToInt64(nscno), 0);
                        nbrecomment.InnerText = objcom.count("", Convert.ToInt32(nscno), 0) + " Commentaire(s)";

                        txt_nm.Value = "";
                        txt_comment.Value = "";
                        Response.Write("<script LANGUAGE=JavaScript>alert('Votre commentaire a été bien envoyé')</script>");

                    }
                    else
                    {
                        Response.Write("<script LANGUAGE=JavaScript>alert('Problème Technique.!!!')</script>");

                    }

                }
            }
            catch (Exception e)
            {

            }
        }
        protected void OnPagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
        {
            (listblog.FindControl("DataPager1") as DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
            obj.Chargement_GDV(listblog, 0, "blog", 7);
        }
        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeacti")
            {
                princip.Visible = true;
                second.Visible= false;

                obj.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                obj.editadd(bol, blo.IDEDU, "blog");

                Response.Redirect("~/details.aspx?name=" + index);
            }
        }
       
        void initial_msg()
        {

            //blog
            obj.Chargement_GDV(listv, 0, "blog", 5);
            //blog
            //  obj.Chargement_GDV(listblog, 0, "blog", 3);
            //event
            // obj.Chargement_GDV(listevent, 0, "blog", 4);
            //if (!string.IsNullOrEmpty(slug))
            //{

               obj.afficherDetails(nscno, "blog", pc);
             //   obj.afficherDetails(slug, "blog", pc);
            objcom.Chargement_GDV(listcomment, 0, "", Convert.ToInt64(pc.IDEDU), 0);
            // obj.Chargement_GDV(listv1, (int)pc.IDCAT, 1);
            txttitle.InnerText = pc.titre;
            //   txttitle1.InnerText = pc.titre;
            txttitle2.InnerText = pc.titre;
            img.Src = "~/files/blog/" + pc.video;
            txtresume.InnerHtml = pc.Somaire;
            img1.Src = "~/files/blog/" + pc.photo;
            resumepost.InnerHtml = pc.description;
            txtdate.InnerText = Convert.ToDateTime(pc.DatePub).ToString("dd/MM/yyyy");
            txtauteur.InnerText = pc.presentateur;
            txtvue.InnerText = pc.NombreVues+" vu(s)";
            txtcomment.InnerText = objcom.count("", Convert.ToInt32(pc.IDEDU), 0) + " Commentaire(s)";
            // sectblogdetail.Attributes.Add("style", "background-image(~/file/site/)"+ pc.video);
            //sectblogdetail.Style["background-image"] = "~/file/site/"+pc.video;

            sectblogdetail.Style["background-image"] = Page.ResolveUrl("~/files/blog/" + pc.video);

           
            nbrecomment.InnerText = objcom.count("", Convert.ToInt32(pc.IDEDU), 0) + " Commentaire(s)";

            objcat.Chargement_GDV(listcategorie, "domaine",0);

            objtabl.Chargement_GDV(gdvtag, Convert.ToInt64(pc.IDEDU), 0);

          //  }
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                obj.Chargement_GDV(listv, 0, "blog", 5);
            else obj.searchlist(listv, "blog", 0, 0, txt_srch.Value);
        }

        protected void listevent_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view3" || e.CommandName == "view4" || e.CommandName == "view5" || e.CommandName == "view6")
            {
                obj.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                obj.editadd(bol, index, "blog");

                Response.Redirect("~/details.aspx?id=" + index);
            }
        }

        protected void listblog_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view" || e.CommandName == "view0" || e.CommandName == "view1" || e.CommandName == "view2")
            {
                obj.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                obj.editadd(bol, index, "blog");

                Response.Redirect("~/details.aspx?id=" + index);
            }
        }
        protected void voirtouract_ServerClick(object sender, EventArgs e)
        {
            Response.Redirect("~/news.aspx");
        }
        protected void voirtouractblog_ServerClick(object sender, EventArgs e)
        {
            Response.Redirect("~/newsupcome.aspx");
        }
        protected void bntcomment_Click(object sender, EventArgs e)
        {
            commentaire();
            nbrecomment.InnerText = objcom.count("", Convert.ToInt32(nscno), 0) + " Commentaire(s)";

        }

        void PartageReseauxSociaux()
        {
            string url = Request.Url.AbsoluteUri;
            string title = txttitle2.InnerText;

            shareFacebook.HRef = $"https://www.facebook.com/sharer/sharer.php?u={url}";
            shareTwitter.HRef = $"https://twitter.com/intent/tweet?url={url}&text={title}";
            shareLinkedIn.HRef = $"https://www.linkedin.com/shareArticle?mini=true&url={url}&title={title}";
            shareWhatsApp.HRef = $"https://api.whatsapp.com/send?text= {url}";
            shareEmail.HRef = $"mailto:?subject={title}&body={url}";

        }

        protected void listcategorie_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewcat")
            {
                princip.Visible = false;
                second.Visible = true;

                obj.Chargement_GDV(listblog, index, "blog", 1);

            }
        }
    }
}