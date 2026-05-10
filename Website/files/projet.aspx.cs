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
using LinCom.Imp;

namespace Website.files
{
    public partial class projet : System.Web.UI.Page
    {
        private int info;
        string nscno;
         Categorie_Class prov = new Categorie_Class();
         Categorie_Class pro = new Categorie_Class();
        ICategorie obj = new CategorieImp();
        static int idrole, idpers, n;
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        ICommonCode co = new CommonCode();
        static string ph,doc;
        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id"];
            if (!IsPostBack)
            {
                HttpCookie idperso = Request.Cookies["iduser"];
                HttpCookie role = Request.Cookies["role"];
                HttpCookie usrnm = Request.Cookies["usernm"];
                if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
                {
                    idrole = Convert.ToInt32(role.Value);
                    idpers = Convert.ToInt32(idperso.Value);

                    n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "addprojet"));
                    if (n <= 0) Response.Redirect("~/files/oups.aspx");


                }
                else Response.Redirect("~/loginconnect.aspx");
                initial_msg();
                if (nscno == null)
                {
                    btn_enreg.InnerText = "Enregistrer";
                    // Response.Redirect("~/sima/province.aspx/");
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

        }

        public void adCat()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_upd.FileName));
                        string img = Path.GetFileName(file_upd.FileName);

                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".png" || ext.Extension == ".jpeg" || ext.Extension == ".gif" || ext.Extension == ".jpg" || ext.Extension == ".jfif"|| ext.Extension == ".avif")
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

                    if (file_doc.HasFile)
                    {
                        file_doc.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_doc.FileName));
                        string img = Path.GetFileName(file_doc.FileName);

                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".pdf")
                        {
                            if (file_doc.PostedFile.ContentLength < 104857600)
                            {
                                doc = img;

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Votre Document est volumineux! Il faut qu'il pese 100Mb";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "La Document doit avoir ces extentions : .pdf ";

                        }


                    }
                    else doc = "No Doc";

                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = ph;
                    prov.typedom = "projet";
                    prov.status = drpd_status.SelectedValue;
                    prov.docdom = doc;
                    prov.etat=drpd_etatprojet.SelectedValue;
                    prov.name = co.GenerateSlug(txt_nm.Value);

                    info = obj.addCate(prov);
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listprojet.aspx");

                    }
                    else
                    {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce projet Existe deja";

                    }
                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce projet Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }

        public void upte()
        {
            try
            {
                if (txt_nm.Value == "")
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez tous les champs";
                }
                else
                {
                    if (file_upd.HasFile)
                    {
                        file_upd.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_upd.FileName));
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
                    }else
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno),pro);
                        ph = pro.Img;
                    }

                    if (file_doc.HasFile)
                    {
                        file_doc.SaveAs(Server.MapPath("~/files/proje/") + Path.GetFileName(file_doc.FileName));
                        string img = Path.GetFileName(file_doc.FileName);

                        FileInfo ext = new FileInfo(img);

                        if (ext.Extension == ".pdf")
                        {
                            if (file_doc.PostedFile.ContentLength < 104857600)
                            {
                                doc = img;

                            }
                            else
                            {
                                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Votre Document est volumineux! Il faut qu'il pese 100Mb";

                            }

                        }
                        else
                        {
                            msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Le Document doit avoir ces extentions : .pdf";

                        }


                    }
                    else
                    {
                        obj.afficherDetails(Convert.ToInt32(nscno), pro);
                        doc = pro.docdom;
                    }

                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = ph;

                    prov.NMCAT = txt_nm.Value;
                    prov.DESCRPITCAT = txt_descript.Value;
                    prov.Img = ph;
                    prov.status = drpd_status.SelectedValue;
                    prov.docdom = doc;
                    prov.etat = drpd_etatprojet.SelectedValue;
                    prov.name = co.GenerateSlug(txt_nm.Value);


                    info = obj.Modifier(prov, Convert.ToInt32(nscno));
                    if (info == 1)
                    {
                        Response.Redirect("~/files/listprojet.aspx");

                    }
                    else
                    {
                        Response.Redirect("~/files/listprojet.aspx");
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce projet Existe deja";

                    }
                }

            }
            catch (SqlException e)
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce projet Existe deja";

            }

            //LabelMsg.Text = obj.ajouterProvince(prov).ToString();
        }
        protected void btn_enreg_Click(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCat();

            }
            else
                upte();

        }

        protected void afficher()
        {
            if (nscno != null)
            {
                obj.afficherDetails(Convert.ToInt32(nscno), prov);
                txt_nm.Value = prov.NMCAT;
                txt_descript.Value = prov.DESCRPITCAT;
                drpd_etatprojet.SelectedValue = prov.etat;

            }
        }

        protected void btn_enreg_ServerClick(object sender, EventArgs e)
        {
            if (nscno == null)
            {
                adCat();

            }
            else
                upte();
        }
    }
}