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
    public partial class listtypeactivite : System.Web.UI.Page
    {
        ServiceSite_Class cat = new ServiceSite_Class();
        IServiceSite obj = new ServiceSiteImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        int info;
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

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listtypeactivite"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");
            if (!IsPostBack)
            {
                getDataGDV();

            }
        }

        private void getDataGDV()
        {
            obj.Chargement_GDV(gdv, "activite");
            nbr.Text = obj.count("activite").ToString();
        }

        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                Response.Redirect("~/files/typeactivite.aspx?id=" + index);

            }
            if (e.CommandName == "delete")
            {
                try
                {
                    info = obj.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listtypeactivite.aspx");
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

        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                getDataGDV();
            else obj.search(gdv, "activite", txt_srch.Value);
        }
    }
}