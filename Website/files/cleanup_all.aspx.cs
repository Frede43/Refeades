using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.UI;
using Website.Model;

namespace Website.files
{
    public partial class cleanup_all : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        private void LoadData()
        {
            LoadPartners();
            LoadPages();
        }

        private void LoadPartners()
        {
            using (Connection con = new Connection())
            {
                var partenaires = con.PARTENAIREs.ToList();
                string logosPath = Server.MapPath("~/files/patner/");

                var partnerData = new List<dynamic>();

                foreach (var p in partenaires)
                {
                    bool isValid = !string.IsNullOrEmpty(p.logo) && 
                                   p.logo != "No Image" &&
                                   p.logo.Trim().Length > 0;

                    if (isValid && File.Exists(Path.Combine(logosPath, p.logo)))
                    {
                        isValid = true;
                    }
                    else
                    {
                        isValid = false;
                    }

                    partnerData.Add(new
                    {
                        IDPART = p.IDPART,
                        PARTEN_name = p.PARTEN_name,
                        logo = string.IsNullOrEmpty(p.logo) ? "— (vide)" : p.logo,
                        IsValid = isValid,
                        PARTEN_name_Full = p.PARTEN_name
                    });
                }

                rptPartners.DataSource = partnerData;
                rptPartners.DataBind();

                int invalidCount = partnerData.Count(x => !(bool)x.IsValid);
                if (invalidCount > 0)
                {
                    lblPartnerResult.CssClass = "warning";
                    lblPartnerResult.Text = $"⚠ {invalidCount} partenaire(s) avec problème(s) trouvé(s).";
                }
                else
                {
                    lblPartnerResult.CssClass = "success";
                    lblPartnerResult.Text = "✓ Tous les partenaires sont valides.";
                }
            }
        }

        private void LoadPages()
        {
            using (Connection con = new Connection())
            {
                var pages = con.PARAMETTRESITEs.ToList();

                if (pages.Count > 0)
                {
                    lblPageResult.CssClass = "success";
                    lblPageResult.Text = $"✓ {pages.Count} page(s) de paramètres trouvée(s).";
                }
                else
                {
                    lblPageResult.CssClass = "warning";
                    lblPageResult.Text = "⚠ Aucune page de paramètres trouvée.";
                }
            }
        }

        protected void btnCleanupPartners_Click(object sender, EventArgs e)
        {
            using (Connection con = new Connection())
            {
                var partenaires = con.PARTENAIREs.ToList();
                string logosPath = Server.MapPath("~/files/patner/");
                int cleanedCount = 0;

                foreach (var p in partenaires)
                {
                    bool needsCleanup = string.IsNullOrEmpty(p.logo) || 
                                        p.logo == "No Image" ||
                                        p.logo.Trim().Length == 0;

                    if (!needsCleanup && !File.Exists(Path.Combine(logosPath, p.logo)))
                    {
                        needsCleanup = true;
                    }

                    if (needsCleanup)
                    {
                        p.logo = null;
                        con.Entry(p).State = System.Data.Entity.EntityState.Modified;
                        cleanedCount++;
                    }
                }

                if (cleanedCount > 0)
                {
                    con.SaveChanges();
                    lblPartnerResult.CssClass = "success";
                    lblPartnerResult.Text = $"✓ {cleanedCount} référence(s) de partenaire nettoyée(s) avec succès.";
                }
                else
                {
                    lblPartnerResult.CssClass = "success";
                    lblPartnerResult.Text = "✓ Aucun nettoyage nécessaire pour les partenaires.";
                }

                LoadData();
            }
        }

        protected void btnCleanupPages_Click(object sender, EventArgs e)
        {
            using (Connection con = new Connection())
            {
                var pages = con.PARAMETTRESITEs.ToList();
                int cleanedCount = 0;

                string[] imageFolders = new[] { "~/files/site/", "~/files/report/", "~/files/question/" };

                foreach (var page in pages)
                {
                    // Nettoyer les références aux fichiers vides
                    if (string.IsNullOrEmpty(page.photo_home)) page.photo_home = null;
                    if (string.IsNullOrEmpty(page.photo_home1)) page.photo_home1 = null;
                    if (string.IsNullOrEmpty(page.photo_home2)) page.photo_home2 = null;

                    con.Entry(page).State = System.Data.Entity.EntityState.Modified;
                    cleanedCount++;
                }

                if (cleanedCount > 0)
                {
                    con.SaveChanges();
                    lblPageResult.CssClass = "success";
                    lblPageResult.Text = $"✓ {cleanedCount} page(s) nettoyée(s) avec succès.";
                }

                LoadData();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
