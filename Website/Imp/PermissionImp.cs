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
    public class PermissionImp : IPermission
    {
        int msg;
        DroitAuxMenu p = new DroitAuxMenu();
        public int add(Permission_Class ad)
        {
            DroitAuxMenu p = new DroitAuxMenu();
            using (Connection con = new Connection())
            {
                //try
                //{
                    p.id_role = ad.id_role;
                p.Code_Menu = ad.Code_Menu;
                p.Access = ad.Access;
               
                    con.DroitAuxMenus.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.DroitAuxMenus.Add(p);
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                //}
                //catch (Exception e)
                //{

                //}


            }
            return msg;
        }

        public void afficherDetails(int code, Permission_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.DroitAuxMenus.Where(x => x.Rowid == code).FirstOrDefault();
                if (p!=null)
                {
                    pr.id_role = p.id_role;
                    pr.Rowid = p.Rowid;
                    pr.Code_Menu = p.Code_Menu;
                    pr.Access = p.Access;
                 
                }
               

            }
        }
        public void afficherDetails(int code,long menu, Permission_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.DroitAuxMenus.Where(x => x.id_role == code && x.Code_Menu==menu).FirstOrDefault();
                if (p!=null)
                {
                    pr.id_role = p.id_role;
                    pr.Rowid = p.Rowid;
                    pr.Code_Menu = p.Code_Menu;
                    pr.Access = p.Access;
                   
                }
               

            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.DroitAuxMenus
                           join m in con.MNUs on ep.Code_Menu equals m.Code_Menu
                           join r in con.roles on ep.id_role equals r.id_role
                           select new
                           {
                               Rowid = ep.Rowid,
                               id_role = ep.id_role,
                               Code_Menu = ep.Code_Menu,
                               Access = ep.Access,
                               nom_role = r.nom_role,
                               INTITULE_MENU = m.INTITULE_MENU,
                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }
        public void chargerPermiss(DropDownList ddw, int code)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = con.DroitAuxMenus.Where(x => x.id_role == code && x.Access == "ok").ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le Droit";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.Rowid.ToString();
                        item.Text = data.Rowid.ToString();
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
                var b = (from l in con.DroitAuxMenus
                         select l).Count();
                n = b;
            }
            return n;
        }
        public int count(int code, string menu)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                var b = (from l in con.DroitAuxMenus
                         join m in con.MNUs on l.Code_Menu equals m.Code_Menu
                         join r in con.roles on l.id_role equals r.id_role
                         where (l.id_role==code && m.INTITULE_MENU==menu && l.Access=="ON" )
                         select l).Count();
                n = b;
            }
            return n;
        }
        public int edit(int code, long menu, Permission_Class cl)
        {
            using (Connection con = new Connection())
            {
                p = con.DroitAuxMenus.Where(x => x.id_role == code && x.Code_Menu == menu ).FirstOrDefault();

                //try
                //{
                    p.Access = cl.Access;
                   
                    if (con.SaveChanges() == 1)
                    {
                        con.DroitAuxMenus.Add(p);
                        con.Entry(p).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                //}
                //catch (Exception e)
                //{

                //}
                return msg;
            }
        }

        public void search(GridView GV_apv, string code)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.DroitAuxMenus
                           join m in con.MNUs on ep.Code_Menu equals m.Code_Menu
                           join r in con.roles on ep.id_role equals r.id_role
                           where (m.INTITULE_MENU.Contains(code) || r.nom_role.Contains(code))
                           select new
                           {
                               Rowid = ep.Rowid,
                               id_role = ep.id_role,
                               Code_Menu = ep.Code_Menu,
                               Access = ep.Access,
                               nom_role = r.nom_role,
                               INTITULE_MENU = m.INTITULE_MENU,

                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {
                p = con.DroitAuxMenus.Where(x => x.Rowid == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.DroitAuxMenus.Attach(p);

                con.DroitAuxMenus.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}