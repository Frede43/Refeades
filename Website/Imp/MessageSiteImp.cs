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
    public class MessageSiteImp : IMessageSite
    {
        int msg;
        message_site p = new message_site();
        public int addMessage(MessageSite_Class add)
        {
            using (Connection con = new Connection())
            {

                p.name_exp = add.name_exp;
                p.tel_exp = add.tel_exp;
                p.mail_exp = add.mail_exp;
                p.message = add.message;
                p.timestamp = add.timestamp;
                p.vied = add.vied;
                p.reply = add.reply;
                p.other = add.other;
                p.type_msg = add.type_msg;
                p.dateenvoie_msg = add.dateenvoie_msg;
                p.datevue_msg = add.datevue_msg;
                p.status_msg = add.status_msg;

                //try
                //{
                con.message_site.Add(p);
                if (con.SaveChanges() == 1)
                {
                    con.message_site.Add(p);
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

        public void afficherDetails(int code, MessageSite_Class pr, string mes, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                    p = con.message_site.Where(x => x.message_site_id == code).FirstOrDefault();

                if (p != null)
                {
                    pr.name_exp = p.name_exp;
                    pr.tel_exp = p.tel_exp;
                    pr.mail_exp = p.mail_exp;
                    pr.message = p.message;
                    pr.timestamp = p.timestamp;
                    pr.vied = p.vied;
                    pr.reply = p.reply;
                    pr.other = p.other;
                    pr.type_msg = p.type_msg;
                    pr.dateenvoie_msg = p.dateenvoie_msg;
                    pr.datevue_msg = p.datevue_msg;
                    pr.status_msg = p.status_msg;
                }

            }


        }

        public void afficherDetails(long v, MessageSite_Class pr)
        {
            using (Connection con = new Connection())
            {
                p = con.message_site.Where(x => x.message_site_id == v).FirstOrDefault();

                if (p != null)
                {
                    pr.name_exp = p.name_exp;
                   
                    pr.tel_exp = p.tel_exp;
                    pr.mail_exp = p.mail_exp;
                    pr.message = p.message;
                    pr.timestamp = p.timestamp;
                    pr.vied = p.vied;
                    pr.reply = p.reply;
                    pr.other = p.other;
                    pr.type_msg = p.type_msg;
                    pr.dateenvoie_msg = p.dateenvoie_msg;
                    pr.datevue_msg = p.datevue_msg;
                    pr.status_msg = p.status_msg;
                }
            }
        }

        public void Chargement_GDV(GridView GV_apv, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               select new
                               {

                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied =ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 1)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               // where ep.TYPEADRESSE == "personnel"
                               select new
                               {

                                   message_site_id = ep.message_site_id,
                                   name_exp = p.name_exp,
                                   tel_exp = p.tel_exp,
                                   mail_exp = p.mail_exp,
                                   message = p.message,
                                   timestamp = p.timestamp,
                                   vied = p.vied,
                                   reply = p.reply,
                                   other = p.other,
                                   type_msg = p.type_msg,
                                   dateenvoie_msg = p.dateenvoie_msg,
                                   datevue_msg = p.datevue_msg,
                                   status_msg = p.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 2)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               // where ep.TYPEADRESSE == "investisseur"
                               select new
                               {

                                   message_site_id = ep.message_site_id,
                                   name_exp = p.name_exp,
                                   tel_exp = p.tel_exp,
                                   mail_exp = p.mail_exp,
                                   message = p.message,
                                   timestamp = p.timestamp,
                                   vied = p.vied,
                                   reply = p.reply,
                                   other = p.other,
                                   type_msg = p.type_msg,
                                   dateenvoie_msg = p.dateenvoie_msg,
                                   datevue_msg = p.datevue_msg,
                                   status_msg = p.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }
                else if (cd == 3)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               select new
                               {

                                   message_site_id = ep.message_site_id,
                                   name_exp = p.name_exp,
                                   tel_exp = p.tel_exp,
                                   mail_exp = p.mail_exp,
                                   message = p.message,
                                   timestamp = p.timestamp,
                                   vied = p.vied,
                                   reply = p.reply,
                                   other = p.other,
                                   type_msg = p.type_msg,
                                   dateenvoie_msg = p.dateenvoie_msg,
                                   datevue_msg = p.datevue_msg,
                                   status_msg = p.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }


            }
        }

        public void Chargement_GDV(ListView GV_apv, string code, int cd)
        {
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               select new
                               {//deja utilise
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).Take(5).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();
                }

                else if (cd==1)
                {
                    var obj = (from ep in con.message_site
                               orderby ep.message_site_id descending
                               select new
                               {//deja utilise
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).Take(5).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
           
            }
        }
        public int count(string code, int cd)
        {
            int n = 0;
            using (Connection con = new Connection())
            {
                if (cd == 0)
                {
                    var b = (from l in con.message_site
                             select l).Count();
                    n = b;
                }
                else if (cd == 1)
                {

                    var b = (from l in con.message_site
                             where (l.tel_exp == code || l.mail_exp == code) || (l.type_msg == "group") && l.vied == "vu"
                             select l).Count();
                    n = b;
                }
                else if (cd == 2)
                {

                    var b = (from l in con.message_site
                             where l.mail_exp == code && l.vied == "no" || (l.type_msg == "group")
                             select l).Count();
                    n = b;
                }


            }
            return n;
        }

        public int edit(MessageSite_Class add, long id, int cd)
        {
            using (Connection con = new Connection())
            {
                p = con.message_site.Where(x => x.message_site_id == id).FirstOrDefault();

                try
                {
                    if (cd == 0)
                    {
                        p.name_exp = add.name_exp;
                        p.tel_exp = add.tel_exp;
                        p.mail_exp = add.mail_exp;
                        p.message = add.message;
                        p.timestamp = add.timestamp;
                        p.vied = add.vied;
                        p.reply = add.reply;
                        p.other = add.other;
                        p.type_msg = add.type_msg;
                        p.dateenvoie_msg = add.dateenvoie_msg;
                        p.datevue_msg = add.datevue_msg;
                        p.status_msg = add.status_msg;

                        if (con.SaveChanges() == 1)
                        {
                            con.message_site.Add(p);
                            con.Entry(p).State = EntityState.Modified;
                            return msg = 1;
                        }
                        else
                            return msg = 0;
                    }
                    else if (cd == 1)
                    {

                        p.vied = add.vied;
                        p.datevue_msg = add.datevue_msg;

                        if (con.SaveChanges() == 1)
                        {
                            con.message_site.Add(p);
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

        public void search(GridView GV_apv, string code, int cd)
        {
            using (Connection con = new Connection())
            {

                if (cd == 0)
                {
                    var obj = (from ep in con.message_site
                               where ( ep.message.Contains(code) || ep.vied.Contains(code) || ep.dateenvoie_msg.Contains(code) || ep.name_exp.Contains(code) || ep.tel_exp.Contains(code))
                               select new
                               {
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();


                }
                else if (cd == 1)
                {
                    var obj = (from ep in con.message_site
                               where (p.message.Contains(code) || p.vied.Contains(code))
                               orderby ep.message_site_id descending
                               select new
                               {
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();


                }
                else if (cd == 2)
                {
                    var obj = (from ep in con.message_site
                               where (p.message.Contains(code) || p.vied.Contains(code))
                               orderby ep.message_site_id descending
                               select new
                               {
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
                               }).ToList();

                    GV_apv.DataSource = obj;
                    GV_apv.DataBind();

                }
                else if (cd == 3)
                {
                    var obj = (from ep in con.message_site
                               where (p.message.Contains(code) || p.vied.Contains(code))
                               orderby ep.message_site_id descending
                               select new
                               {
                                   message_site_id = ep.message_site_id,
                                   name_exp = ep.name_exp,
                                   tel_exp = ep.tel_exp,
                                   mail_exp = ep.mail_exp,
                                   message = ep.message,
                                   timestamp = ep.timestamp,
                                   vied = ep.vied,
                                   reply = ep.reply,
                                   other = ep.other,
                                   type_msg = ep.type_msg,
                                   dateenvoie_msg = ep.dateenvoie_msg,
                                   datevue_msg = ep.datevue_msg,
                                   status_msg = ep.status_msg,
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
                p = con.message_site.Where(x => x.message_site_id == id).First();

                if (con.Entry(p).State == EntityState.Detached)
                    con.message_site.Attach(p);

                con.message_site.Remove(p);
                con.SaveChanges();

                return msg = 1;
            }
        }
    }
}