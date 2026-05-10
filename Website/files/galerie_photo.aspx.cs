using Website.Class;
using Website.Imp;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Web;

namespace Website.files
{
    public partial class galerie_photo : System.Web.UI.Page
    {
        private int info;
        string nscno; static string ph;
        ServiceSite_Class pc = new ServiceSite_Class();
        ServiceSite_Class pce = new ServiceSite_Class();

        IServiceSite obj = new ServiceSiteImp();
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objpers = new PersonnelImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();

        static int idrole, idperson, percent, nbrejour, nbrejouractu, n; static long idpers;

        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (!IsPostBack)
            {
                initial_msg();

                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idperson = Convert.ToInt32(idperso.Value);
                    objpers.afficherDetails("principal", pers, 2);
                    idpers = pers.IDPERS;

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addgalerie"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");


                }
                else Response.Redirect("~/loginconnect.aspx");

                if (nscno == null)
                {
                    bntenreg.InnerText = "Enregistrer";
                    // Response.Redirect("~/sima/province.aspx/");

                }
                else

                {
                    bntenreg.InnerText = "Modifier";
                    afficher();
                }

            }
        }

        private void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), pc);
                txt_nm.Value = pc.NMSERV;
                txt_descript.Value = pc.DESCRIPTION;
                drpd_status.SelectedValue = pc.STATUS;
            }
        }

        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;
        }
        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                addserv();

            }
            else
                upte();
        }

        private void upte()
        {
            try
            {
                if (file_upd.HasFile)
                {
                    file_upd.SaveAs(Server.MapPath("~/files/galrie/") + Path.GetFileName(file_upd.FileName));
                    string img = Path.GetFileName(file_upd.FileName);

                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".png" || ext.Extension == ".jpeg" || ext.Extension == ".gif" || ext.Extension == ".jpg" || ext.Extension == ".jfif")
                    {
                        if (file_upd.PostedFile.ContentLength < 104857600)
                        {
                            ph = img;

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Votre Photo est volumineuse! Il faut qu'elle pese 100Mb";

                        }

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir ces extentions : .png, .jfif, .jpg, .gif, .jpeg ";

                    }


                }
                else
                {
                    obj.afficherDetails(Convert.ToInt32(nscno),pce);
                    ph = pce.PHOTO;
                }

                    pc.NMSERV = txt_nm.Value;
                pc.DESCRIPTION = txt_descript.Value;
                pc.STATUS = drpd_status.SelectedValue;
                pc.PHOTO = ph;
                info = obj.edit(pc, Convert.ToInt32(nscno));
                if (info == 1)
                {
                    Response.Redirect("~/files/listgalerie.aspx");
                }
                else
                {
                    Response.Redirect("~/files/listgalerie.aspx");

                }


            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Service Existe deja";

            }
        }

        private void addserv()
        {
            try
            {
                if (txt_nm.Value == "" || txt_descript.Value == "-1")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/galrie/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);

                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".png" || ext.Extension == ".jpeg" || ext.Extension == ".gif" || ext.Extension == ".jpg" || ext.Extension == ".jfif")
                        {
                            if (file_upd.PostedFile.ContentLength < 104857600)
                            {
                                ph = img;

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Votre Photo est volumineuse! Il faut qu'elle pese 100Mb";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La photo doit avoir ces extentions : .png, .jfif, .jpg, .gif, .jpeg ";

                        }


                    }
                    else ph = "No Image";

                    pc.NMSERV = txt_nm.Value;
                    pc.DESCRIPTION = txt_descript.Value;
                    pc.STATUS = drpd_status.SelectedValue;
                    pc.PHOTO = ph;
                    pc.TYPESERVICE = "galerie";
                    info = obj.addServ(pc);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listgalerie.aspx");
                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce service existe deja";
                    }
                }
            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce service existe deja";
            }
        }



        protected void initial_ServerClick(object sender, EventArgs e)
        {
            txt_nm.Value = "";
            txt_descript.Value = "";
        }
    }
}