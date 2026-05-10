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
    public partial class listmenu : System.Web.UI.Page
    {

        Menu_Class prov = new Menu_Class();
        IMenu obj = new MenuImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        int info; static int idrole, idpers, n;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HttpCookie idperso = Request.Cookies["iduser"];
                HttpCookie role = Request.Cookies["role"];
                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);
                    // lbl_nm.Text = usrnm;
                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listmenu"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");

                }
                else Response.Redirect("~/loginconnect.aspx");
                getDataGDV();

            }
        }
        public void getDataGDV()
        {
            obj.Chargement_GDV(gdv);
            nbr.Text = obj.count().ToString();

        }
        protected void gdv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gdv.PageIndex = e.NewPageIndex;
            obj.Chargement_GDV(gdv);

        }
        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "view")
            {
                Response.Redirect("~/files/menu.aspx?id=" + index);

            }
            if (e.CommandName == "delete")
            {
                try
                {
                    info = obj.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listmenu.aspx");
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
            else obj.search(gdv, txt_srch.Value);
        }
    }
}