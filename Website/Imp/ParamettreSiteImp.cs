using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Website.Imp
{
    public class ParamettreSiteImp : IParamettreSite
    {
        int msg, id;
        PARAMETTRESITE tp = new PARAMETTRESITE();
        public void afficherDetails(ParamettreSite_Class pr)
        {
            using (Connection con = new Connection())
            {
            
                tp = con.PARAMETTRESITEs.OrderByDescending(x => x.id_siteSetting).FirstOrDefault();
                if (tp!=null)
                {
                    pr.id_siteSetting = tp.id_siteSetting;
                    pr.photo_home = tp.photo_home;
                    pr.photo_home1 = tp.photo_home1;
                    pr.photo_home2 = tp.photo_home2;
                    pr.mes_home = tp.mes_home;
                    pr.mes_home1 = tp.mes_home1;
                    pr.mes_home2 = tp.mes_home2;

                    pr.photo_home3 = tp.photo_home3;
                    pr.photo_home4 = tp.photo_home4;
                    pr.photo_home5 = tp.photo_home5;
                    pr.photo_home6 = tp.photo_home6;
                    pr.photo_home7 = tp.photo_home7;
                    pr.photo_home8 = tp.photo_home8;
                    pr.mes_titr = tp.mes_titr;
                    pr.mes_titr1 = tp.mes_titr1;
                    pr.mes_titr2 = tp.mes_titr2;
                    pr.mes_titre = tp.mes_titre;
                    pr.mes_titre1 = tp.mes_titre1;
                    pr.mes_titre2 = tp.mes_titre2;
                    pr.mes_titl = tp.mes_titl;
                    pr.mes_titl1 = tp.mes_titl1;
                    pr.mes_titl2 = tp.mes_titl2;
                  
                    pr.photo_temoignage = tp.photo_temoignage;
                    pr.photo_programme = tp.photo_programme;
                    pr.photo_rapport = tp.photo_rapport;
                    pr.photo_contact = tp.photo_contact;
                 
                    pr.photo_about = tp.photo_about;
                    pr.photo_service = tp.photo_service;
                    pr.photo_equipe = tp.photo_equipe;
                    pr.photo_blog = tp.photo_blog;
                    pr.photo_publicite = tp.photo_publicite;
                    pr.mot_publicite = tp.mot_publicite;
                    pr.about_contexte = tp.about_contexte;
                    pr.about_contexte_photo = tp.about_contexte_photo;
                    pr.about_intervention = tp.about_intervention;
                    pr.about_intervention_photo = tp.about_intervention_photo;
                    pr.about_cible = tp.about_cible;
                    pr.about_cible_photo = tp.about_cible_photo;
                    pr.about_vision = tp.about_vision;
                    pr.about_vision_photo = tp.about_vision_photo;
                    pr.video_presentation = tp.video_presentation;
                    pr.chiffre_membre = tp.chiffre_membre;
                    pr.chiffre_persimpacte = tp.chiffre_persimpacte; 
                    pr.chiffre_anneexperience = tp.chiffre_anneexperience;

                    pr.question = tp.question;
                    pr.Titrerep = tp.Titrerep;
                    pr.rep = tp.rep;
                    pr.Photoquest = tp.Photoquest;
                    pr.question1 = tp.question1;
                    pr.Titrerep1 = tp.Titrerep1;
                    pr.rep1 = tp.rep1;
                    pr.Photoquest1 = tp.Photoquest1;
                    pr.question2 = tp.question2;
                    pr.Titrerep2 = tp.Titrerep2;
                    pr.rep2 = tp.rep2;
                    pr.Photoquest2 = tp.Photoquest2;
                    pr.question3 = tp.question3;
                    pr.Titrerep3 = tp.Titrerep3;
                    pr.rep3 = tp.rep3;
                    pr.Photoquest3 = tp.Photoquest3;
                    pr.question4 = tp.question4;
                    pr.Titrerep4 = tp.Titrerep4;
                    pr.rep4 = tp.rep4;
                    pr.Photoquest4 = tp.Photoquest4;

    }
             
              
            }
        }

        public int edit(ParamettreSite_Class tp, int id, string code)
        {
            using (Connection con = new Connection())
            {
                PARAMETTRESITE pr = new PARAMETTRESITE();

                pr = con.PARAMETTRESITEs.Where(x => x.id_siteSetting == id).FirstOrDefault();

                //try
                //{
                if (code == "para")
                {
                    pr.photo_home = tp.photo_home;
                    pr.photo_home1 = tp.photo_home1;
                    pr.photo_home2 = tp.photo_home2;
                 
                    pr.photo_home3 = tp.photo_home3;
                    pr.photo_home4 = tp.photo_home4;
                    pr.photo_home5 = tp.photo_home5;
                    pr.photo_home6 = tp.photo_home6;
                    pr.photo_home7 = tp.photo_home7;
                    pr.photo_home8 = tp.photo_home8;

                    pr.mes_home = tp.mes_home;
                    pr.mes_home1 = tp.mes_home1;
                    pr.mes_home2 = tp.mes_home2;
                    pr.mes_titr = tp.mes_titr;
                    pr.mes_titr1 = tp.mes_titr1;
                    pr.mes_titr2 = tp.mes_titr2;
                    pr.mes_titre = tp.mes_titre;
                    pr.mes_titre1 = tp.mes_titre1;
                    pr.mes_titre2 = tp.mes_titre2;
                    pr.mes_titl = tp.mes_titl;
                    pr.mes_titl1 = tp.mes_titl1;
                    pr.mes_titl2 = tp.mes_titl2;

                    pr.photo_temoignage = tp.photo_temoignage;
                    pr.photo_programme = tp.photo_programme;
                    pr.photo_rapport = tp.photo_rapport;
                    pr.photo_contact = tp.photo_contact;

                    pr.photo_about = tp.photo_about;
                    pr.photo_service = tp.photo_service;
                    pr.photo_equipe = tp.photo_equipe;
                    pr.photo_blog = tp.photo_blog;
                    pr.photo_publicite = tp.photo_publicite;
                    pr.video_presentation = tp.video_presentation;
                    pr.mot_publicite = tp.mot_publicite;

                    if (con.SaveChanges() == 1)
                    {
                        con.PARAMETTRESITEs.Add(pr);
                        con.Entry(pr).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;

                }
                else if (code == "rs")
                {
                    pr.about_contexte = tp.about_contexte;
                    pr.about_intervention = tp.about_intervention;
                    pr.about_cible = tp.about_cible;
                    pr.about_vision = tp.about_vision;
                    pr.about_contexte_photo = tp.about_contexte_photo;
                    pr.about_intervention_photo = tp.about_intervention_photo;
                    pr.about_cible_photo = tp.about_cible_photo;
                    pr.about_vision_photo = tp.about_vision_photo;
                    pr.chiffre_membre = tp.chiffre_membre;
                    pr.chiffre_persimpacte = tp.chiffre_persimpacte;
                    pr.chiffre_anneexperience = tp.chiffre_anneexperience;
                  

                    if (con.SaveChanges() == 1)
                    {
                        con.PARAMETTRESITEs.Add(pr);
                        con.Entry(pr).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }

                else if (code == "qst")
                {
                    pr.question = tp.question;
                    pr.Titrerep = tp.Titrerep;
                    pr.rep = tp.rep;
                    pr.Photoquest = tp.Photoquest;

                    pr.question1 = tp.question1;
                    pr.Titrerep1 = tp.Titrerep1;
                    pr.rep1 = tp.rep1;
                    pr.Photoquest1 = tp.Photoquest1;
                    pr.question2 = tp.question2;
                    pr.Titrerep2 = tp.Titrerep2;
                    pr.rep2 = tp.rep2;
                    pr.Photoquest2 = tp.Photoquest2;
                    pr.question3 = tp.question3;
                    pr.Titrerep3 = tp.Titrerep3;
                    pr.rep3 = tp.rep3;
                    pr.Photoquest3 = tp.Photoquest3;
                    pr.question4 = tp.question4;
                    pr.Titrerep4 = tp.Titrerep4;
                    pr.rep4 = tp.rep4;
                    pr.Photoquest4 = tp.Photoquest4;
                

                    if (con.SaveChanges() == 1)
                    {
                        con.PARAMETTRESITEs.Add(pr);
                        con.Entry(pr).State = EntityState.Modified;
                        return msg = 1;
                    }
                    else
                        return msg = 0;
                }
                else if (code == "hym")
                {
                    pr.question = tp.question;
                    pr.Titrerep = tp.Titrerep;
                    pr.rep = tp.rep;
                    pr.Photoquest = tp.Photoquest;

                   

                    if (con.SaveChanges() == 1)
                    {
                        con.PARAMETTRESITEs.Add(pr);
                        con.Entry(pr).State = EntityState.Modified;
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
                PARAMETTRESITE tp = new PARAMETTRESITE();
                tp = con.PARAMETTRESITEs.OrderByDescending(x => x.id_siteSetting).FirstOrDefault();
                id = Convert.ToInt32(tp.id_siteSetting);
            }
            return id;
        }
    }
}