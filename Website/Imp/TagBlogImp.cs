using Website.Class;
using Website.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Imp
{
    public class TagBlogImp : ITagBlog
    {
        int msg;
        TAGBLOG p = new TAGBLOG();

        public int addServ(TagBlog_Class add)
        {
            using (Connection con = new Connection())
            {
                p.IDTAG = add.IDTAG;
                p.IDEDU = add.IDEDU;

                try
                {
                    con.TAGBLOGs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.TAGBLOGs.Add(p);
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

        public void afficherDetails(int code, TagBlog_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGBLOGs.Where(x => x.IDTAGBL == code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDTAGBL = p.IDTAGBL;
                    pr.IDTAG = p.IDTAG;
                    pr.IDEDU=p.IDEDU;

                }


            }
        }

        public void Chargement_GDV(GridView GV_apv, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from ep in con.TAGBLOGs
                               join p in con.TAGs on ep.IDTAG equals p.IDTAG
                               join b in con.BLOGs on ep.IDEDU equals b.IDEDU
                               where ep.IDEDU == id
                               select new
                               {
                                   id = ep.IDTAGBL,
                                   IDTAG = ep.IDTAG,
                                   NMTAG = p.NMTAG,
                                   IDEDU = ep.IDEDU,



                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
              
            }
        }
        public void Chargement_GDV(ListView GV_apv,long id,int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from ep in con.TAGBLOGs
                               join p in con.TAGs on ep.IDTAG equals p.IDTAG
                               join b in con.BLOGs on ep.IDEDU equals b.IDEDU
                               where ep.IDEDU == id
                               select new
                               {
                                   id = ep.IDTAGBL,
                                   IDTAG = ep.IDTAG,
                                   NMTAG = p.NMTAG,
                                   IDEDU = ep.IDEDU,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
               
            }
        }

        public int count()
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.TAGBLOGs
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(TagBlog_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGBLOGs.Where(x => x.IDTAGBL == id).FirstOrDefault();

                try
                {
                    p.IDTAG = cl.IDTAG;
                    p.IDEDU = cl.IDEDU;

                    if (con.SaveChanges() == 1)
                    {
                        con.TAGBLOGs.Add(p);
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

                var obj = (from ep in con.TAGBLOGs
                           join p in con.TAGs on ep.IDTAG equals p.IDTAG
                           join b in con.BLOGs on ep.IDEDU equals b.IDEDU
                           where (p.NMTAG.Contains( cd) || b.titre.Contains( cd))
                           select new
                           {
                               id = ep.IDTAGBL,
                               IDTAG = ep.IDTAG,
                               NMTAG = p.NMTAG,
                               IDEDU = ep.IDEDU,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }
        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                p = con.TAGBLOGs.Where(x => x.IDTAGBL == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.TAGBLOGs.Attach(p);

                con.TAGBLOGs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}