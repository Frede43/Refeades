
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
    public class CompanysettingImp : ICompanySetting
    {
        int msg, id;
        public void afficherDetails(CompanySetting_Class pr)
        {
            using (Connection con = new Connection())
            {
                COMPANYSETTING tp = con.COMPANYSETTINGs.OrderByDescending(x => x.id_companySetting).FirstOrDefault();

                if (tp == null)
                {
                    return;
                }

                pr.id_companySetting = tp.id_companySetting;
                pr.system_name = tp.system_name;
                pr.email_system = tp.email_system;
                pr.password = tp.password;
                pr.titre_system = tp.titre_system;
                pr.adresse = tp.adresse;
                pr.tel = tp.tel;
                pr.Idfcbk = tp.Idfcbk;
                pr.Idwhtsp = tp.Idwhtsp;
                pr.IdStragram = tp.IdStragram;
                pr.Idtwitter = tp.Idtwitter;
                pr.Idyoutube = tp.Idyoutube;
                pr.IdLinkedIn = tp.IdLinkedIn;

                pr.faq = tp.faq;
                pr.logo = tp.logo;
                pr.therme_condition = tp.therme_condition;
                pr.about = tp.about;
                pr.Footer_text = tp.Footer_text;
                pr.titre_categorie= tp.titre_categorie;



                pr.sceau = tp.sceau;
                pr.bp = tp.bp;
                pr.RC = tp.RC;
                pr.NIF = tp.NIF;
                pr.fax = tp.fax;
                pr.siteweb = tp.siteweb;

            }
        }

        public int edit(CompanySetting_Class tp, int id, string code)
        {
            using (Connection con = new Connection())
            {
                COMPANYSETTING pr = con.COMPANYSETTINGs.Where(x => x.id_companySetting == id).FirstOrDefault();

                // Vérification si l'enregistrement existe
                if (pr == null)
                {
                    return msg = 0;
                }

                //try
                //{
                if (code == "para")
                {
                    pr.system_name = tp.system_name;
                    pr.email_system = tp.email_system;
                    pr.password = tp.password;
                    pr.titre_system = tp.titre_system;
                    pr.adresse = tp.adresse;
                    pr.tel = tp.tel;
                    pr.about = tp.about;
                    pr.bp = tp.bp;
                    pr.RC = tp.RC;
                    pr.NIF = tp.NIF;
                    pr.fax = tp.fax;
                    pr.titre_categorie = tp.titre_categorie;//tva
                    pr.Idfcbk = tp.Idfcbk;
                    pr.Idwhtsp = tp.Idwhtsp;
                    pr.IdStragram = tp.IdStragram;
                    pr.Idtwitter = tp.Idtwitter;
                    pr.Idyoutube = tp.Idyoutube;
                    pr.siteweb = tp.siteweb;
                    pr.IdLinkedIn = tp.IdLinkedIn;
                    pr.logo = tp.logo;

                    con.Entry(pr).State = EntityState.Modified;
                    if (con.SaveChanges() == 1)
                    {
                        return msg = 1;
                    }
                    else
                        return msg = 0;

                }
                else if (code == "rs")
                {
                    pr.Idfcbk = tp.Idfcbk;
                    pr.Idwhtsp = tp.Idwhtsp;
                    pr.IdStragram = tp.IdStragram;
                    pr.Idtwitter = tp.Idtwitter;
                    pr.Idyoutube = tp.Idyoutube;
                    pr.siteweb = tp.siteweb;
                    pr.IdLinkedIn = tp.IdLinkedIn;

                    con.Entry(pr).State = EntityState.Modified;
                    if (con.SaveChanges() == 1)
                    {
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                else if (code == "nous")
                {
                    pr.about = tp.about;

                    con.Entry(pr).State = EntityState.Modified;
                    if (con.SaveChanges() == 1)
                    {
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                else if (code == "terme")
                {
                    pr.therme_condition = tp.therme_condition;
                    pr.faq = tp.faq;

                    con.Entry(pr).State = EntityState.Modified;
                    if (con.SaveChanges() == 1)
                    {
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }

                else if (code == "sceau")
                {
                    pr.sceau = tp.sceau;
                    pr.logo = tp.logo;
                    pr.therme_condition = tp.therme_condition;
                    pr.Footer_text = tp.Footer_text;

                    con.Entry(pr).State = EntityState.Modified;
                    if (con.SaveChanges() == 1)
                    {
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                //}
                //catch (Exception e)
                //{

                //}
                return msg;
            }
        }

        public int ID()
        {
            using (Connection con = new Connection())
            {
                COMPANYSETTING tp = con.COMPANYSETTINGs.OrderByDescending(x => x.id_companySetting).FirstOrDefault();

                if (tp != null)
                {
                    id = Convert.ToInt32(tp.id_companySetting);
                }
                else
                {
                    id = 0;
                }
            }
            return id;
        }
    }
}