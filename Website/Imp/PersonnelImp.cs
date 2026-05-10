using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Website.Model;
using Website.Class;
using Website.Imp;


namespace Website.Imp
{
    public class PersonnelImp : IPersonnel
    { 
        int msg;
        PERSONNEL p = new PERSONNEL();
    
        public int addPers(Personnel_Class ad)
        {
            using (Connection con = new Connection())
            {
                p.MATRIPERS = ad.MATRIPERS;
                p.DTENSC = ad.DTENSC;
                p.NMPERS = ad.NMPERS;
                p.NTLTE = ad.NTLTE;
                p.NIV_EUDE = ad.NIV_EUDE;
                p.CNI = ad.CNI;
                p.phone = ad.phone;
                p.email = ad.email;
                p.username = ad.username;
                p.password = ad.password;
                p.adresse_complete = ad.adresse_complete;
                p.ADD_by = ad.ADD_by;
                p.email = ad.email;
                p.DATEENREG = ad.DATEENREG;
                p.etat = ad.etat;
                p.PHOTO = ad.PHOTO;
                p.id_role = ad.id_role;
                p.ACCES = ad.ACCES;
                p.Statusconnect = ad.Statusconnect;
                p.statuapp = ad.statuapp;
                p.QUOTE = ad.QUOTE;

                try
                {
                    con.PERSONNELs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.PERSONNELs.Add(p);
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                catch (Exception e)
                {

                }


            }
            return msg;
        }

        public void afficherDetails(long code, Personnel_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.IDPERS == code && x.etat=="false").FirstOrDefault();
                if (p != null)
                {
                    pr.IDPERS = p.IDPERS;
                    pr.MATRIPERS = p.MATRIPERS;
                    pr.DTENSC = p.DTENSC;
                    pr.NMPERS = p.NMPERS;
                    pr.NTLTE = p.NTLTE;
                    pr.NIV_EUDE = p.NIV_EUDE;
                    pr.CNI = p.CNI;
                    pr.phone = p.phone;
                    pr.email = p.email;
                    pr.username = p.username;
                    pr.password = p.password;
                    pr.adresse_complete = p.adresse_complete;
                    pr.ADD_by = p.ADD_by;
                    pr.DATEENREG = p.DATEENREG;
                    pr.etat = p.etat;
                    pr.PHOTO = p.PHOTO;
                    pr.Statusconnect = p.Statusconnect;
                    pr.statuapp = p.statuapp;
                    pr.id_role = p.id_role;
                    pr.QUOTE = p.QUOTE;
                  
                }

            }
        }

