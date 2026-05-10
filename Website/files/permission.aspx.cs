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
using System.Windows.Input;

namespace Website.files
{
    public partial class permission : System.Web.UI.Page
    {
        Permission_Class per = new Permission_Class();
        Permission_Class pe = new Permission_Class();
        IPermission obj = new PermissionImp();
        IMenu objm = new MenuImp();
        Menu_Class me = new Menu_Class();
        IRole objr = new RoleImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        int info; static int idrole, idpers, idmenu;
        static int rol, n;
        static string nme;
        string nm, usrnm;
        protected void Page_Load(object sender, EventArgs e)
        {
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                //n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addpermission"));
                //if (n <= 0) Response.Redirect("~/files/oups.aspx");


            }
            else Response.Redirect("~/loginconnect.aspx");
            if (!IsPostBack)
            {
                getDataGDV();
               initial_msg();
            }
        }

        protected void ckrole_CheckedChanged(object sender, EventArgs e)
        {

            if (ckrole.Checked == true)
            {
                btnrole.Enabled = true;
                foreach (GridViewRow row in this.gdv.Rows)
                {
                    if (row.RowType == DataControlRowType.DataRow)
                    {
                        //if (row.Cells[5].Text == "cloturé" && row.Cells[6].Text == "totalité")
                        //{chek
                        CheckBox chkb = (CheckBox)row.FindControl("chek");
                        chkb.Checked = true;



                        //  }

                    }
                }
            }
        }
        void octroitousdroit()
        {
            try
            {
                if (ckrole.Checked == true)
                {
                    btnrole.Enabled = true;
                    if (drpd_role.SelectedValue == "-1")
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Selectionner le Role";

                    }
                    else
                    {
                        foreach (GridViewRow row in this.gdv.Rows)
                        {
                            if (row.RowType == DataControlRowType.DataRow)
                            {
                                // long index = Convert.ToInt32(e.CommandArgument);
                                // GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                                //   Label paperid = (Label)grdexam.Rows[index].FindControl("Label1");
                                //CheckBox cbox = (CheckBox)row.Cells[3].Controls[0];
                                //CheckBox cbox = (CheckBox)item.FindControl("IsProcessed");
                                Label nm = (Label)row.FindControl("lb_nm");
                                CheckBox chkb = (CheckBox)row.FindControl("chek");
                                objm.afficherDetails(nm.Text, me);
                                idmenu = Convert.ToInt32(me.Code_Menu);
                                obj.afficherDetails(Convert.ToInt32(drpd_role.SelectedValue), Convert.ToInt32(me.Code_Menu), per);
                                if (per.Code_Menu > 0)
                                {//cette ligne existe donc il faut mettre a jour
                                    if (chkb.Checked == true)
                                        pe.Access = "ON";
                                    else pe.Access = "OFF";

                                    info = obj.edit(Convert.ToInt32(drpd_role.SelectedValue), Convert.ToInt32(me.Code_Menu), pe);
                                    if (info == 1)
                                    {
                                        msg_succes.Visible = true; msg_error.Visible = false; msg_succes.Text = "Le droit a été bien attribué";

                                    }
                                    else
                                    {
                                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Il a deja ce droit";

                                    }
                                }
                                else
                                {//cette n'existe pas donc il faut ajouter
                                    pe.id_role = Convert.ToInt32(drpd_role.SelectedValue);
                                    pe.Code_Menu = Convert.ToInt64(idmenu);
                                    if (chkb.Checked == true)
                                        pe.Access = "ON";
                                    else pe.Access = "OFF";

                                    info = obj.add(pe);
                                    if (info == 1)
                                    {
                                        msg_succes.Visible = true; msg_error.Visible = false; msg_succes.Text = "Le droit a été bien attribué";

                                    }
                                    else
                                    {
                                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Il a deja ce droit";

                                    }

                                }

                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Probleme Technique";

            }
        }

        protected void btnrole_Click(object sender, EventArgs e)
        {
            octroitousdroit();
        }

        public void getDataGDV()
        {
            objm.Chargement_GDV(gdv);
           // nbr.Text = obj.count().ToString();
            objr.chargerRolePerm(drpd_role);

        }


        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }

        protected void gdv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "view")
                {
                    if (drpd_role.SelectedValue == "-1")
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Selectionner le Role";

                    }
                    else
                    {
                        // long index = Convert.ToInt32(e.CommandArgument);
                        GridViewRow row = (GridViewRow)(((Control)e.CommandSource).NamingContainer);
                        //   Label paperid = (Label)grdexam.Rows[index].FindControl("Label1");
                        //CheckBox cbox = (CheckBox)row.Cells[3].Controls[0];
                        //CheckBox cbox = (CheckBox)item.FindControl("IsProcessed");
                        Label nm = (Label)row.FindControl("lb_nm");
                        CheckBox chkb = (CheckBox)row.FindControl("chek");
                        objm.afficherDetails(nm.Text, me);
                        idmenu = Convert.ToInt32(me.Code_Menu);
                        obj.afficherDetails(Convert.ToInt32(drpd_role.SelectedValue), Convert.ToInt32(me.Code_Menu), per);
                        if (per.Code_Menu > 0)
                        {//cette ligne existe donc il faut mettre a jour
                            if (chkb.Checked == true)
                                pe.Access = "ON";
                            else pe.Access = "OFF";

                            info = obj.edit(Convert.ToInt32(drpd_role.SelectedValue), Convert.ToInt32(me.Code_Menu), pe);
                            if (info == 1)
                            {
                                msg_succes.Visible = true; msg_error.Visible = false; msg_succes.Text = "Le droit a été bien attribué";

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Il a deja ce droit";

                            }
                        }
                        else
                        {//cette n'existe pas donc il faut ajouter
                            pe.id_role = Convert.ToInt32(drpd_role.SelectedValue);
                            pe.Code_Menu = Convert.ToInt64(idmenu);
                            if (chkb.Checked == true)
                                pe.Access = "ON";
                            else pe.Access = "OFF";

                            info = obj.add(pe);
                            if (info == 1)
                            {
                                msg_succes.Visible = true; msg_error.Visible = false; msg_succes.Text = "Le droit a été bien attribué";

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Il a deja ce droit";

                            }

                        }


                    }

                }
            }
            catch (Exception ex)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Probleme Technique";

            }
        }
        protected void btn_srch_Click(object sender, EventArgs e)
        {
            if (txt_srch.Value == "")
                getDataGDV();
            else objm.search(gdv, txt_srch.Value);
        }

    }
}