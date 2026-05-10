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
    public class CommentImp: IComment
    {
        int msg;
        BLOGCOMMENT p = new BLOGCOMMENT();
        BLOGCOMMENT ad = new BLOGCOMMENT();
        public int addBlog(Comment_Class ad)
        {
            using (Connection con = new Connection())
            {
                
                p.blog_id = ad.blog_id;
                p.name = ad.name;
                p.comment = ad.comment;
                p.DatePub = ad.DatePub;
                p.status = ad.status;
                p.etat = ad.etat;
                p.MOIS = ad.MOIS;
                p.ANNEE = ad.ANNEE;
                p.photo = ad.photo;
                
                try
                {
                    con.BLOGCOMMENTs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.BLOGCOMMENTs.Add(p);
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
        public void afficherDetails(int code, string cod, Comment_Class p, int cd)
        {

            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    ad = con.BLOGCOMMENTs.Where(x => x.blog_id == code).FirstOrDefault();
                    if (ad != null)
                    {
                        p.blogcomment_id = ad.blogcomment_id;
                        p.blog_id = ad.blog_id;
                        p.name = ad.name;
                        p.comment = ad.comment;
                        p.DatePub = ad.DatePub;
                        p.status = ad.status;
                        p.etat = ad.etat;
                        p.MOIS = ad.MOIS;
                        p.ANNEE = ad.ANNEE;
                        p.like = ad.like;
                        p.dislike = ad.dislike;
                        p.lu = ad.lu; p.photo = ad.photo;
                    }

                }
               
            }
        }

        public void Chargement_GDV(GridView GV_apv, string code, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var obj = (from d in con.BLOGCOMMENTs
                               join ad in con.BLOGs on d.blog_id equals ad.IDEDU
                               where d.blog_id == id
                               select new
                               {
                                   blogcomment_id = d.blogcomment_id,
                                   blog_id = d.blog_id,
                                   name = d.name,
                                   comment = d.comment,
                                   DatePub = d.DatePub,
                                   status = d.status,
                                   etat = d.etat,
                                   MOIS = d.MOIS,
                                   ANNEE = d.ANNEE,
                    
                                   titre = ad.titre,
                                   Somaire = ad.Somaire,
                                   presentateur = ad.presentateur,
                                 
                                   description = ad.description,
                                 
                                   IDCAT = ad.IDCAT,
                                   photo = ad.photo,
                                   video = ad.video,
                                 
                                   DatePubBlog = ad.DatePub,
                                   Tag = ad.Tag,
                                   like = d.like,
                                   dislike = d.dislike,
                                   lu = d.lu,

                }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
              
            }
        }

        public void Chargement_GDV(ListView GV_apv, int ct, string code, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var obj = (from d in con.BLOGCOMMENTs
                               join ad in con.BLOGs on d.blog_id equals ad.IDEDU
                               join c in con.CATEGORIEs on ad.IDCAT equals c.IDCAT
                               where d.blog_id==id && d.status== "envoyé"
                               select new
                               {
                                   blogcomment_id = d.blogcomment_id,
                                   blog_id = d.blog_id,
                                   name = d.name,
                                   comment = d.comment,
                                   DatePub = d.DatePub,
                                   status = d.status,
                                   etat = d.etat,
                                   MOIS = d.MOIS,
                                   ANNEE = d.ANNEE,

                                   titre = ad.titre,
                                   Somaire = ad.Somaire,
                                   presentateur = ad.presentateur,
                                   
                                   description = ad.description,
                                  
                                   IDCAT = ad.IDCAT,
                                  
                                 
                                   DatePubBlog = ad.DatePub,
                                   Tag = ad.Tag,
                                   TYPEBLOG = ad.TYPEBLOG,
                                   like = d.like,
                                   dislike = d.dislike,
                                   lu = d.lu,
                                   NMCAT = c.NMCAT,
                                   photo = d.photo,
                }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
              
            }
        }
        public int count(string code, int id, int cd)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var b = (from l in con.BLOGCOMMENTs
                             where l.blog_id == id
                             select l).Count();
                    n = b;
                }
                
            }
            return n;
        }
        public int editadd(Comment_Class add, long id, string code,int cd)
        {
            using (Connection con = new Connection())
            {
                try
                {
                    if (cd==0)
                {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.status = add.status;

                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;
                    }
                else if (cd==1)
                {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.etat = add.etat;                
                            if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;

                    }
                    else if (cd == 2)
                    {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.like = add.like;
                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;

                    }
                    else if (cd == 3)
                    {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.dislike = add.dislike;
                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;

                    }
                    else if (cd == 4)
                    {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.lu = add.lu;
                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;

                    }
                    else if (cd == 5)
                    {
                        p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).FirstOrDefault();

                        p.comment = add.comment;
                        if (con.SaveChanges() == 1)
                        {
                            con.BLOGCOMMENTs.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;

                    }




                }
                catch (Exception e)
                {

                }
                return msg;
            }
        }

        
        public void search(GridView GV_apv, string idc, int cat, int cd, string code)
        {
            using (Connection con = new Connection())
            {

                if (cd == 0)
                {
                    var obj = (from d in con.BLOGCOMMENTs
                               join ad in con.BLOGs on d.blog_id equals ad.IDEDU
                               join c in con.CATEGORIEs on ad.IDCAT equals c.IDCAT
                               where d.blogcomment_id==cat && (ad.titre.Contains(code) || c.NMCAT.Contains(code) && d.comment.Contains(code))
                               select new
                               {
                                   blogcomment_id = d.blogcomment_id,
                                   blog_id = d.blog_id,
                                   name = d.name,
                                   comment = d.comment,
                                   DatePub = d.DatePub,
                                   status = d.status,
                                   etat = d.etat,
                                   MOIS = d.MOIS,
                                   ANNEE = d.ANNEE,

                                   titre = ad.titre,
                                   Somaire = ad.Somaire,
                                   presentateur = ad.presentateur,
                                   description = ad.description,
                                   IDCAT = ad.IDCAT,
                                   
                                   DatePubBlog = ad.DatePub,
                                   Tag = ad.Tag,
                                   TYPEBLOG = ad.TYPEBLOG,
                                   like = d.like,
                                   dislike = d.dislike,
                                   lu = d.lu,
                                   NMCAT = c.NMCAT,
                                   photo = d.photo,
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
                    var obj = (from d in con.BLOGCOMMENTs
                               join ad in con.BLOGs on d.blog_id equals ad.IDEDU
                               join c in con.CATEGORIEs on ad.IDCAT equals c.IDCAT
                               where d.blogcomment_id == cat && (ad.titre.Contains(code) || c.NMCAT.Contains(code) && d.comment.Contains(code))
                               select new
                               {
                                   blogcomment_id = d.blogcomment_id,
                                   blog_id = d.blog_id,
                                   name = d.name,
                                   comment = d.comment,
                                   DatePub = d.DatePub,
                                   status = d.status,
                                   etat = d.etat,
                                   MOIS = d.MOIS,
                                   ANNEE = d.ANNEE,

                                   titre = ad.titre,
                                   Somaire = ad.Somaire,
                                   presentateur = ad.presentateur,
                                   description = ad.description,
                                   IDCAT = ad.IDCAT,
                                   video = ad.video,
                                  
                                   DatePubBlog = ad.DatePub,
                                   Tag = ad.Tag,
                                   TYPEBLOG = ad.TYPEBLOG,
                                   like = d.like,
                                   dislike = d.dislike,
                                   lu = d.lu,
                                   NMCAT = c.NMCAT,
                                   photo = d.photo,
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
                p = con.BLOGCOMMENTs.Where(x => x.blogcomment_id == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.BLOGCOMMENTs.Attach(p);

                con.BLOGCOMMENTs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}