        public int afficherInfo(long code, Personnel_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.IDPERS == code && x.etat == "false").FirstOrDefault();
                if (p != null)
                {
                    pr.IDPERS = p.IDPERS;
                    pr.MATRIPERS = p.MATRIPERS;
                    pr.DTENSC = p.DTENSC;
                    pr.NMPERS = p.NMPERS;
                    pr.NTLTE = p.NTLTE;
                    pr.NIV_EUDE = p.NIV_EUDE;
                    pr.CNI = p.CNI;
                    pr.phone = p.phone;
                    pr.email = p.email;
                    pr.username = p.username;
                    pr.password = p.password;
                    pr.adresse_complete = p.adresse_complete;
                    pr.ADD_by = p.ADD_by;
                    pr.DATEENREG = p.DATEENREG;
                    pr.etat = p.etat;
                    pr.PHOTO = p.PHOTO;
                    pr.Statusconnect = p.Statusconnect;
                    pr.statuapp = p.statuapp;
                    pr.id_role = p.id_role;
                    pr.QUOTE = p.QUOTE;

                    return msg = 1;
                }
                else return msg = 0;

            }
        }
        public void afficherDetails(string code, Personnel_Class pr,int cd)
        {
            using (Connection con = new Connection())
            {
                //if (cd==0)
                //    p = con.PERSONNELs.Where(x => x.CNI == code  && x.STATUSDEL == "false").FirstOrDefault();
                //if (cd == 1)
                //    p = con.PERSONNELs.Where(x => x.MATRIPERS == code && x.STATUSDEL == "false").FirstOrDefault();
                if (cd == 2)
                {
                    p = con.PERSONNELs.Where(x => (x.CNI == code || x.MATRIPERS == code) && x.etat == "false").FirstOrDefault();

                }
                else if (cd==0)
                {
                    p = con.PERSONNELs.Where(x =>  x.etat == "false").FirstOrDefault();

                }

                if (p != null)
                {
                    pr.IDPERS = p.IDPERS;
                    pr.MATRIPERS = p.MATRIPERS;
                    pr.DTENSC = p.DTENSC;
                    pr.NMPERS = p.NMPERS;
                    pr.NTLTE = p.NTLTE;
                    pr.NIV_EUDE = p.NIV_EUDE;
                    pr.CNI = p.CNI;
                    pr.phone = p.phone;
                    pr.email = p.email;
                    pr.username = p.username;
                    pr.password = p.password;
                    pr.adresse_complete = p.adresse_complete;
                    pr.ADD_by = p.ADD_by;
                    pr.DATEENREG = p.DATEENREG;
                    pr.etat = p.etat;
                    pr.PHOTO = p.PHOTO;
                    pr.Statusconnect = p.Statusconnect;
                    pr.statuapp = p.statuapp;
                    pr.id_role = p.id_role;
                    pr.QUOTE = p.QUOTE;

                }


            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.PERSONNELs
                           where ep.etat=="false"
                           select new
                           {
                               id = ep.IDPERS,
                               MATRIPERS = ep.MATRIPERS,
                               DTENSC = ep.DTENSC,
                               NMPERS = ep.NMPERS,
                               NTLTE = ep.NTLTE,
                               NIV_EUDE = ep.NIV_EUDE,
                               CNI = ep.CNI,
                               phone = ep.phone,
                               email = ep.email,
                               username = ep.username,
                               password = ep.password,
                               adresse_complete = ep.adresse_complete,
                               ADD_by = ep.ADD_by,
                               DATEENREG = ep.DATEENREG,
                               etat = ep.etat,
                               PHOTO = ep.PHOTO,
                               Statusconnect = ep.Statusconnect,
                               statuapp = ep.statuapp,
                               id_role = ep.id_role,
                               QUOTE = ep.QUOTE,

            }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }
        public void Chargement_GDV(ListView GV_apv,string code ,int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from ep in con.PERSONNELs
                               join r in con.roles on ep.id_role equals r.id_role
                               where ep.etat == "false" && ep.statuapp == "publié" && r.nom_role!= "administrateur du site"
                               select new
                               {
                                   id = ep.IDPERS,
                                   MATRIPERS = ep.MATRIPERS,
                                   DTENSC = ep.DTENSC,
                                   NMPERS = ep.NMPERS,
                                   NTLTE = ep.NTLTE,
                                   NIV_EUDE = ep.NIV_EUDE,
                                   CNI = ep.CNI,
                                   phone = ep.phone,
                                   email = ep.email,
                                   username = ep.username,
                                   password = ep.password,
                                   adresse_complete = ep.adresse_complete,
                                   ADD_by = ep.ADD_by,
                                   DATEENREG = ep.DATEENREG,
                                   etat = ep.etat,
                                   PHOTO = ep.PHOTO,
                                   Statusconnect = ep.Statusconnect,
                                   statuapp = ep.statuapp,
                                   id_role = ep.id_role,
                                   QUOTE = ep.QUOTE,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
               
            }

        }

        public void chargerPers(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = con.PERSONNELs.Where(x=> x.etat == "false").ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le Personnel";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDPERS.ToString();
                        item.Text = data.NMPERS + " - " + data.MATRIPERS;
                        ddw.Items.Add(item);
                    }

                }
                else
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Aucune donnée";
                    ddw.Items.Add(item0);
                }

            }
        }

        public void chargerPers(DropDownList lst, int code, string type)
        {
            throw new NotImplementedException();
        }
        public int Connect(Personnel_Class pr, string usernm, string pwsd)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.username == usernm && x.password == pwsd && x.etat == "false" && x.ACCES == 1).FirstOrDefault();

                if (p != null)
                {
                    pr.IDPERS = p.IDPERS;
                    pr.MATRIPERS = p.MATRIPERS;
                    pr.DTENSC = p.DTENSC;
                    pr.NMPERS = p.NMPERS;
                    pr.NTLTE = p.NTLTE;
                    pr.NIV_EUDE = p.NIV_EUDE;
                    pr.CNI = p.CNI;
                    pr.phone = p.phone;
                    pr.email = p.email;
                    pr.username = p.username;
                    pr.password = p.password;
                    pr.adresse_complete = p.adresse_complete;
                    pr.ADD_by = p.ADD_by;
                    pr.DATEENREG = p.DATEENREG;
                    pr.etat = p.etat;
                    pr.PHOTO = p.PHOTO;
                    pr.Statusconnect = p.Statusconnect;
                    pr.statuapp = p.statuapp;
                    pr.id_role = p.id_role;
                    pr.QUOTE = p.QUOTE;
                    pr.ACCES = p.ACCES;

                    return msg = 1;
                }
                else return msg = 0;

            }
        }
        public int forgot(Personnel_Class pr, string code)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.email == code && x.etat == "false" && x.ACCES == 1).FirstOrDefault();
                if (p != null)
                {
                    pr.IDPERS = p.IDPERS;
                    pr.MATRIPERS = p.MATRIPERS;
                    pr.DTENSC = p.DTENSC;
                    pr.NMPERS = p.NMPERS;
                    pr.NTLTE = p.NTLTE;
                    pr.NIV_EUDE = p.NIV_EUDE;
                    pr.CNI = p.CNI;
                    pr.phone = p.phone;
                    pr.email = p.email;
                    pr.username = p.username;
                    pr.password = p.password;
                    pr.adresse_complete = p.adresse_complete;
                    pr.ADD_by = p.ADD_by;
                    pr.DATEENREG = p.DATEENREG;
                    pr.etat = p.etat;
                    pr.PHOTO = p.PHOTO;
                    pr.Statusconnect = p.Statusconnect;
                    pr.statuapp = p.statuapp;
                    pr.id_role = p.id_role;
                    pr.QUOTE = p.QUOTE;

                    return msg = 1;
                }
                else return msg = 0;

            }

        }

        public int count()
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.PERSONNELs 
                         where l.etat == "false"
                         select l).Count();
                n = b;
            }
            return n;
        }
       
        public int editP(Personnel_Class ad, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.IDPERS == id && x.etat == "false").FirstOrDefault();

                //try
                //{
                if (cd == 0)
                {
                    p.DTENSC = ad.DTENSC;
                    p.NMPERS = ad.NMPERS;
                    p.NTLTE = ad.NTLTE;
                    p.NIV_EUDE = ad.NIV_EUDE;
                 //   p.CNI = ad.CNI;
                    p.phone = ad.phone;
                    p.email = ad.email;
                    p.username = ad.username;
                    p.password = ad.password;
                    p.adresse_complete = ad.adresse_complete;
                    p.PHOTO = ad.PHOTO;
                    p.statuapp= ad.statuapp;
                  //  p.id_role = ad.id_role;
                 //   p.QUOTE = ad.QUOTE;
                  
                    if (con.SaveChanges() == 1)
                        {
                            con.PERSONNELs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;
                 
                }
            
                //}
                //catch (Exception e)
                //{

                //}
                return msg;
            }
        }

        public int editUsr(Personnel_Class add, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.IDPERS == id && x.etat == "false").FirstOrDefault();

                //try
                //{
                if (cd == 0)
                {
                    p.username = add.username;
                    p.password = add.password;

                    if (con.SaveChanges() == 1)
                    {
                        con.PERSONNELs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;

                }
                else if (cd == 1)
                {
                    p.username = add.username;

                    if (con.SaveChanges() == 1)
                    {
                        con.PERSONNELs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;

                }
                else if (cd == 2)
                {
                    p.etat = add.etat;
                    p.ACCES = add.ACCES;
                    if (con.SaveChanges() == 1)
                    {
                        con.PERSONNELs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                else if (cd == 3)
                {
                    p.etat = "true";

                    if (con.SaveChanges() == 1)
                    {
                        con.PERSONNELs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }

                //}
                //catch (Exception e)
                //{

                //}
                return msg;
            }
        }
        public void search(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.PERSONNELs
                           where (ep.NMPERS.Contains(code) || ep.phone.Contains(code) || ep.username.Contains(code) && ep.etat == "false" && ep.statuapp == "publié")
                           select new
                           {
                               id = ep.IDPERS,
                               MATRIPERS = ep.MATRIPERS,
                               DTENSC = ep.DTENSC,
                               NMPERS = ep.NMPERS,
                               NTLTE = ep.NTLTE,
                               NIV_EUDE = ep.NIV_EUDE,
                               CNI = ep.CNI,
                               phone = ep.phone,
                               email = ep.email,
                               username = ep.username,
                               password = ep.password,
                               adresse_complete = ep.adresse_complete,
                               ADD_by = ep.ADD_by,
                               DATEENREG = ep.DATEENREG,
                               etat = ep.etat,
                               PHOTO = ep.PHOTO,
                               Statusconnect = ep.Statusconnect,
                               statuapp = ep.statuapp,
                               id_role = ep.id_role,
                               QUOTE = ep.QUOTE,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(long id)
        {
            using (Connection con = new Connection())
            {
                p = con.PERSONNELs.Where(x => x.IDPERS == id && x.etat == "false").First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.PERSONNELs.Attach(p);

                con.PERSONNELs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }

        }
    }
}