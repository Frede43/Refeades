using Website.Class;
using Website.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public class TagImp : ITag
    {
        int msg;
        TAG p = new TAG();

        public int addServ(Tag_Class add)
        {
            using (Connection con = new Connection())
            {
                p.NMTAG = add.NMTAG;
                
                try
                {
                    con.TAGs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.TAGs.Add(p);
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

        public void afficherDetails(int code, Tag_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGs.Where(x => x.IDTAG == code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDTAG = p.IDTAG;
                    pr.NMTAG = p.NMTAG;
                   
                }


            }
        }
        public void afficherDetails(string code, Tag_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGs.Where(x => x.NMTAG == code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDTAG = p.IDTAG;
                    pr.NMTAG = p.NMTAG;

                }


            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.TAGs
                           select new
                           {
                               id = ep.IDTAG,
                               NMTAG = ep.NMTAG,

                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();
            }
        }
        public void Chargement_GDV(ListView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.TAGs
                           select new
                           {
                               id = ep.IDTAG,
                               NMTAG = ep.NMTAG,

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
                var b = (from l in con.TAGs
                         select l).Count();
                n = b;
            }
            return n;
        }
        public void chargerTag(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.TAGs select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le tag";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDTAG.ToString();
                        item.Text = data.NMTAG;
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

        public int edit(Tag_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGs.Where(x => x.IDTAG == id).FirstOrDefault();

                try
                {
                    p.NMTAG = cl.NMTAG;
                  
                    if (con.SaveChanges() == 1)
                    {
                        con.TAGs.Add(p);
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

        public void search(GridView GV_apv, string cd)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.TAGs
                           where ep.NMTAG==cd
                           select new
                           {
                               id = ep.IDTAG,
                               NMTAG = ep.NMTAG,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }
        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGs.Where(x => x.IDTAG == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.TAGs.Attach(p);

                con.TAGs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}