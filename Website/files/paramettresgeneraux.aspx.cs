using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace Website.files
{
    public partial class paramettresgeneraux : System.Web.UI.Page
    {
        ParamettreSite_Class bl = new ParamettreSite_Class();
        ParamettreSite_Class pr = new ParamettreSite_Class();
        IParamettreSite obj = new ParamettreSiteImp();
        IPermission objperm = new PermissionImp();
        Permission_Class perm = new Permission_Class();
        CompanySetting_Class blco = new CompanySetting_Class();
        CompanySetting_Class prco = new CompanySetting_Class();
        ICompanySetting objco = new CompanysettingImp();

        int info;
        static int id,idco, idpers, idrole, n;
        string nscno;
        static string home, home_1, home1, home1_1, home2, home2_2, home3, home3_3,quest,quest1,quest2,quest3, about,temoin,raport,progm,contc ,vido, service, equipe, blog, publicite, con_text, inter_vention, vi_sion, ci_ble,audhym,pdfhym;

      

        protected void Page_Load(object sender, EventArgs e)
        {
            nscno = Request.QueryString["id_siteSetting"];
            HttpCookie idperso = Request.Cookies["iduser"];
            HttpCookie role = Request.Cookies["role"];
            HttpCookie usrnm = Request.Cookies["usernm"];
            if (Request.Cookies["iduser"] != null && Request.Cookies["role"] != null && Request.Cookies["usernm"] != null)
            {
                idrole = Convert.ToInt32(role.Value);
                idpers = Convert.ToInt32(idperso.Value);

                n = Convert.ToInt32(objperm.count(Convert.ToInt32(idrole), "paramettresgeneraux"));
                if (n <= 0) Response.Redirect("~/files/oups.aspx");


            }
            else Response.Redirect("~/loginconnect.aspx");

            if (!IsPostBack)
            {
                id = obj.ID();
                idco = objco.ID();
                edit(); editcompany();
                intial_msg();
            }
        }
        void intial_msg()
        {
            msg_succes.Visible = false; msg_error.Visible = false;

        }
        protected void edit()
        {

            obj.afficherDetails(pr);

           
            img_home.ImageUrl = "~/files/site/" + pr.photo_home;
            img_home_1.ImageUrl = "~/files/site/" + pr.photo_home1;

            txt_home.Value = pr.mes_home;
            txt_home_1.Value = pr.mes_home1;
            txt_home_2.Value = pr.mes_home2;

            img_home1.ImageUrl = "~/files/site/" + pr.photo_home2;
            img_home1_1.ImageUrl = "~/files/site/" + pr.photo_home3;
            txt_home1.Value=pr.mes_titr;
            txt_home1_1.Value=pr.mes_titr1;
            txt_home1_2.Value=pr.mes_titr2;

            img_home2.ImageUrl = "~/files/site/" + pr.photo_home4;
            img_home2_1.ImageUrl = "~/files/site/" + pr.photo_home5;
            txt_home2.Value=pr.mes_titre;
            txt_home2_1.Value=pr.mes_titre1 ;
            txt_home2_2.Value=pr.mes_titre2 ;

            img_home3.ImageUrl = "~/files/site/" + pr.photo_home6;
            img_home3_1.ImageUrl = "~/files/site/" + pr.photo_home7;
            txt_home3.Value=pr.mes_titl ;
            txt_home3_1.Value=pr.mes_titl1;
            txt_home3_2.Value=pr.mes_titl2;

           

            img_about.ImageUrl = "~/files/site/" + pr.photo_about;

           // img_temoignage.ImageUrl = "~/file/testmony/" + pr.photo_temoignage;

            img_rapport.ImageUrl = "~/files/report/" + pr.photo_rapport;
            //img_programme.ImageUrl = "~/files/program/" + pr.photo_rapport;
            img_blog.ImageUrl = "~/files/blog/" + pr.photo_blog;
            img_contact.ImageUrl = "~/files/site/" + pr.photo_contact;
            img_equipe.ImageUrl = "~/files/logo/" + pr.photo_equipe;
            img_publicite.ImageUrl = "~/files/pub/" + pr.photo_publicite;

            //phtoto pour about
            img_context.ImageUrl = "~/files/site/"+pr.about_contexte_photo;
            img_intervention.ImageUrl = "~/files/site/" + pr.about_intervention_photo;
            img_vision.ImageUrl = "~/files/site/" + pr.about_vision_photo;
            //img_cible.ImageUrl = "~/file/site/" + pr.about_cible_photo;

            txt_contexte.Value = pr.about_contexte;
            txt_intervention.Value = pr.about_intervention;
            txt_vision.Value = pr.about_vision;
//txt_cible.Value = pr.about_cible;
            txt_pub.Value = pr.mot_publicite;

           txttitrehymnenational.Value= pr.Titrerep;
            txthymnenational.Value=pr.rep ;

            // chiffre
            //txtmemb.Value = pr.chiffre_membre;
            //txtpersimpact.Value = pr.chiffre_persimpacte;
            //txtanneexp.Value = pr.chiffre_anneexperience;

            // txt_pieds_sys.Value = pr.Footer_text;



            //publicite
            videopresentation.Src= "~/files/videos/" + pr.video_presentation;

        }

        protected void editcompany()
        {

            objco.afficherDetails(prco);

            txtnm.Value = prco.system_name;
            txtemail.Value = prco.email_system;
            txtpswd.Value = prco.password;
            txtadress.Value = prco.adresse;
            txttel.Value = prco.tel;
            txtcoordonne.Value = prco.titre_system;
            txtfacebook.Value = prco.Idfcbk;
            txtwhsp.Value = prco.Idwhtsp;
            txtistagrm.Value = prco.IdStragram;
            txttwitter.Value = prco.Idtwitter;
            txtyoutube.Value = prco.Idyoutube;
            txtlinkedin.Value = prco.IdLinkedIn;

            logo.ImageUrl = "~/files/logo/" + prco.logo;
           
            //txtfax.Value = prco.fax;
           // txtrc.Value = prco.RC;
           // txtnif.Value = prco.NIF;
            txtWebSite.Value = prco.siteweb;
            txtbp.Value = prco.bp;

           
            // pr.logo = tp.logo;
            // txt_pieds_sys.Value = pr.Footer_text;

        }
       
        void updtePara()
        {
            //try
            //{

            if (fileimg_home.HasFile)
            {
                fileimg_home.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home.FileName));
                string img = Path.GetFileName(fileimg_home.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home.PostedFile.ContentLength < 104857600)
                    {
                        home = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home = pr.photo_home;
            }
            if (fileimg_home_1.HasFile)
            {
                fileimg_home_1.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home_1.FileName));
                string img = Path.GetFileName(fileimg_home_1.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home_1.PostedFile.ContentLength < 104857600)
                    {
                        home_1 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home_1 = pr.photo_home1;
            }


            if (fileimg_home1.HasFile)
            {
                fileimg_home1.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home1.FileName));
                string img = Path.GetFileName(fileimg_home1.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home1.PostedFile.ContentLength < 104857600)
                    {
                        home1 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home1 = pr.photo_home2;
            
            }

            if (fileimg_home1_1.HasFile)
            {
                fileimg_home1_1.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home1_1.FileName));
                string img = Path.GetFileName(fileimg_home1_1.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home1_1.PostedFile.ContentLength < 104857600)
                    {
                        home1_1 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home1_1 = pr.photo_home3;
            }

            if (fileimg_home2.HasFile)
            {
                fileimg_home2.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home2.FileName));
                string img = Path.GetFileName(fileimg_home2.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home2.PostedFile.ContentLength < 104857600)
                    {
                        home2 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home2 = pr.photo_home4;
            }
           
            if (fileimg_home2_2.HasFile)
            {
                fileimg_home2_2.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home2_2.FileName));
                string img = Path.GetFileName(fileimg_home2_2.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home2_2.PostedFile.ContentLength < 104857600)
                    {
                        home2_2 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home2_2 = pr.photo_home5;
            }

            if (fileimg_home3.HasFile)
            {
                fileimg_home3.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home3.FileName));
                string img = Path.GetFileName(fileimg_home3.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home3.PostedFile.ContentLength < 104857600)
                    {
                        home3 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home3 = pr.photo_home6;
            }
            if (fileimg_home3_3.HasFile)
            {
                fileimg_home3_3.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_home3_3.FileName));
                string img = Path.GetFileName(fileimg_home3_3.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_home3_3.PostedFile.ContentLength < 104857600)
                    {
                        home3_3 = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                home3_3 = pr.photo_home7;
            }

            if (fileimg_about.HasFile)
            {
                fileimg_about.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_about.FileName));
                string img = Path.GetFileName(fileimg_about.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_about.PostedFile.ContentLength < 104857600)
                    {
                        about = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                about = pr.photo_about;
            }


            if (fileimg_rapport.HasFile)
            {
                fileimg_rapport.SaveAs(Server.MapPath("~/files/report/") + Path.GetFileName(fileimg_rapport.FileName));
                string img = Path.GetFileName(fileimg_rapport.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_rapport.PostedFile.ContentLength < 104857600)
                    {
                        raport = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                raport = pr.photo_rapport;
            }

         
            if (fileimg_blog.HasFile)
            {
                fileimg_blog.SaveAs(Server.MapPath("~/files/blog/") + Path.GetFileName(fileimg_blog.FileName));
                string img = Path.GetFileName(fileimg_blog.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_blog.PostedFile.ContentLength < 104857600)
                    {
                        blog = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                blog = pr.photo_blog;
            }

            if (fileimg_equipe.HasFile)
            {
                fileimg_equipe.SaveAs(Server.MapPath("~/files/logo/") + Path.GetFileName(fileimg_equipe.FileName));
                string img = Path.GetFileName(fileimg_equipe.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_equipe.PostedFile.ContentLength < 104857600)
                    {
                        equipe = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                equipe = pr.photo_equipe;
            }

          
            if (fileimg_contact.HasFile)
            {
                fileimg_contact.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileimg_contact.FileName));
                string img = Path.GetFileName(fileimg_contact.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_contact.PostedFile.ContentLength < 104857600)
                    {
                        contc = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                contc = pr.photo_contact;
            }
            if (fileimg_publicite.HasFile)
            {
                fileimg_publicite.SaveAs(Server.MapPath("~/files/pub/") + Path.GetFileName(fileimg_publicite.FileName));
                string img = Path.GetFileName(fileimg_publicite.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                {
                    if (fileimg_publicite.PostedFile.ContentLength < 104857600)
                    {
                        publicite = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                publicite = pr.photo_publicite;
            }

            if (filevideo.HasFile)
            {
                filevideo.SaveAs(Server.MapPath("~/files/videos/") + Path.GetFileName(filevideo.FileName));
                string img = Path.GetFileName(filevideo.FileName);
                FileInfo ext = new FileInfo(img);

                if (ext.Extension == ".mp4")
                {
                    if (filevideo.PostedFile.ContentLength < 104857600)
                    {
                        vido = img;
                    }
                }
            }
            else
            {
                obj.afficherDetails(pr);
                vido = pr.video_presentation;
            }
            bl.photo_home = home;
            bl.photo_home1 = home_1;
            bl.photo_home2 = home1;

            bl.photo_home3 = home1_1;
            bl.photo_home4 = home2;
            bl.photo_home5 = home2_2;
            bl.photo_home6 = home3;
            bl.photo_home7 = home3_3;
           
            bl.mes_home = txt_home.Value;
            bl.mes_home1 = txt_home_1.Value;
            bl.mes_home2 = txt_home_2.Value;

            bl.mes_titr = txt_home1.Value;
            bl.mes_titr1 = txt_home1_1.Value;
            bl.mes_titr2 = txt_home1_2.Value;

            bl.mes_titre = txt_home2.Value;
            bl.mes_titre1 = txt_home2_1.Value;
            bl.mes_titre2 = txt_home2_2.Value;

            bl.mes_titl = txt_home3.Value;
            bl.mes_titl1 = txt_home3_1.Value;
            bl.mes_titl2 = txt_home3_2.Value;
           


            bl.photo_about = about;
            bl.photo_temoignage = temoin;
            bl.photo_rapport = raport;
            bl.photo_programme = progm;
            bl.photo_blog = blog;
            bl.photo_contact = contc;
            bl.photo_equipe = equipe;
            bl.photo_publicite = publicite;
            bl.mot_publicite = txt_pub.Value;
            bl.video_presentation = vido;

            info = obj.edit(bl, id, "para");
            if (info == 1)
            {
                Response.Redirect("~/files/paramettresgeneraux.aspx");
                msg_succes.Visible = true; msg_error.Visible = false;
            }
            else
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Paramettre Existe deja";

            }

            //}
            //catch (Exception e)
            //{
            //    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Echec";

            //}

        }
        void updteParaco()
        {
            //try
            //{
            if (txtnm.Value == "" || txtemail.Value == "" || txtadress.Value == "" || txttel.Value == "")
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Assurez vous que vous avez renseigné les champs avec etoil rouge (*)";

            }
            else
            {
                if (filelogo.HasFile)
                {
                    string img1 = Path.GetFileName(filelogo.FileName);
                    FileInfo extlogo = new FileInfo(img1);

                    if (extlogo.Extension == ".ico" || extlogo.Extension == ".png" || extlogo.Extension == ".jpg" || extlogo.Extension == ".jpeg")
                    {
                        if (filelogo.PostedFile.ContentLength < 104857600)
                        {
                            blco.logo = img1;
                            filelogo.SaveAs(Server.MapPath("~/files/logo/") + Path.GetFileName(filelogo.FileName));
                        }
                    }

                }
                else
                {
                    objco.afficherDetails(prco);

                    blco.logo = prco.logo;
                }

                blco.system_name = txtnm.Value;
                blco.RC = "";
                blco.NIF = "";
                blco.bp = txtbp.Value;

                if (txtemail.Value.Contains("@"))
                    blco.email_system = txtemail.Value;
                else
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Verifier votre email";
                }
                if (txtpswd.Value == "")
                {
                    objco.afficherDetails(prco);
                    blco.password = prco.password;
                }
                else blco.password = txtpswd.Value;

               
                blco.adresse = txtadress.Value;
                blco.tel = txttel.Value;
                blco.titre_system = txtcoordonne.Value;
                blco.fax = "";
                blco.Idfcbk = txtfacebook.Value;
                blco.Idwhtsp = txtwhsp.Value;
                blco.IdStragram = txtistagrm.Value;
                blco.Idtwitter = txttwitter.Value;
                blco.Idyoutube = txtyoutube.Value;
                blco.siteweb = txtWebSite.Value;

                info = objco.edit(blco, idco, "para");
                if (info == 1)
                {
                    Response.Redirect("~/files/paramettresgeneraux.aspx");
                    msg_succes.Visible = true; msg_error.Visible = false;
                }
                else
                {
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Ce Paramettre Existe deja";

                }
            }

            //}
            //catch (Exception e)
            //{
            //    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Echec";

            //}

        }

        void updteReseauSociau()
        {
            //try
            //{
                if (filecontext.HasFile)
                {
                    filecontext.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(filecontext.FileName));
                    string img = Path.GetFileName(filecontext.FileName);
                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                    {
                        if (filecontext.PostedFile.ContentLength < 104857600)
                        {
                            con_text = img;
                        }
                    }
                }
                else
                {
                    obj.afficherDetails(pr);
                    con_text = pr.about_contexte_photo;
                }

                if (fileintervention.HasFile)
                {
                    fileintervention.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(fileintervention.FileName));
                    string img = Path.GetFileName(fileintervention.FileName);
                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                    {
                        if (fileintervention.PostedFile.ContentLength < 104857600)
                        {
                            inter_vention = img;
                        }
                    }
                }
                else
                {
                    obj.afficherDetails(pr);
                    inter_vention = pr.about_intervention_photo;
                }

                if (filevision.HasFile)
                {
                    filevision.SaveAs(Server.MapPath("~/files/site/") + Path.GetFileName(filevision.FileName));
                    string img = Path.GetFileName(filevision.FileName);
                    FileInfo ext = new FileInfo(img);

                    if (ext.Extension == ".ico" || ext.Extension == ".png" || ext.Extension == ".jpg" || ext.Extension == ".jpeg" || ext.Extension==".gif")
                    {
                        if (filevision.PostedFile.ContentLength < 104857600)
                        {
                            vi_sion = img;
                        }
                    }
                }
                else
                {
                    obj.afficherDetails(pr);
                    vi_sion = pr.about_vision_photo;
                }

             
                bl.about_contexte = txt_contexte.Value;
                bl.about_intervention = txt_intervention.Value;
                bl.about_vision = txt_vision.Value;
                bl.about_cible = "";
                bl.chiffre_membre = "";
                bl.chiffre_persimpacte = "";
                bl.chiffre_anneexperience = "";

                bl.about_contexte_photo = con_text;
                bl.about_intervention_photo = inter_vention;
                bl.about_vision_photo = vi_sion;
                bl.about_cible_photo = ci_ble;

                info = obj.edit(bl, id, "rs");
                if (info == 1)
                {
                    msg_succes.Visible = true; msg_error.Visible = false;
                }
                else
                {
                    msg_succes.Visible = false; msg_error.Visible = true;
                }

            //}
            //catch (Exception e)
            //{
            //    msg_succes.Visible = false; msg_error.Visible = true;

            //}

        }

        void updteHymneNational()
        {
            if (txttitrehymnenational.Value == "" || txthymnenational.Value == "" )
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Assurez vous que vous avez renseigné les champs avec etoil (*)";

            }
            else
            {
                if (fileaudiohymne.HasFile)
                {
                    fileaudiohymne.SaveAs(Server.MapPath("~/files/hymne/") + Path.GetFileName(fileaudiohymne.FileName));

                    string img = Path.GetFileName(fileaudiohymne.FileName);
                    FileInfo extlogo = new FileInfo(img);

                    if (extlogo.Extension == ".mp3" || extlogo.Extension == ".mp4")
                    {
                        if (fileaudiohymne.PostedFile.ContentLength < 104857600)
                        {
                            audhym = img;
                          
                             }
                    }

                }
                else
                {
                    obj.afficherDetails(pr);
                    audhym = pr.question;
                }

                if (filepdfhymne.HasFile)
                {
                    filepdfhymne.SaveAs(Server.MapPath("~/files/hymne/") + Path.GetFileName(filepdfhymne.FileName));

                    string img = Path.GetFileName(filepdfhymne.FileName);
                    FileInfo extlogo = new FileInfo(img);

                    if (extlogo.Extension == ".pdf")
                    {
                        if (filepdfhymne.PostedFile.ContentLength < 104857600)
                        {
                            pdfhym = img;

                        }
                    }

                }
                else
                {
                    obj.afficherDetails(pr);
                    pdfhym = pr.Photoquest;
                }

                bl.Titrerep = txttitrehymnenational.Value;
                bl.question = audhym;
                bl.Photoquest = pdfhym;
                bl.rep = txthymnenational.Value;

                info = obj.edit(bl, id, "hym");
                if (info == 1)
                {
                    msg_succes.Visible = true; msg_error.Visible = false;
                }
                else
                {
                    msg_succes.Visible = false; msg_error.Visible = true;
                }
            }
        }

        protected void stp4_ServerClick(object sender, EventArgs e)
        {
            stp3.HRef = "#step4";
            step1.Visible = false;
            step2.Visible = false;
            step3.Visible = false;
            step4.Visible = true;
        }

        protected void btnenreghymne_ServerClick(object sender, EventArgs e)
        {
            updteHymneNational();


        }

        protected void btnenreg_ServerClick(object sender, EventArgs e)
        {

            updtePara();
        }

        protected void btnpercent_ServerClick(object sender, EventArgs e)
        {
            updteReseauSociau();
        }

        protected void btnrs_ServerClick(object sender, EventArgs e)
        {
            updteParaco();
        }

        protected void btnadmin_ServerClick(object sender, EventArgs e)
        {
            // updtesceau();
        }
     
        protected void stp1_ServerClick(object sender, EventArgs e)
        {
            stp1.HRef = "#step1";
            step1.Visible = true;
            step2.Visible = false;
            step3.Visible = false;
            step4.Visible = false;
            
        }

        protected void stp2_ServerClick(object sender, EventArgs e)
        {
            stp2.HRef = "#step2";
            step1.Visible = false;
            step2.Visible = true;
            step3.Visible = false;
            step4.Visible = false;

        }

        protected void stp3_ServerClick(object sender, EventArgs e)
        {
            stp3.HRef = "#step3";
            step1.Visible = false;
            step2.Visible = false;
            step3.Visible = true;
            step4.Visible = false;

        }
        
    }
}