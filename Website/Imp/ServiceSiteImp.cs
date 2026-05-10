using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Drawing;

namespace Website.Imp
{
    public class ServiceSiteImp : IServiceSite
    {
        int msg;
        SERVICESITE p = new SERVICESITE();

        public int addServ(ServiceSite_Class add)
        {
            using (Connection con = new Connection())
            {
                p.NMSERV = add.NMSERV;
                p.DESCRIPTION = add.DESCRIPTION;
                p.STATUS = add.STATUS;
                p.TYPESERVICE= add.TYPESERVICE;
                p.PHOTO=add.PHOTO;
                try
                {
                    con.SERVICESITEs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.SERVICESITEs.Add(p);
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

        public void afficherDetails(int code, ServiceSite_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.SERVICESITEs.Where(x => x.IDSERVSITE == code).FirstOrDefault();
                if (p != null)
                {
                    pr.NMSERV = p.NMSERV;
                    pr.DESCRIPTION = p.DESCRIPTION;
                    pr.STATUS = p.STATUS;
                    pr.TYPESERVICE = p.TYPESERVICE;
                    pr.PHOTO = p.PHOTO;
                }


            }
        }

        public void Chargement_GDV(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.SERVICESITEs
                           where ep.TYPESERVICE==code
                           select new
                           {
                               id=ep.IDSERVSITE,
                               NMSERV = ep.NMSERV,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                              TYPESERVICE = ep.TYPESERVICE,
                PHOTO = ep.PHOTO,
            }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();
            }
        }
        public void Chargement_GDV(ListView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.SERVICESITEs
                           where ep.STATUS == "publié" && ep.TYPESERVICE==code
                           select new
                           {
                               id=ep.IDSERVSITE,
                               NMSERV = ep.NMSERV,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                               TYPESERVICE = ep.TYPESERVICE,
                               PHOTO = ep.PHOTO,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();
            }
        }
        public void chargerService(DropDownList ddw, string code,string intitule)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.SERVICESITEs where p.TYPESERVICE=="activite" select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = intitule;
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDSERVSITE.ToString();
                        item.Text = data.NMSERV;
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

        public int count()
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.SERVICESITEs
                        
                         select l).Count();
                n = b;
            }
            return n;
        }
        public int count(string cod)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.SERVICESITEs
                         where l.TYPESERVICE == cod
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(ServiceSite_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.SERVICESITEs.Where(x => x.IDSERVSITE == id).FirstOrDefault();

                try
                {
                    p.NMSERV = cl.NMSERV;
                    p.DESCRIPTION = cl.DESCRIPTION;
                    p.STATUS = cl.STATUS;
                    p.PHOTO= cl.PHOTO;

                    if (con.SaveChanges() == 1)
                    {
                        con.SERVICESITEs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                catch (Exception e)
                {

                }
                return msg;
            }
        }

        public void search(GridView GV_apv,string cd ,string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.SERVICESITEs
                           where (ep.NMSERV.Contains(code) && ep.TYPESERVICE==cd)
                           select new
                           {
                               id = ep.IDSERVSITE,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                               NMSERV = ep.NMSERV,
                               TYPESERVICE = ep.TYPESERVICE,
                               PHOTO = ep.PHOTO,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }
        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                p = con.SERVICESITEs.Where(x => x.IDSERVSITE == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.SERVICESITEs.Attach(p);

                con.SERVICESITEs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}