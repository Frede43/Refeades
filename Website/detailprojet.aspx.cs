using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Website
{
    public partial class detailprojet : System.Web.UI.Page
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

        ResourceManager rm;
        CultureInfo ci;

        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["name"];
           

            if (!IsPostBack)
            {
                if (nscno != null)
                {
                     initial_msg();
                    PartageReseauxSociaux();
                    //LoadString();
                    parcour();

                }
                else Response.Redirect("~/projets-clotures.aspx");



            }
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
        protected void listv_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                obj.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                obj.editadd(bol, index, "blog");
                Response.Redirect("~/detail.aspx?id=" + index);
            }
        }
       
        void initial_msg()
        {
            //blog
            //  obj.Chargement_GDV(listv, 0, "blog", 5);
            //blog
            //  obj.Chargement_GDV(listblog, 0, "blog", 3);
            //event
            // obj.Chargement_GDV(listevent, 0, "blog", 4);
            objcat.afficherDetails("projet",nscno,-1, cat);
            // obj.Chargement_GDV(listv1, (int)pc.IDCAT, 1);
            txttitle.InnerText = cat.NMCAT;
            //   txttitle1.InnerText = pc.titre;
            txttitle2.InnerText = cat.NMCAT;
            txtresume.InnerHtml = cat.DESCRPITCAT;

            // sectblogdetail.Attributes.Add("style", "background-image(~/file/site/)"+ pc.video);
            //sectblogdetail.Style["background-image"] = "~/file/site/"+pc.video;
           
            sectblogdetail.Style["background-image"] = Page.ResolveUrl("~/files/proje/" + cat.Img);
            img.Src = "~/files/proje/" + cat.Img;
            //obj.Chargement_GDV(listprogrm, 0, "programme", 3);
            ////blog
            obj.Chargement_GDV(listproje, (int)cat.IDCAT, "projet", 1);
            objcat.Chargement_GDV(listprojeencour, "projet", 3);
           objcat.Chargement_GDV(listprojecloture, "projet", 4);

            //objcat.Chargement_GDV(lsitprojetacti, "projet");

        }
        protected void listprogrm_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "viewprogram")
            {
                Response.Redirect("~/detailprogramme.aspx?id=" + index);
            }
        }
        protected void lsitprojetacti_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            string index = e.CommandArgument.ToString();
            if (e.CommandName == "viewprojeacti")
            {
                Response.Redirect("~/detailprojet.aspx?name=" + index);
            }
        }
        protected void parcour()
        {//depense
            //foreach (ListViewDataItem row in this.lsitprojetacti.Items)
            //{
            //    //if (row.ItemType == DataControlRowType.)
            //    //{
            //    try
            //    {
            //        Label lbldescrit = (Label)row.FindControl("lbldescat");
            //        Label lbldescript = (Label)row.FindControl("lbldescript");

            //        if (lbldescrit.Text != "" || lbldescrit.Text != null)
            //        {
            //            lbldescrit.Text = lbldescrit.Text.Substring(0, 50) + "...";

            //        }
            //        else lbldescript.Text = "";
            //    }
            //    catch (Exception e)
            //    {
            //        Label lbldescrit = (Label)row.FindControl("lbldescat");
            //        lbldescrit.Text = "";
            //    }

            //    //// Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
            //    //Thread.CurrentThread.CurrentCulture = new CultureInfo(Session["Lang"].ToString());
            //    //rm = new ResourceManager("Website.App_GlobalResources.Lang", Assembly.GetExecutingAssembly()); //we configure resource manages for mapping with resource files in App_GlobalResources folder.
            //    //ci = Thread.CurrentThread.CurrentCulture;

            //    //lblnmserv.Text = rm.GetString("lblnmserv", ci);//same as//
            //    //lbldescript.Text = rm.GetString("lbldescript", ci);//same as//
            //}

        }

        protected void listblog_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view" || e.CommandName == "view0" || e.CommandName == "view1" || e.CommandName == "view2")
            {
                obj.afficherDetails(index, "blog", blo);
                bol.NombreVues = blo.NombreVues + 1;
                obj.editadd(bol, index, "blog");

                Response.Redirect("~/detail.aspx?id=" + index);
            }
        }

    }
}