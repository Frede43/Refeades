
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
    public class BlogImp :IBlog
    {
        int msg;
        BLOG p = new BLOG();
        public int addBlog(Blog_Class add)
        {
            using (Connection con = new Connection())
            {
                p.titre = add.titre;
                p.Somaire = add.Somaire;
                p.presentateur = add.presentateur;
                p.DatePub = add.DatePub;
                p.description = add.description;
                p.photo = add.photo;
                p.video = add.video;
                p.IDCAT = add.IDCAT;
                p.NombreVues = add.NombreVues;
                p.status = add.status;
                p.TYPEBLOG= add.TYPEBLOG;
                p.Tag= add.Tag;
                p.Pdf = add.Pdf;
                p.Addededby = add.Addededby;
                p.Mois= add.Mois;
                p.Annee = add.Annee;
                p.TYPEEVENT= add.TYPEEVENT;
                p.Slug= add.Slug;
                p.Url= add.Url;
                p.name= add.name;

                try
                {
                    con.BLOGs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.BLOGs.Add(p);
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
        public void afficherDetails(int code,string cod, Blog_Class pr)
        {

            using (Connection con = new Connection())
            {
                BLOG tp = new BLOG();
                tp = con.BLOGs.Where(x=>x.IDEDU==code && x.TYPEBLOG==cod).FirstOrDefault();
                if (tp!=null)
                {
                    pr.IDEDU = tp.IDEDU;
                    pr.IDCAT = tp.IDCAT;
                    pr.titre = tp.titre;
                    pr.Somaire = tp.Somaire;
                    pr.presentateur = tp.presentateur;
                    pr.DatePub = tp.DatePub;
                    pr.description = tp.description;
                    pr.status = tp.status;
                    pr.photo = tp.photo;
                    pr.video = tp.video;
                    pr.TYPEBLOG = tp.TYPEBLOG;
                    pr.Tag = tp.Tag;
                    pr.Pdf = tp.Pdf;
                    pr.NombreVues=tp.NombreVues;
                    pr.Addededby = tp.Addededby;
                    pr.Mois = tp.Mois;
                    pr.Annee = tp.Annee;
                    pr.TYPEEVENT = tp.TYPEEVENT;
                    pr.Slug = tp.Slug;
                    pr.Url = tp.Url;
                    pr.name = tp.name;


                }

            }
        }

        public void afficherDetails(string slugcode, string cod, Blog_Class pr)
        {

            using (Connection con = new Connection())
            {
                BLOG tp = new BLOG();
                tp = con.BLOGs.Where(x => x.name == slugcode && x.TYPEBLOG == cod).FirstOrDefault();
                if (tp != null)
                {
                    pr.IDEDU = tp.IDEDU;
                    pr.IDCAT = tp.IDCAT;
                    pr.titre = tp.titre;
                    pr.Somaire = tp.Somaire;
                    pr.presentateur = tp.presentateur;
                    pr.DatePub = tp.DatePub;
                    pr.description = tp.description;
                    pr.status = tp.status;
                    pr.photo = tp.photo;
                    pr.video = tp.video;
                    pr.TYPEBLOG = tp.TYPEBLOG;
                    pr.Tag = tp.Tag;
                    pr.Pdf = tp.Pdf;
                    pr.NombreVues = tp.NombreVues;
                    pr.Addededby = tp.Addededby;
                    pr.Mois = tp.Mois;
                    pr.Annee = tp.Annee;
                    pr.TYPEEVENT = tp.TYPEEVENT;
                    pr.Slug = tp.Slug;
                    pr.Url = tp.Url;
                    pr.name = tp.name;


                }

            }
        }

        public void Chargement_GDV(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {
                var obj = (from tp in con.BLOGs
                           join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                           where tp.TYPEBLOG==code
                           orderby tp.DatePub descending
                           select new
                           {
                               id = tp.IDEDU,
                               IDCAT = tp.IDCAT,
                               titre = tp.titre,
                               Somaire = tp.Somaire,
                               presentateur = tp.presentateur,
                               DatePub = tp.DatePub,
                               status = tp.status,
                               NombreVues = tp.NombreVues,
                               photo = tp.photo,
                               video = tp.video,
                              TYPEBLOG =tp.TYPEBLOG,
                Tag = tp.Tag, Pdf=tp.Pdf,
                NMCAT = c.NMCAT,
                               Addededby = tp.Addededby,
                               description = tp.Somaire.Substring(0, 50) + "...",
                               descriptio = tp.description,
                               Mois = tp.Mois,
                Annee = tp.Annee,
                               TYPEEVENT = tp.TYPEEVENT,
                               Slug = tp.Slug,
                               Url = tp.Url,
                               name=tp.name,

            }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();
            }
        }
        public void chargerBlog(DropDownList ddw, string str, string txtaffiche,int cd)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from p in con.BLOGs where p.TYPEBLOG == str && p.Tag!="" select p ).ToList().Distinct();

                    if (obj != null && obj.Count() > 0)
                    {
                        ddw.Items.Clear();

                        ListItem item0 = new ListItem();
                        item0.Value = "-1";
                        item0.Text = txtaffiche;
                        ddw.Items.Add(item0);

                        foreach (var data in obj)
                        {
                            ListItem item = new ListItem();
                            item.Value = data.IDEDU.ToString();
                            item.Text = data.Tag;
                            ddw.Items.Add(item);
                        }

                    }
                    else
                    {
                        ListItem item0 = new ListItem();
                        item0.Value = "-1";
                        item0.Text = "Aucune Information";
                        ddw.Items.Add(item0);
                    }

                }
             

            }
        }

        public void Chargement_GDV(ListView GV_apv, int ct,string code, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name=tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd==1)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where c.IDCAT==ct && tp.TYPEBLOG == code && tp.status == "publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name=tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 2)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                  
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name=tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }

                else if (cd == 3)
                {
                 
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG==code && tp.status=="publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                  // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50)+"...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   dep=tp.Somaire,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).Take(6).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 4)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "prochain"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).Take(3).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }

                else if (cd == 5)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).Take(3).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 6)
                {

                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).Take(2).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 7)
                {

                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "publié"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   dep = tp.Somaire,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }

                else if (cd == 8)
                {

                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == code && tp.status == "prochain"
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).Distinct().ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }

            
            }
        }
        public int count(string code,int id, int cd)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var b = (from l in con.BLOGs
                             where l.TYPEBLOG==code
                             select l).Count();
                    n = b;
                }
                else if (cd==1)
                {
                    var b = (from l in con.BLOGs
                             where l.IDCAT==id
                             select l).Count();
                    n = b;
                }
              
            }
            return n;
        
        }

        public long numfich(long idper)
        {
            long n = 0;
            using (Connection con = new Connection())
            {
                //String req = "select Top 1 * from APROVISIONNEMENTs order by NUMFICHE desc";
                var cd = con.BLOGs.Where(x => x.Addededby == idper ).OrderByDescending(s => s.IDEDU).
                                  FirstOrDefault();
                if (cd != null)
                {

                }
                p.IDEDU = cd.IDEDU;
                n = Convert.ToInt64(cd.IDEDU);
            }
            return n;
        }

        public int editadd(Blog_Class add, long id, string code)
        {
            using (Connection con = new Connection())
            {
                BLOG p = new BLOG();

                p = con.BLOGs.Where(x => x.IDEDU == id && x.TYPEBLOG==code).FirstOrDefault();

                try
                {
                    p.NombreVues = add.NombreVues;
                    
                    if (con.SaveChanges() == 1)
                    {
                        con.BLOGs.Add(p);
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

        public int edit(Blog_Class add, long id)
        {
            using (Connection con = new Connection())
            {
                BLOG p = new BLOG();

                p = con.BLOGs.Where(x => x.IDEDU == id).FirstOrDefault();

                try
                {
                        p.titre = add.titre;
                        p.Somaire = add.Somaire;
                        p.presentateur = add.presentateur;
                        p.DatePub = add.DatePub;
                        p.description = add.description;
                        p.photo = add.photo;
                        p.status = add.status;
                        p.IDCAT = add.IDCAT;
                        p.video = add.video;
                        p.Pdf = add.Pdf;
                        p.Tag = add.Tag;
                    p.TYPEEVENT=add.TYPEEVENT;
                    p.Slug=add.Slug;
                     p.Url=add.Url;
                     p.name=add.name;

                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGs.Add(p);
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

        public void search(GridView GV_apv, string idc,int cat,int cd, string code)
        {
            using (Connection con = new Connection())
            {

                if (cd==0) {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where (tp.titre.Contains(code) || c.NMCAT.Contains(code) ) && tp.TYPEBLOG == idc
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();


                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if(cd==1){
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where (tp.titre.Contains(code) || c.NMCAT.Contains(code)) && tp.TYPEBLOG == idc && tp.IDCAT== cat && tp.status == "publié"
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();


                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
              
            }
        }
        public void searchlist(ListView GV_apv, string idc, int cat, int cd, string code)
        {
            using (Connection con = new Connection())
            {

                if (cd == 0)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where (tp.titre.Contains(code) || c.NMCAT.Contains(code) ) && tp.TYPEBLOG == idc
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();


                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 1)
                {
                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where (tp.titre.Contains(code) || c.NMCAT.Contains(code)) && tp.TYPEBLOG == idc && tp.IDCAT == cat && tp.status == "publié"
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();


                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 2)
                {

                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == idc && tp.status == "publié" && (tp.titre.Contains(code) || c.NMCAT.Contains(code) || tp.Tag.Contains(code))
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   dep = tp.Somaire,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 3)
                {

                    var obj = (from tp in con.BLOGs
                               join c in con.CATEGORIEs on tp.IDCAT equals c.IDCAT
                               where tp.TYPEBLOG == idc && tp.status == "prochain" && (tp.titre.Contains(code) || c.NMCAT.Contains(code) || tp.Tag.Contains(code))
                               orderby tp.DatePub descending
                               select new
                               {
                                   id = tp.IDEDU,
                                   IDCAT = tp.IDCAT,
                                   titre = tp.titre,
                                   Somaire = tp.Somaire,
                                   presentateur = tp.presentateur,
                                   DatePub = tp.DatePub,
                                   // description = (tp.Somaire.Length > 10) ? tp.Somaire.Substring(0, 10) : tp.Somaire,
                                   description = tp.Somaire.Substring(0, 50) + "...",
                                   descriptio = tp.description,
                                   status = tp.status,
                                   NombreVues = tp.NombreVues,
                                   photo = tp.photo,
                                   video = tp.video,
                                   TYPEBLOG = tp.TYPEBLOG,
                                   Tag = tp.Tag,
                                   Pdf = tp.Pdf,
                                   NMCAT = c.NMCAT,
                                   Addededby = tp.Addededby,
                                   dep = tp.Somaire,
                                   Mois = tp.Mois,
                                   Annee = tp.Annee,
                                   TYPEEVENT = tp.TYPEEVENT,
                                   Slug = tp.Slug,
                                   Url = tp.Url,
                                   name = tp.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
            }
        }

        public int supprimer(long id)
        {
            using (Connection con = new Connection())
            {
                BLOG p = new BLOG();
                p = con.BLOGs.Where(x => x.IDEDU == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.BLOGs.Attach(p);

                con.BLOGs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}