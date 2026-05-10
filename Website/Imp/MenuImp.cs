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
    public class MenuImp : IMenu
    {
        int msg;
        MNU p = new MNU();
        public int add(Menu_Class ad)
        {
            using (Connection con = new Connection())
            {
                p.INTITULE_MENU = ad.INTITULE_MENU;
                p.Active = ad.Active;

                try
                {
                    con.MNUs.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.MNUs.Add(p);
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

        public void afficherDetails(int code, Menu_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.MNUs.Where(x => x.Code_Menu == code).FirstOrDefault();
                if (p!=null)
                {
                    pr.Code_Menu = p.Code_Menu;
                    pr.INTITULE_MENU = p.INTITULE_MENU;
                    pr.Image_Menu = p.Image_Menu;
                    pr.Code_Parent = p.Code_Parent;
                    pr.Url_Menu = p.Url_Menu;
                    pr.Active = p.Active;
                }
               

            }
        }
        public void afficherDetails(string code, Menu_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.MNUs.Where(x => x.INTITULE_MENU == code).FirstOrDefault();
                if (p!=null)
                {
                    pr.Code_Menu = p.Code_Menu;
                    pr.INTITULE_MENU = p.INTITULE_MENU;
                    pr.Image_Menu = p.Image_Menu;
                    pr.Code_Parent = p.Code_Parent;
                    pr.Url_Menu = p.Url_Menu;
                    pr.Active = p.Active;

                }
               

            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.MNUs
                           select new
                           {
                               id = ep.Code_Menu,
                               Code_Parent = ep.Code_Parent,
                               INTITULE_MENU = ep.INTITULE_MENU,
                               Image_Menu = ep.Image_Menu,
                               Url_Menu = ep.Url_Menu,
                              
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void chargerMenu(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.MNUs select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le Menu";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.Code_Menu.ToString();
                        item.Text = data.INTITULE_MENU  ;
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
                var b = (from l in con.MNUs
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(Menu_Class ad, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.MNUs.Where(x => x.Code_Menu == id).FirstOrDefault();

                try
                {
                    p.INTITULE_MENU = ad.INTITULE_MENU;
                    p.Active = ad.Active;

                    if (con.SaveChanges() == 1)
                    {
                        con.MNUs.Add(p);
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

                var obj = (from ep in con.MNUs
                           where (ep.INTITULE_MENU.Contains(code))
                           select new
                           {
                               id = ep.Code_Menu,
                               Code_Parent = ep.Code_Parent,
                               INTITULE_MENU = ep.INTITULE_MENU,
                               Image_Menu = ep.Image_Menu,
                               Url_Menu = ep.Url_Menu,

                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {

                p = con.MNUs.Where(x => x.Code_Menu == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.MNUs.Attach(p);

                con.MNUs.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}