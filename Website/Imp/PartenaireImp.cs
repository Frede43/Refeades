using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public class PartenaireImp :IPartenaire
    {
        int msg;
        PARTENAIRE p = new PARTENAIRE();
        public int add(Partenaire_Class add)
        {
            using (Connection con = new Connection())
            {
                p.PARTEN_name = add.PARTEN_name;
                p.email_system = add.email_system;
                p.SITE_system = add.SITE_system;
                p.tel = add.tel;
                p.logo = add.logo;
                p.STATUS = add.STATUS;
                
                try
                {
                    con.PARTENAIREs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.PARTENAIREs.Add(p);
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

        public void afficherDetails(int code, Partenaire_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.PARTENAIREs.Where(x => x.IDPART == code).FirstOrDefault();
                pr.IDPART = p.IDPART;
                pr.PARTEN_name = p.PARTEN_name;
                pr.email_system = p.email_system;
                pr.SITE_system = p.SITE_system;
                pr.tel = p.tel;
                pr.logo = p.logo;
                pr.STATUS = p.STATUS;
               
            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.PARTENAIREs
                           select new
                           { 
                               IDPART = ep.IDPART,
                               PARTEN_name = ep.PARTEN_name,
                               email_system = ep.email_system,
                               SITE_system = ep.SITE_system,
                               tel = ep.tel,
                               logo = ep.logo,
                               STATUS = ep.STATUS,


            }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void Chargement_GDV(ListView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.PARTENAIREs
                           where ep.STATUS=="publié" && 
                                 !string.IsNullOrEmpty(ep.logo) &&
                                 ep.logo != "No Image"
                           select new
                           {
                               IDPART = ep.IDPART,
                               PARTEN_name = ep.PARTEN_name,
                               email_system = ep.email_system,
                               SITE_system = ep.SITE_system,
                               tel = ep.tel,
                               logo = ep.logo,
                               STATUS = ep.STATUS,


                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int count()
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.PARTENAIREs where l.STATUS=="publié"
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(Partenaire_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.PARTENAIREs.Where(x => x.IDPART == id).FirstOrDefault();

                try
                {
                    p.PARTEN_name = cl.PARTEN_name;
                    p.email_system = cl.email_system;
                    p.SITE_system = cl.SITE_system;
                    p.tel = cl.tel;
                    p.logo = cl.logo;
                    p.STATUS = cl.STATUS;

                    if (con.SaveChanges() == 1)
                        {
                            con.PARTENAIREs.Add(p);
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


        public void search(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.PARTENAIREs
                           where (ep.PARTEN_name.Contains(code))
                           select new
                           {
                               IDPART = ep.IDPART,
                               PARTEN_name = ep.PARTEN_name,
                               email_system = ep.email_system,
                               SITE_system = ep.SITE_system,
                               tel = ep.tel,
                               logo = ep.logo,
                               STATUS = ep.STATUS,

                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {

                p = con.PARTENAIREs.Where(x => x.IDPART == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.PARTENAIREs.Attach(p);

                con.PARTENAIREs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}