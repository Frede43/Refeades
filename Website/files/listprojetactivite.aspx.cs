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
    public partial class listprojetactivite : System.Web.UI.Page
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

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listprojetactivite"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");



            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                getDataGDV();

            }
        }
        public void getDataGDV()
        {
            obj.Chargement_GDV(gdv, "projet");
            nbr.Text = obj.count("projet", 0, 0).ToString();

        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                obj.Chargement_GDV(gdv, "projet");
            else obj.search(gdv, "projet", 0, 0, txt_srch.Value);

        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                Response.Redirect("~/files/projetactivite.aspx?id=" + index);

            }
            if (e.CommandName == "delete")
            {
                try
                {
                    info = obj.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listprojetactivite.aspx");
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
