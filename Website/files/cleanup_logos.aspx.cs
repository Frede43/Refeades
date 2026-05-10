using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using Website.Model;

namespace Website.files
{
    public partial class cleanup_logos : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLogos();
            }
        }

        private void LoadLogos()
        {
            using (Connection con = new Connection())
            {
                var partenaires = con.PARTENAIREs.ToList();
                string logosPath = Server.MapPath("~/files/patner/");

                var logoData = new List<dynamic>();

                foreach (var p in partenaires)
                {
                    if (!string.IsNullOrEmpty(p.logo))
                    {
                        string filePath = Path.Combine(logosPath, p.logo);
                        bool fileExists = File.Exists(filePath);

                        logoData.Add(new
                        {
                            PARTEN_name = p.PARTEN_name,
                            logo = p.logo,
                            FileExists = fileExists,
                            IDPART = p.IDPART
                        });
                    }
                }

                rptLogos.DataSource = logoData;
                rptLogos.DataBind();

                int missingCount = logoData.Count(x => !(bool)x.FileExists);
                if (missingCount > 0)
                {
                    lblResult.CssClass = "warning";
                    lblResult.Text = $"⚠ {missingCount} logo(s) manquant(s) trouvé(s).";
                }
                else
                {
                    lblResult.CssClass = "success";
                    lblResult.Text = "✓ Tous les logos existent.";
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLogos();
        }

        protected void btnCleanup_Click(object sender, EventArgs e)
        {
            using (Connection con = new Connection())
            {
                var partenaires = con.PARTENAIREs.ToList();
                string logosPath = Server.MapPath("~/files/patner/");
                int cleanedCount = 0;

                foreach (var p in partenaires)
                {
                    if (!string.IsNullOrEmpty(p.logo))
                    {
                        string filePath = Path.Combine(logosPath, p.logo);
                        if (!File.Exists(filePath))
                        {
                            // Supprimer la référence au fichier manquant
                            p.logo = null;
                            con.Entry(p).State = System.Data.Entity.EntityState.Modified;
                            cleanedCount++;
                        }
                    }
                }

                if (cleanedCount > 0)
                {
                    con.SaveChanges();
                    lblResult.CssClass = "success";
                    lblResult.Text = $"✓ {cleanedCount} référence(s) nettoyée(s) avec succès.";
                }
                else
                {
                    lblResult.CssClass = "success";
                    lblResult.Text = "✓ Aucun nettoyage nécessaire.";
                }

                LoadLogos();
            }
        }
    }
}
