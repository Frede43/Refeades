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
    public partial class viewcomment : System.Web.UI.Page
    {
        Blog_Class blo = new Blog_Class();
        IBlog objblo = new BlogImp();
        Comment_Class com =new Comment_Class();
        IComment objcom=new CommentImp();
        int info;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        string nscno;
        static int idrole, idpers, n;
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

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listnews"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");



            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                getDataGDV();
                parcour();
                if (nscno== null) Response.Redirect("~/files/listcomment.aspx");
               
            }

        }
        protected void parcour()
        {//depense
            foreach (GridViewRow row in this.gdv.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    Button btnEdit = (Button)row.FindControl("btnEdit");
                    Button btnRetabli = (Button)row.FindControl("btnRetabli");
                    Label lb_stus = (Label)row.FindControl("lb_stus");

                    if (lb_stus.Text == "annulé")
                    {
                        btnEdit.Visible = false;
                        btnRetabli.Visible = true;

                    }
                    else
                    {
                        btnEdit.Visible = true;
                        btnRetabli.Visible = false;

                    }
                }
            }

        }
        public void getDataGDV()
        {
            objcom.Chargement_GDV(gdv, "", Convert.ToInt64(nscno), 0);
            nbr.Text = objcom.count("blog", Convert.ToInt32(nscno), 0).ToString();
            parcour();
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
            {
                objcom.Chargement_GDV(gdv, "", Convert.ToInt64(nscno), 0);
                parcour();
            }
            else
            {
                objcom.search(gdv, "", Convert.ToInt32(nscno), 0, txt_srch.Value);
                parcour();
            }


        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                com.status = "annulé";
             info=   objcom.editadd(com,Convert.ToInt64(index),"",0);

                if (info > 0)
                {
                    objcom.Chargement_GDV(gdv, "", Convert.ToInt64(nscno), 0);
                    parcour();
                }
             
            }
            if (e.CommandName == "retabli")
            {
                try
                {
                    com.status = "envoyé";
                    info = objcom.editadd(com, Convert.ToInt64(index), "", 0);

                    if (info > 0)
                    {
                        objcom.Chargement_GDV(gdv, "", Convert.ToInt64(nscno), 0);
                        parcour();
                    }

                }
                catch (SqlException ex)
                {
                    // msg.Text = "Cette Province existe deja";
                }
            }
        }
    }
}
