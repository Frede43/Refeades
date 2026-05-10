using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using Website.Class;
using Website.Model;

namespace Website.Imp
{
    public class ChambreImp : IChambre
    {
        int msg;
        CHAMBRE p = new CHAMBRE();
        public int addChambre(Chambre_Class ad)
        {
            using (Connection con = new Connection())
            {
                p.NMCHAMB = ad.NMCHAMB;
                p.NBRECHAMB = ad.NBRECHAMB;
                p.PHOTOPRESID = ad.PHOTOPRESID;
                p.EMAILPRESID = ad.EMAILPRESID;
                p.TELPRESID = ad.TELPRESID;
                p.QUOTEPRESID = ad.QUOTEPRESID;
                p.PHOTO1 = ad.PHOTO1;
                p.MOTCLE1 = ad.MOTCLE1;
                p.PHOTO2 = ad.PHOTO2;
                p.MOTCLE2 = ad.MOTCLE2;
                p.PHOTO3 = ad.PHOTO3;
                p.MOTCLE3 = ad.MOTCLE3;
                p.DESCRIPTION = ad.DESCRIPTION;
                p.PDF = ad.PDF;
                p.STATUS = ad.STATUS;
                p.TYPECHAMBRE = ad.TYPECHAMBRE;
                p.PHOTO = ad.PHOTO;
                p.NMPRESID = ad.NMPRESID;
                p.CODEPARENT= ad.CODEPARENT;

                try
                {
                    con.CHAMBREs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.CHAMBREs.Add(p);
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

        public void afficherDetails(int code, Chambre_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CHAMBREs.Where(x => x.IDCHAMB == code).FirstOrDefault();

                if (p!=null)
                {

                pr.IDCHAMB = p.IDCHAMB;
                pr.NMCHAMB = p.NMCHAMB;
                pr.NBRECHAMB = p.NBRECHAMB;
                pr.PHOTOPRESID = p.PHOTOPRESID;
                pr.EMAILPRESID = p.EMAILPRESID;
                pr.TELPRESID = p.TELPRESID;
                pr.QUOTEPRESID = p.QUOTEPRESID;
                pr.PHOTO1 = p.PHOTO1;
                pr.MOTCLE1 = p.MOTCLE1;
                pr.PHOTO2 = p.PHOTO2;
                pr.MOTCLE2 = p.MOTCLE2;
                pr.PHOTO3 = p.PHOTO3;
                pr.MOTCLE3 = p.MOTCLE3;
                pr.DESCRIPTION = p.DESCRIPTION;
                pr.PDF = p.PDF;
                pr.STATUS = p.STATUS;
                pr.TYPECHAMBRE = p.TYPECHAMBRE;
                pr.PHOTO = p.PHOTO;
                    pr.NMPRESID = p.NMPRESID;
                    pr.CODEPARENT = p.CODEPARENT;
                    


                }
            }
        }

        public void afficherDetails(string code, Chambre_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CHAMBREs.Where(x => x.TYPECHAMBRE == code && x.PHOTO=="au poste").FirstOrDefault();
                if (p != null)
                {
                    pr.IDCHAMB = p.IDCHAMB;
                    pr.NMCHAMB = p.NMCHAMB;
                    pr.NBRECHAMB = p.NBRECHAMB;
                    pr.PHOTOPRESID = p.PHOTOPRESID;
                    pr.EMAILPRESID = p.EMAILPRESID;
                    pr.TELPRESID = p.TELPRESID;
                    pr.QUOTEPRESID = p.QUOTEPRESID;
                    pr.PHOTO1 = p.PHOTO1;
                    pr.MOTCLE1 = p.MOTCLE1;
                    pr.PHOTO2 = p.PHOTO2;
                    pr.MOTCLE2 = p.MOTCLE2;
                    pr.PHOTO3 = p.PHOTO3;
                    pr.MOTCLE3 = p.MOTCLE3;
                    pr.DESCRIPTION = p.DESCRIPTION;
                    pr.PDF = p.PDF;
                    pr.STATUS = p.STATUS;
                    pr.TYPECHAMBRE = p.TYPECHAMBRE;
                    pr.PHOTO = p.PHOTO;
                    pr.NMPRESID = p.NMPRESID;
                    pr.CODEPARENT = p.CODEPARENT;


                }

            }
        }
        public void afficherDetails(string code, int id, Chambre_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.CHAMBREs.Where(x => x.IDCHAMB == id && x.TYPECHAMBRE == code).FirstOrDefault();
                if (p != null)
                {
                    pr.IDCHAMB = p.IDCHAMB;
                    pr.NMCHAMB = p.NMCHAMB;
                    pr.NBRECHAMB = p.NBRECHAMB;
                    pr.PHOTOPRESID = p.PHOTOPRESID;
                    pr.EMAILPRESID = p.EMAILPRESID;
                    pr.TELPRESID = p.TELPRESID;
                    pr.QUOTEPRESID = p.QUOTEPRESID;
                    pr.PHOTO1 = p.PHOTO1;
                    pr.MOTCLE1 = p.MOTCLE1;
                    pr.PHOTO2 = p.PHOTO2;
                    pr.MOTCLE2 = p.MOTCLE2;
                    pr.PHOTO3 = p.PHOTO3;
                    pr.MOTCLE3 = p.MOTCLE3;
                    pr.DESCRIPTION = p.DESCRIPTION;
                    pr.PDF = p.PDF;
                    pr.STATUS = p.STATUS;
                    pr.TYPECHAMBRE = p.TYPECHAMBRE;
                    pr.PHOTO = p.PHOTO;
                    pr.NMPRESID = p.NMPRESID;
                    pr.CODEPARENT =p.CODEPARENT;


                }

            }
        }
        public void Chargement_GDV(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {
                var obj = (from p in con.CHAMBREs
                           where p.CODEPARENT == code 
                           select new
                           {
                               id = p.IDCHAMB,
                               NMCHAMB = p.NMCHAMB,
                               NBRECHAMB = p.NBRECHAMB,
                               PHOTOPRESID = p.PHOTOPRESID,
                               EMAILPRESID = p.EMAILPRESID,
                               TELPRESID = p.TELPRESID,
                               QUOTEPRESID = p.QUOTEPRESID,
                               PHOTO1 = p.PHOTO1,
                               MOTCLE1 = p.MOTCLE1,
                               PHOTO2 = p.PHOTO2,
                               MOTCLE2 = p.MOTCLE2,
                               PHOTO3 = p.PHOTO3,
                               MOTCLE3 = p.MOTCLE3,
                               DESCRIPTION=p.DESCRIPTION,
                               PDF = p.PDF,
                               STATUS = p.STATUS,
                               TYPECHAMBRE = p.TYPECHAMBRE,
                               PHOTO = p.PHOTO,
                               NMPRESID = p.NMPRESID,
                               CODEPARENT =p.CODEPARENT,
                Descript = p.DESCRIPTION.Substring(0, 50) + "...",

                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void Chargement_GDV(ListView GV_apv, string code,string cod,int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd==0)
                {
                    var obj = (from p in con.CHAMBREs
                               where p.CODEPARENT == code && p.PHOTO == cod && p.STATUS == "publié"
                               select new
                               {
                                   id = p.IDCHAMB,
                                   NMCHAMB = p.NMCHAMB,
                                   NBRECHAMB = p.NBRECHAMB,
                                   PHOTOPRESID = p.PHOTOPRESID,
                                   EMAILPRESID = p.EMAILPRESID,
                                   TELPRESID = p.TELPRESID,
                                   QUOTEPRESID = p.QUOTEPRESID,
                                   PHOTO1 = p.PHOTO1,
                                   MOTCLE1 = p.MOTCLE1,
                                   PHOTO2 = p.PHOTO2,
                                   MOTCLE2 = p.MOTCLE2,
                                   PHOTO3 = p.PHOTO3,
                                   MOTCLE3 = p.MOTCLE3,
                                   DESCRIPTION = p.DESCRIPTION,
                                   PDF = p.PDF,
                                   STATUS = p.STATUS,
                                   TYPECHAMBRE = p.TYPECHAMBRE,
                                   PHOTO = p.PHOTO,
                                   NMPRESID = p.NMPRESID,
                                   CODEPARENT = p.CODEPARENT,
                                   Descript = p.DESCRIPTION.Substring(0, 50) + "...",

                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
               else if (cd == 1)
                    {
                        var obj = (from p in con.CHAMBREs
                                   where p.CODEPARENT == code && p.STATUS == "publié"
                                   select new
                                   {
                                       id = p.IDCHAMB,
                                       NMCHAMB = p.NMCHAMB,
                                       NBRECHAMB = p.NBRECHAMB,
                                       PHOTOPRESID = p.PHOTOPRESID,
                                       EMAILPRESID = p.EMAILPRESID,
                                       TELPRESID = p.TELPRESID,
                                       QUOTEPRESID = p.QUOTEPRESID,
                                       PHOTO1 = p.PHOTO1,
                                       MOTCLE1 = p.MOTCLE1,
                                       PHOTO2 = p.PHOTO2,
                                       MOTCLE2 = p.MOTCLE2,
                                       PHOTO3 = p.PHOTO3,
                                       MOTCLE3 = p.MOTCLE3,
                                       DESCRIPTION = p.DESCRIPTION,
                                       PDF = p.PDF,
                                       STATUS = p.STATUS,
                                       TYPECHAMBRE = p.TYPECHAMBRE,
                                       PHOTO = p.PHOTO,
                                       NMPRESID = p.NMPRESID,
                                       CODEPARENT = p.CODEPARENT,
                                       Descript = p.DESCRIPTION.Substring(0, 50) + "...",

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
                var obj = (from p in con.CHAMBREs select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner la Chambre";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDCHAMB.ToString();
                        item.Text = data.NMCHAMB;
                        ddw.Items.Add(item);
                    }

                }

            }
        }

        public void chargerCat(DropDownList ddw, string str)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.CHAMBREs where p.TYPECHAMBRE == str select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner la Chambre";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.IDCHAMB.ToString();
                        item.Text = data.NMCHAMB;
                        ddw.Items.Add(item);
                    }

                }

            }
        }

        public int count(string code,string cd,int dc)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                if (dc==0)
                {
                    var b = (from l in con.CHAMBREs
                             where l.CODEPARENT == code
                             select l).Count();
                    n = b;
                }
                else if (dc==1)
                {
                    var b = (from l in con.CHAMBREs
                             where l.CODEPARENT == code && l.PHOTO==cd
                             select l).Count();
                    n = b;
                }
              
            }
            return n;
        }

        public int edit(Chambre_Class ad, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.CHAMBREs.Where(x => x.IDCHAMB == id).FirstOrDefault();

                //try
                //{
                    p.NMCHAMB = ad.NMCHAMB;
                    p.NBRECHAMB = ad.NBRECHAMB;
                    p.PHOTOPRESID = ad.PHOTOPRESID;
                    p.EMAILPRESID = ad.EMAILPRESID;
                    p.TELPRESID = ad.TELPRESID;
                    p.QUOTEPRESID = ad.QUOTEPRESID;
                    p.PHOTO1 = ad.PHOTO1;
                    p.MOTCLE1 = ad.MOTCLE1;
                    p.PHOTO2 = ad.PHOTO2;
                    p.MOTCLE2 = ad.MOTCLE2;
                    p.PHOTO3 = ad.PHOTO3;
                    p.MOTCLE3 = ad.MOTCLE3;
                    p.DESCRIPTION = ad.DESCRIPTION;
                    p.PDF = ad.PDF;
                    p.STATUS = ad.STATUS;
                    p.PHOTO = ad.PHOTO;
                    p.NMPRESID = ad.NMPRESID;
                   
                    if (con.SaveChanges() == 1)
                    {
                        con.CHAMBREs.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;

                //}
                //catch (Exception e)
                //{

                //}
             //   return msg;
            }

        }


        public void search(GridView GV_apv, string cd, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from p in con.CHAMBREs
                           where (p.NMCHAMB.Contains(code) || p.DESCRIPTION.Contains(code) || p.PHOTO.Contains(code)) && p.CODEPARENT==cd
                           select new
                           {
                               id = p.IDCHAMB,
                               NMCHAMB = p.NMCHAMB,
                               NBRECHAMB = p.NBRECHAMB,
                               PHOTOPRESID = p.PHOTOPRESID,
                               EMAILPRESID = p.EMAILPRESID,
                               TELPRESID = p.TELPRESID,
                               QUOTEPRESID = p.QUOTEPRESID,
                               PHOTO1 = p.PHOTO1,
                               MOTCLE1 = p.MOTCLE1,
                               PHOTO2 = p.PHOTO2,
                               MOTCLE2 = p.MOTCLE2,
                               PHOTO3 = p.PHOTO3,
                               MOTCLE3 = p.MOTCLE3,
                               DESCRIPTION = p.DESCRIPTION,
                               PDF = p.PDF,
                               STATUS = p.STATUS,
                               TYPECHAMBRE = p.TYPECHAMBRE,
                               PHOTO = p.PHOTO,
                               NMPRESID = p.NMPRESID,
                               CODEPARENT = p.CODEPARENT,
                               Descript = p.DESCRIPTION.Substring(0, 50) + "...",


                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void search(ListView GV_apv, string cd, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from p in con.CHAMBREs
                           where (p.NMCHAMB.Contains(code) || p.DESCRIPTION.Contains(code)) && p.CODEPARENT==cd && p.STATUS=="publié"
                           select new
                           {
                               id = p.IDCHAMB,
                               NMCHAMB = p.NMCHAMB,
                               NBRECHAMB = p.NBRECHAMB,
                               PHOTOPRESID = p.PHOTOPRESID,
                               EMAILPRESID = p.EMAILPRESID,
                               TELPRESID = p.TELPRESID,
                               QUOTEPRESID = p.QUOTEPRESID,
                               PHOTO1 = p.PHOTO1,
                               MOTCLE1 = p.MOTCLE1,
                               PHOTO2 = p.PHOTO2,
                               MOTCLE2 = p.MOTCLE2,
                               PHOTO3 = p.PHOTO3,
                               MOTCLE3 = p.MOTCLE3,
                               DESCRIPTION = p.DESCRIPTION,
                               PDF = p.PDF,
                               STATUS = p.STATUS,
                               TYPECHAMBRE = p.TYPECHAMBRE,
                               PHOTO = p.PHOTO,
                               NMPRESID = p.NMPRESID,
                               CODEPARENT = p.CODEPARENT,
                               Descript = p.DESCRIPTION.Substring(0, 50) + "...",


                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {

                p = con.CHAMBREs.Where(x => x.IDCHAMB == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.CHAMBREs.Attach(p);

                con.CHAMBREs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}