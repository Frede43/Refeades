using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Input;

namespace Website.files
{
    public partial class profile : System.Web.UI.Page
    {
        private int info;
        string nscno, code;
        Personnel_Class pc = new Personnel_Class();
        Personnel_Class pce = new Personnel_Class();
   
        IPersonnel obj = new PersonnelImp();
      
        IRole objr = new RoleImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();


        string cdpswd; static string img;
        static int idrole, idpers,n;
        static string date = DateTime.Now.ToString("dd/MM/yyyy"), usrm;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["IDPERS"];
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                //n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "profile"));
                //if (n <= 0) Response.Redirect("~/file/oups.aspx");


            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                initial_msg();
               
                    afficher();
              
            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
          
        }
        protected void init_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }
       
        protected void upte()
        {
            try
            {
                if (txt_nm.Value == "" || txt_date_naissance.Value == "" 
                   || txt_phone.Value == "" || txt_adresse.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    pc.NMPERS = txt_nm.Value;
                    pc.DTENSC = txt_date_naissance.Value;
                    pc.phone = txt_phone.Value;
                    pc.email = txt_email.Value;
                    pc.NIV_EUDE = txt_service.Value;
                    pc.adresse_complete = txt_adresse.Value;
                
                    if (!photo.HasFile)
                    {
                        obj.afficherDetails(Convert.ToInt64(idpers), pce);
                        img = pce.PHOTO;
                    }
                    else
                    {
                        photo.SaveAs(Server.MapPath("~/files/logo/") + Path.GetFileName(photo.FileName));
                        img = Path.GetFileName(photo.FileName);
                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                        {
                            if (photo.PostedFile.ContentLength < 104857600)
                            {
                                pc.PHOTO = img;
                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir une taille de moins de 100MB";

                            }
                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "L'extention de cette photo ne figure pas les extentions valides";

                        }
                    }

                    pc.PHOTO = img;
                    pc.username = txtusrnm.Value;
                    if (txtpswd.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt64(idpers), pce);
                        usrm = pce.password;
                    }
                    else usrm = txtpswd.Value;

                    pc.password=usrm;

                    info = obj.editP(pc, Convert.ToInt64(idpers), 0);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/profile.aspx");
                        init_msg();
                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cet Personnel Existe deja";

                    }

                }


            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cette Province Existe deja";

            }
        }
        protected void btn_enreg_Click(object sender, EventArgs e)
        {
                upte();

        }

        protected void afficher()
        {
                obj.afficherDetails(Convert.ToInt64(idpers), pc);

                txt_nm.Value = pc.NMPERS;
                txt_date_naissance.Value = pc.DTENSC;
                txt_phone.Value = pc.phone;
                txt_phone.Value = pc.phone;
                txt_email.Value = pc.email;
                txt_adresse.Value = pc.adresse_complete;
                txt_service.Value = pc.NIV_EUDE;
                txtusrnm.Value = pc.username;
            lbnm.InnerText = pc.NMPERS;
            // pc.id_CNM = Convert.ToInt32(drpd_com.SelectedValue);
            //drpd_role.SelectedValue = pc.id_role.ToString();
            //drpd_acces.SelectedValue = pc.ACCESAPP;
            //drpd_depart.SelectedValue = pc.iddepart.ToString();
            //objse.chargerServ(drpd_service, 1, 1);
            //drpd_service.SelectedValue = pc.idserv.ToString();

            imgus.ImageUrl = "~/files/logo/" + pc.PHOTO;
               
        }
     

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
                upte();
        }

    }
}