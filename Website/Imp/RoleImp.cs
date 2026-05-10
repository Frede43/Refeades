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
    public class RoleImp :IRole
    {
        int msg;
        role p = new role();
        public int add(Role_Class add)
        {
            using (Connection con = new Connection())
            {
                p.nom_role = add.nom_role;
                try
                {
                    con.roles.Add(p);
                    if (con.SaveChanges() == 1)
                    {
                        con.roles.Add(p);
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

        public void afficherDetails(int code, Role_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.roles.Where(x => x.id_role == code).FirstOrDefault();
                pr.id_role = p.id_role;
                pr.nom_role = p.nom_role;

            }
        }
        public void afficherDetails(string code, Role_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.roles.Where(x => x.nom_role == code).FirstOrDefault();
                pr.id_role = p.id_role;
                pr.nom_role = p.nom_role;

            }
        }

        public void Chargement_GDV(GridView GV_apv)
        {
            using (Connection con = new Connection())
            {

                var obj = (from ep in con.roles
                           select new
                           {
                               id = ep.id_role,
                               nom_role = ep.nom_role,

                           }).ToList();

                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public void chargerRole(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.roles where p.nom_role!="Administrateur" select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le Role";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.id_role.ToString();
                        item.Text = data.nom_role;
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
        public void chargerRolePerm(DropDownList ddw)
        {
            ddw.Items.Clear();
            using (Connection con = new Connection())
            {
                var obj = (from p in con.roles select p).ToList();

                if (obj != null && obj.Count() > 0)
                {
                    ddw.Items.Clear();

                    ListItem item0 = new ListItem();
                    item0.Value = "-1";
                    item0.Text = "Selectionner le Role";
                    ddw.Items.Add(item0);

                    foreach (var data in obj)
                    {
                        ListItem item = new ListItem();
                        item.Value = data.id_role.ToString();
                        item.Text = data.nom_role;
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
                var b = (from l in con.roles
                         select l).Count();
                n = b;
            }
            return n;
        }

        public int edit(Role_Class cl, int id)
        {
            using (Connection con = new Connection())
            {
                p = con.roles.Where(x => x.id_role == id).FirstOrDefault();

                try
                {
                    p.nom_role = cl.nom_role;
                    if (con.SaveChanges() == 1)
                    {
                        con.roles.Add(p);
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

                var obj = (from ep in con.roles
                           where (ep.nom_role.Contains(code))
                           select new
                           {
                               id = ep.id_role,
                               nom_role = ep.nom_role,


                           }).ToList();


                GV_apv.DataSource = obj;
                GV_apv.DataBind();

            }

        }

        public int supprimer(int id)
        {
            using (Connection con = new Connection())
            {

                p = con.roles.Where(x => x.id_role == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.roles.Attach(p);

                con.roles.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}