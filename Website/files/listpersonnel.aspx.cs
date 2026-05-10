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
    public partial class listpersonnel : System.Web.UI.Page
    {
        Personnel_Class cat = new Personnel_Class();
        IPersonnel obj = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        IRole objrol=new RoleImp();
        Role_Class Role_Class = new Role_Class();

        int info; static int idrole, idpers, n;
        protected void Page_Load(object sender, EventArgs e)
        {
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "listpersonnel"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                getDataGDV();
                parcour();

            }
        }
        public void getDataGDV()
        {
            obj.Chargement_GDV(gdv);
            nbr.Text = obj.count().ToString();

        }
        protected void parcour()
        {//depense
            foreach (GridViewRow row in this.gdv.Rows)
            {
                //if (row. == DataControlRowType.)
                //{
                try
                {
                    Button btedit = (Button)row.FindControl("btnEdit");
                    Button btdel = (Button)row.FindControl("btn_del"); 
                    Label lbdi = (Label)row.FindControl("lb_di");
                    
                    obj.afficherDetails(Convert.ToInt64(lbdi.Text), cat);
                    objrol.afficherDetails(Convert.ToInt32(cat.id_role),Role_Class);

                    if (Role_Class.nom_role == "administrateur du site")
                    {
                        btedit.Visible = false;
                        btdel.Visible = false;
                        // lbldescrit.Text = lbldescrit.Text.Substring(0, 50) + "...";

                    }
                   
                }
                catch (Exception e)
                {
                    //Label lbdoc = (Label)row.FindControl("lb_doc");
                    //lbdoc.Text = "Aucun Document Telechargeable";
                }
                // }
            }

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
                Response.Redirect("~/files/personnel.aspx?id=" + index);

            }
            if (e.CommandName == "delete")
            {
                try
                {
                    info = obj.editUsr(cat, index, 3);
                    //   info = obj.supprimer(Convert.ToInt32(index));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listpersonnel.aspx");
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