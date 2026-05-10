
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
    public class CategorieImp : ICategorie
    {
        int msg;
        CATEGORIE p = new CATEGORIE();
        public int addCate(Categorie_Class ad)
        {
            using (Connection con = new Connection())
            {
                p.NMCAT = ad.NMCAT;
                p.DESCRPITCAT = ad.DESCRPITCAT;
                p.Img = ad.Img;
                p.typedom=ad.typedom;
                p.docdom=ad.docdom;
                p.status=ad.status;
                p.etat=ad.etat; 
                p.name=ad.name; 

                try
                {
                    con.CATEGORIEs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.CATEGORIEs.Add(p);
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

        public void afficherDetails(int code, Categorie_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.IDCAT == code).FirstOrDefault();
                if (p!=null)
                {
                    pr.IDCAT = p.IDCAT;
                    pr.NMCAT = p.NMCAT;
                    pr.DESCRPITCAT = p.DESCRPITCAT;
                    pr.Img = p.Img;
                    pr.typedom = p.typedom;
                    pr.docdom = p.docdom;
                    pr.status = p.status;
                    pr.etat = p.etat;
                    pr.name = p.name;
                }
               
            }
        }

        public void afficherDetails(string code, Categorie_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.NMCAT == code).FirstOrDefault();
                if (p!=null)
                {
                    pr.IDCAT = p.IDCAT;
                    pr.NMCAT = p.NMCAT;
                    pr.DESCRPITCAT = p.DESCRPITCAT;
                    pr.Img = p.Img;
                    pr.typedom = p.typedom;
                    pr.docdom = p.docdom;
                    pr.status = p.status;
                    pr.etat = p.etat;
                    pr.name = p.name;
                }
              
            }
        }
        public void afficherDetailsName(string code, Categorie_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.name == code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDCAT = p.IDCAT;
                    pr.NMCAT = p.NMCAT;
                    pr.DESCRPITCAT = p.DESCRPITCAT;
                    pr.Img = p.Img;
                    pr.typedom = p.typedom;
                    pr.docdom = p.docdom;
                    pr.status = p.status;
                    pr.etat = p.etat;
                    pr.name = p.name;
                }

            }
        }
        public void afficherDetails(string code,int id, Categorie_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.IDCAT == id && x.typedom==code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDCAT = p.IDCAT;
                    pr.NMCAT = p.NMCAT;
                    pr.DESCRPITCAT = p.DESCRPITCAT;
                    pr.Img = p.Img;
                    pr.typedom = p.typedom;
                    pr.docdom = p.docdom;
                    pr.status = p.status;
                    pr.etat = p.etat;
                    pr.name = p.name;
                }

            }
        }

        public void afficherDetails(string code,string nam, int id, Categorie_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.typedom == code && x.name==nam).FirstOrDefault();
                if (p != null)
                {
                    pr.IDCAT = p.IDCAT;
                    pr.NMCAT = p.NMCAT;
                    pr.DESCRPITCAT = p.DESCRPITCAT;
                    pr.Img = p.Img;
                    pr.typedom = p.typedom;
                    pr.docdom = p.docdom;
                    pr.status = p.status;
                    pr.etat = p.etat;
                    pr.name = p.name;
                }

            }
        }
        public void Chargement_GDV(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom==code 
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   etat= ep.etat,

                                   name=ep.name,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

            }

        }

        public void Chargement_GDV(ListView GV_apv, string code,int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == "publié"
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat=ep.etat,
                                   name = ep.name,

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();


                }
                else if (cd==1)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == "publié"
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat= ep.etat,
                                   name = ep.name,

                               }).Take(6).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
                else if (cd == 2)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == "publié" && ep.etat == ""
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat = ep.etat,
                                   name = ep.name,

                               }).Take(6).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
                else if (cd == 3)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == "publié" && ep.etat == "en cours"
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat = ep.etat,
                                   name = ep.name,

                               }).Take(6).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
                else if (cd == 4)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == "publié" && ep.etat == "cloturé"
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat = ep.etat,
                                   name = ep.name,

                               }).Take(6).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }

            }

        }

        public void Chargement_Listview(ListView GV_apv, string code,string etat,string statu, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where ep.typedom == code && ep.status == statu && ep.etat ==etat
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   etat = ep.etat,

                                   name = ep.name,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();


                }
            
            }

        }

        public void chargerCat(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.CATEGORIEs where p.typedom!="projet" select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner la Categorie";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDCAT.ToString();
                        item.Text = data.NMCAT;
                        ddw.Items.Add(item);
                    }

                }

            }
        }

        public void chargerCat(DropDownList ddw, string str,string txtaffiche)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.CATEGORIEs where p.typedom==str select p).ToList();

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
                        item.Value = data.IDCAT.ToString();
                        item.Text = data.NMCAT;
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

        public int count(string code)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.CATEGORIEs
                         where l.typedom==code
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(Categorie_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.IDCAT == id).FirstOrDefault();
               
                try
                {
                        p.NMCAT = cl.NMCAT;
                        p.DESCRPITCAT = cl.DESCRPITCAT;
                        p.Img = cl.Img;
                        p.status = cl.status;
                        p.docdom = cl.docdom;
                        p.name = cl.name;
                       

                        if (con.SaveChanges() == 1)
                        {
                            con.CATEGORIEs.Add(p);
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

        public int Modifier(Categorie_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.CATEGORIEs.Where(x => x.IDCAT == id).FirstOrDefault();

                try
                {
                    p.NMCAT = cl.NMCAT;
                    p.DESCRPITCAT = cl.DESCRPITCAT;
                    p.Img = cl.Img;
                    p.status = cl.status;
                    p.docdom = cl.docdom;
                    p.etat = cl.etat;
                    p.name = cl.name;


                    if (con.SaveChanges() == 1)
                    {
                        con.CATEGORIEs.Add(p);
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


        public void search(GridView GV_apv,string cd, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.CATEGORIEs
                           where (ep.NMCAT.Contains(code) && ep.typedom==cd)
                           select new
                           {
                               id = ep.IDCAT,
                               NMCAT = ep.NMCAT,
                               DESCRPITCAT = ep.DESCRPITCAT,
                               Img = ep.Img,
                               typedom=ep.typedom,
                               docdom = ep.docdom,
                               status = ep.status,
                               Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                               etat=ep.etat,
                               name = ep.name,
                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }
        public void search(ListView GV_apv, string cd, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.CATEGORIEs
                           where (ep.NMCAT.Contains(code)) && ep.typedom == cd && ep.status=="publié"
                           select new
                           {
                               id = ep.IDCAT,
                               NMCAT = ep.NMCAT,
                               DESCRPITCAT = ep.DESCRPITCAT,
                               Img = ep.Img,
                               typedom = ep.typedom,
                               docdom = ep.docdom,
                               status = ep.status,
                               Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                               etat=ep.etat,
                               name = ep.name,

                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void searchList(ListView GV_apv, string code,string txtsrch, string etat, string statu, int cd)
        {
            using (Connection con = new Connection())
            {

                if (cd==0)
                {
                    var obj = (from ep in con.CATEGORIEs
                               where (ep.NMCAT.Contains(txtsrch)) && ep.typedom == code && ep.etat==etat && ep.status == statu
                               select new
                               {
                                   id = ep.IDCAT,
                                   NMCAT = ep.NMCAT,
                                   DESCRPITCAT = ep.DESCRPITCAT,
                                   Img = ep.Img,
                                   typedom = ep.typedom,
                                   docdom = ep.docdom,
                                   status = ep.status,
                                   Descript = ep.DESCRPITCAT.Substring(0, 50) + "...",
                                   etat = ep.etat,
                                   name = ep.name,

                               }).ToList();


                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();


                }

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                try
                {
                    p = con.CATEGORIEs.Where(x => x.IDCAT == id).First();

                    if (con.Entry(p).State == EntityState.Detached)
                        con.CATEGORIEs.Attach(p);

                    con.CATEGORIEs.Remove(p);
                    con.SaveChanges();

                    return msg = 1;
                }
                catch (Exception e)
                {

                }
                return msg;
            }
        }
    }
}