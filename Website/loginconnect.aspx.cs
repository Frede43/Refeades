using Website.Class;
using Website.Imp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Website
{
    public partial class loginconnect : System.Web.UI.Page
    {
        private int info, inf;
       
        Personnel_Class pers = new Personnel_Class();
        IPersonnel objper = new PersonnelImp();
     
        HttpCookie iduser = new HttpCookie("iduser");
        HttpCookie typecl = new HttpCookie("typecl");
        HttpCookie matri = new HttpCookie("matri");
        HttpCookie type = new HttpCookie("type");
        HttpCookie cni = new HttpCookie("cni");
        HttpCookie nm = new HttpCookie("nm");
        HttpCookie usernm = new HttpCookie("usernm");
        HttpCookie photo = new HttpCookie("photo");
        HttpCookie role = new HttpCookie("role");
        HttpCookie tel = new HttpCookie("tel");
        HttpCookie email = new HttpCookie("email");

        protected void btn_connect_Click(object sender, EventArgs e)
        {
            connect();

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                initial_msg();
                if (Request.Cookies["usernm"] != null && Request.Cookies["pswd"] != null)
                {
                    txt_usernm.Value = Request.Cookies["usernm"].Value;
                    txt_pswd.Attributes["value"] = Request.Cookies["pswd"].Value;
                }
               
            }
        }
        private void initial_msg()
        {
            msg_succes.Visible = false;
            msg_error.Visible = false;

        }
     
        protected void connect()
        {
            if (txt_usernm.Value == "" || txt_pswd.Value == "")
            {
                msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Renseignez votre Nom d'Utilisateur et votre mot de passe";

            }
            else
            {
                    info = objper.Connect(pers, txt_usernm.Value, txt_pswd.Value);
                    if (info == 1)
                    {

                        if (pers.etat == "false" && pers.ACCES == 1)
                        {
                            iduser.Value = pers.IDPERS.ToString();
                            iduser.Expires.Add(new TimeSpan(1, 0, 0));
                            Response.Cookies.Add(iduser);

                            nm.Value = pers.NMPERS;
                            nm.Expires.Add(new TimeSpan(1, 0, 0));
                            Response.Cookies.Add(nm);

                        email.Value = pers.email;
                        email.Expires.Add(new TimeSpan(1, 0, 0));
                        Response.Cookies.Add(email);

                        usernm.Value = pers.username;
                            usernm.Expires.Add(new TimeSpan(1, 0, 0));
                            Response.Cookies.Add(usernm);

                            role.Value = pers.id_role.ToString();
                            role.Expires.Add(new TimeSpan(1, 0, 0));
                            Response.Cookies.Add(role);

                            type.Value = "0";
                            type.Expires.Add(new TimeSpan(1, 0, 0));
                            Response.Cookies.Add(type);

                            string dated = DateTime.Now.ToString("MM/dd/yyyy");

                                    Response.Redirect("~/files/dashboard.aspx");
                                   
                        }
                        else
                        {
                        msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Vos Coordonnées sont Désactivées, Attendez la Confirmation de l'Administrateur du Système";
                        }
                    }
                    else
                    {
                    info = objper.Connect(pers, txt_usernm.Value, txt_pswd.Value);
                    msg_succes.Visible = false; msg_error.Visible = true; msg_error.Text = "Cher " + pers.NMPERS + ", votre Username et/ou le Mot de Passe  sont incorectes ou vous n'êtes pas enregistré pas";
                    }
                }
              
        }

        protected void btn_connect_ServerClick(object sender, EventArgs e)
        {
            connect();
        }

    }
}