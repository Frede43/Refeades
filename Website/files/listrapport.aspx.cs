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
    public partial class listrapport : System.Web.UI.Page
    {
        Blog_Class cat = new Blog_Class();
        IBlog obj = new BlogImp();
        int info;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        static int idrole, idpers, n;
        protected void Page_Load(object sender, EventArgs e)
        {
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listrapport"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");



            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                getDataGDV();
                parcour();

            }
        }
        protected void parcour()
        {//depense
            foreach (GridViewRow row in this.gdv.Rows)
            {
                //if (row. == DataControlRowType.)
                //{
                try
                {
                    Label lbdoc = (Label)row.FindControl("lb_doc");
                    Label lbid = (Label)row.FindControl("lb_id");

                    obj.afficherDetails(Convert.ToInt32(lbid.Text),"rapport",cat);

                    if (cat.Pdf == "" || cat.Pdf == null || cat.Pdf=="No Doc")
                    {
                        lbdoc.ForeColor = System.Drawing.Color.Red;
                        lbdoc.Text = "Aucun Rapport Telechargeable";
                        // lbldescrit.Text = lbldescrit.Text.Substring(0, 50) + "...";

                    }
                    else
                    {
                        lbdoc.ForeColor = System.Drawing.Color.Blue;
                        lbdoc.Text = "Rapport de " + cat.titre;
                    }
                }
                catch (Exception e)
                {
                    Label lbdoc = (Label)row.FindControl("lb_doc");
                    lbdoc.Text = "Aucun Rapport Telechargeable";
                }
                // }
            }

        }


        public void getDataGDV()
        {
            obj.Chargement_GDV(gdv, "rapport");
            nbr.Text = obj.count("rapport", 0, 0).ToString();
            parcour();

        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
            { obj.Chargement_GDV(gdv, "rapport"); parcour(); }
            else { obj.search(gdv, "rapport", 0, 0, txt_srch.Value); parcour(); }

        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                Response.Redirect("~/files/rapport.aspx?id=" + index);

            }
            if (e.CommandName == "delete")
            {
                try
                {
                    info = obj.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listrapport.aspx");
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
    }
}
