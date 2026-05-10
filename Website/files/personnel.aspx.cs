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
    public partial class personnel : System.Web.UI.Page
    {

        private int info;
        static string nscno, code;
        Personnel_Class pc = new Personnel_Class();
        Personnel_Class pce = new Personnel_Class();
        IPersonnel obj = new PersonnelImp();
       
        IRole objr = new RoleImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        Role_Class prov = new Role_Class();
        IRole objrl = new RoleImp();
        string cdpswd; static string img;
        static int idrole, idpers, n;
        static string date = DateTime.Now.ToString("dd/MM/yyyy"),usr,pwd;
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

                //n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addpersonnel"));
                //if (n <= 0) Response.Redirect("~/files/oups.aspx");

            }
            else Response.Redirect("~/loginconnect.aspx");


            if (!IsPostBack)
            {
               
                initial_msg();
                persnl.Visible = true;
                if (nscno == null)
                {
                    btn_enreg.InnerText = "Enregistrer";

                }
                else

                {
                    btn_enreg.InnerText = "Modifier";
                    afficher();
                }

            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
          
            objr.chargerRole(drpd_role);

        }
        protected void init_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }
        string getnum(string nm)
        {
            return nm.Substring(0, 3) + "@bd" + (obj.count() + 1);

        }

        string getpswd()
        {
            return cdpswd = "!rcf#" + (obj.count() + 1) + "" + DateTime.Now.Year;
        }

        protected void linkrole_Click(object sender, EventArgs e)
        {
            persnl.Visible = false;
            rlo.Visible = true;
        }

        protected void retour_ServerClick(object sender, EventArgs e)
        {
            persnl.Visible = true;
            rlo.Visible = false;
        }

        protected void adPers()
        {
            //try
            //{
            if (txt_nm.Value == "" || txt_phone.Value == ""  ||  txt_adresse.Value == "" || txt_email.Value == "" || txt_service.Value=="")
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs ayant le signe astrix";
            }
            else
            {
            
                pc.DTENSC = txt_date_naissance.Value;
                pc.NMPERS = txt_nm.Value;
                pc.CNI = "";
                pc.phone = txt_phone.Value;
                pc.MATRIPERS = drpd_rang.SelectedValue;
                pc.email = txt_email.Value;
                pc.adresse_complete = txt_adresse.Value;

                if (txtusrnm.Value == "")
                    usr = getnum(txt_nm.Value);
                else usr=txtusrnm.Value;

                if (txtpswd.Value == "")
                    pwd = getpswd();
                else pwd = txtpswd.Value;

                pc.username = usr;
                pc.password = pwd;
                pc.ADD_by = 1;
                pc.DATEENREG = date;
                pc.etat = "false";
                pc.ACCES = Convert.ToInt32(drpd_acces.SelectedValue);
                pc.Statusconnect = "non connecté";
                pc.statuapp = drpd_status.SelectedValue;
                pc.id_role = Convert.ToInt32(drpd_role.SelectedValue);
                pc.NIV_EUDE=txt_service.Value;
                pc.QUOTE=txt_quote.Value;

                if (!photo.HasFile)
                {
                    img = "No Image";
                }
                else
                {
                    img = Path.GetFileName(photo.FileName);
                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg")
                    {
                        if (photo.PostedFile.ContentLength < 104857600)
                        {
                            photo.SaveAs(Server.MapPath("~/files/logo/") + Path.GetFileName(photo.FileName));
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
                info = obj.addPers(pc);
                if (info == 1)
                {
                    Response.Redirect("~/files/listpersonnel.aspx");

                }
                else
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cet Personnel Existe deja";
                }

            }
            //   }
            //}
            //catch (SqlException e)
            //{
            //    div_msg_succes.Visible = false; div_msg_error.Visible = true; msg_error.Text = "Cette Agence Existe deja";

            //}

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        protected void btn_enregrole_ServerClick(object sender, EventArgs e)
        {
            adPrv();
        }

        protected void upte()
        {
            try
            {
                if (txt_nm.Value == "" || txt_phone.Value == "" || txt_adresse.Value == "" || txt_email.Value == "" || txt_service.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs ayant le signe astrix";
                }
                else
                {
               
                    pc.DTENSC = txt_date_naissance.Value;
                    pc.NMPERS = txt_nm.Value;
                    pc.CNI = "";
                    pc.phone = txt_phone.Value;
                    pc.MATRIPERS = drpd_rang.SelectedValue;
                    pc.email = txt_email.Value;
                    pc.adresse_complete = txt_adresse.Value;

                    if (txtusrnm.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt64(nscno), pce);
                        usr = pce.username;
                    }
                    else usr = txtusrnm.Value;

                    if (txtpswd.Value == "")
                    {
                        obj.afficherDetails(Convert.ToInt64(nscno),pce);
                        pwd = pce.password;
                    }
                    else pwd = txtpswd.Value;

                    pc.statuapp = drpd_status.SelectedValue;
                    pc.username = usr;
                    pc.password = pwd; ;
                    pc.ADD_by = 1;
                    pc.DATEENREG = date;
                    pc.etat = "false";
                    pc.ACCES = Convert.ToInt32(drpd_acces.SelectedValue);
                    pc.id_role = Convert.ToInt32(drpd_role.SelectedValue);
                    pc.NIV_EUDE = txt_service.Value;
                    pc.QUOTE=txt_quote.Value;


                    if (!photo.HasFile)
                    {
                        obj.afficherDetails(Convert.ToInt64(nscno),pce);
                        img = pce.PHOTO;
                    }
                    else
                    {
                        img = Path.GetFileName(photo.FileName);
                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension == ".gif" || ext.Extension == ".bmp")
                        {
                            if (photo.PostedFile.ContentLength < 104857600)
                            {
                                photo.SaveAs(Server.MapPath("~/files/logo/") + Path.GetFileName(photo.FileName));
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
                    info = obj.editP(pc, Convert.ToInt64(nscno), 0);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listpersonnel.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cet Personnel Existe deja";
                    }

                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Personnel Existe deja";

            }
        }

        protected void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt64(nscno), pc);

                txt_nm.Value = pc.NMPERS;
                txt_date_naissance.Value = pc.DTENSC;
                drpd_rang.SelectedValue= pc.MATRIPERS;
                txt_service.Value = pc.NIV_EUDE;
                txt_phone.Value = pc.phone;
                txt_phone.Value = pc.phone;
                txt_email.Value = pc.email;
                txt_adresse.Value = pc.adresse_complete;
                drpd_acces.SelectedValue = pc.ACCES.ToString();
                drpd_rang.SelectedValue = pc.MATRIPERS;
                drpd_role.SelectedValue = pc.id_role.ToString();
                txtusrnm.Value = pc.username;
                txtpswd.Value = pc.password;
                txt_quote.Value = pc.QUOTE;

            }
        }
        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adPers();

            }
            else
                upte();
        }

        public void adPrv()
        {
            try
            {
                if (txt_nmrole.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    prov.nom_role = txt_nmrole.Value.ToLower();
                    info = objrl.add(prov);
                    if (info == 1)
                    {
                        objr.chargerRole(drpd_role);

                        persnl.Visible = true;
                        rlo.Visible = false;
                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Role Existe deja";

                    }


                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce role Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }


    }
}