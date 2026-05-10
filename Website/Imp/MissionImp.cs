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
    public class MissionImp : IMission
    {
        int msg;
        MISSIONSITE p = new MISSIONSITE();

        public int add(Mission_Class add)
        {
            using (Connection con = new Connection())
            {
                p.NMSERV = add.NMSERV;
                p.DESCRIPTION = add.DESCRIPTION;
                p.STATUS = add.STATUS;
                try
                {
                    con.MISSIONSITEs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.MISSIONSITEs.Add(p);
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

        public void afficherDetails(int code, Mission_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.MISSIONSITEs.Where(x => x.IDMISSIONSITE == code).FirstOrDefault();
                if (p != null)
                {
                    pr.NMSERV = p.NMSERV;
                    pr.DESCRIPTION = p.DESCRIPTION;
                    pr.STATUS = p.STATUS;
                }


            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.MISSIONSITEs
                         
                           select new
                           {
                               id = ep.IDMISSIONSITE,
                               NMSERV = ep.NMSERV,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                               Descript = ep.DESCRIPTION.Substring(0, 50) + "...",

                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();
            }
        }
        public void Chargement_GDV(ListView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.MISSIONSITEs
                           where ep.STATUS == "publié"
                           select new
                           {
                               id = ep.IDMISSIONSITE,
                               NMSERV = ep.NMSERV,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                               Descript = ep.DESCRIPTION.Substring(0, 50) + "...",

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
                var b = (from l in con.MISSIONSITEs
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(Mission_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.MISSIONSITEs.Where(x => x.IDMISSIONSITE == id).FirstOrDefault();

                try
                {
                    p.NMSERV = cl.NMSERV;
                    p.DESCRIPTION = cl.DESCRIPTION;
                    p.STATUS = cl.STATUS;

                    if (con.SaveChanges() == 1)
                    {
                        con.MISSIONSITEs.Add(p);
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

                var obj = (from ep in con.MISSIONSITEs
                           where (ep.NMSERV.Contains(code) && ep.STATUS== "publié")
                           select new
                           {
                               id = ep.IDMISSIONSITE,
                               STATUS = ep.STATUS,
                               DESCRIPTION = ep.DESCRIPTION,
                               NMSERV = ep.NMSERV,
                               Descript = ep.DESCRIPTION.Substring(0, 50) + "...",


                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }
        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                p = con.MISSIONSITEs.Where(x => x.IDMISSIONSITE == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.MISSIONSITEs.Attach(p);

                con.MISSIONSITEs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}