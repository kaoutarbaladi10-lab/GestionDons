using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GestionDons.Components;
using GestionDons.Data;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

public class MesActivitesView : UserControl
{
    private readonly Utilisateur utilisateurConnecte;
    private readonly TabControl tabControl = new();
    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color vertFonce = Color.FromArgb(27, 94, 32);
    private readonly Color grisBordure = Color.FromArgb(225, 230, 225);
    private readonly Color fondOnglet = Color.FromArgb(250, 253, 250);

    public MesActivitesView(Utilisateur user)
    {
        utilisateurConnecte = user;
        Dock = DockStyle.Fill;

        var fondPath = Path.Combine(AppContext.BaseDirectory, "Images", "fond_objet.png");
        if (File.Exists(fondPath))
        {
            BackgroundImage = Image.FromFile(fondPath);
            BackgroundImageLayout = ImageLayout.Stretch;
        }
        else
        {
            BackColor = Color.FromArgb(245, 250, 245);
        }

        ConstruireInterface();
    }

    private void ConstruireInterface()
    {
        // ===== TITRE =====
        var lblTitre = new Label
        {
            Text = "Mes Activités",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = vertFonce,
            Location = new Point(20, 15),
            Size = new Size(400, 38),
            AutoSize = false,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(lblTitre);

        // ===== BOUTON PUBLIER =====
        var btnPublier = new Button
        {
            Text = "➕ Publier un objet",
            Location = new Point(600, 15),
            Size = new Size(180, 38),
            BackColor = vertPrincipal,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnPublier.FlatAppearance.BorderSize = 0;
        btnPublier.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btnPublier.Width - 1, btnPublier.Height - 1), 16);
            using var fill = new SolidBrush(vertPrincipal);
            e.Graphics.FillPath(fill, path);
            TextRenderer.DrawText(e.Graphics, btnPublier.Text, btnPublier.Font,
                new Rectangle(0, 0, btnPublier.Width, btnPublier.Height), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        btnPublier.Click += (s, e) =>
        {
            if (FindForm() is MainForm main)
                main.OuvrirPage(new ItemFormView(main.UtilisateurConnecte, null,
                    () => main.OuvrirPage(new MesActivitesView(main.UtilisateurConnecte))));
        };
        Controls.Add(btnPublier);

        // ===== TAB CONTROL =====
        tabControl.Location = new Point(20, 65);
        tabControl.Size = new Size(780, 600);
        tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabControl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.Padding = new Point(18, 8);
        tabControl.DrawItem += TabControl_DrawItem;

        RechargerOnglets();
        Controls.Add(tabControl);
    }

    private void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
    {
        var tab = tabControl.TabPages[e.Index];
        var rect = tabControl.GetTabRect(e.Index);
        bool selected = tabControl.SelectedIndex == e.Index;

        using var bg = new SolidBrush(selected ? vertPrincipal : Color.FromArgb(235, 243, 235));
        e.Graphics.FillRectangle(bg, rect);

        TextRenderer.DrawText(e.Graphics, tab.Text, new Font("Segoe UI", 9.5f, FontStyle.Bold),
            rect, selected ? Color.White : vertFonce,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void RechargerOnglets()
    {
        tabControl.TabPages.Clear();
        tabControl.TabPages.Add(CreerOngletObjets());
        tabControl.TabPages.Add(CreerOngletDemandes());
        tabControl.TabPages.Add(CreerOngletEchanges());
    }

    // ================= ONGLET 1 : MES OBJETS =================
    private TabPage CreerOngletObjets()
    {
        var page = new TabPage("Mes objets") { BackColor = fondOnglet };

        var pnl = new FlowLayoutPanel
        {
            Location = new Point(0, 0),
            Size = new Size(760, 560),   // largeur fixe -> 3 cartes par ligne + scroll vertical
            AutoScroll = true,
            Padding = new Padding(10),
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = fondOnglet
        };

        using var db = new AppDbContext();
        var objets = db.Objets
            .Where(o => o.ProprietaireId == utilisateurConnecte.Id)
            .OrderByDescending(o => o.DatePublication)
            .ToList();

        if (objets.Count == 0)
        {
            pnl.Controls.Add(new Label
            {
                Text = "Vous n'avez publié aucun objet pour le moment.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Margin = new Padding(20)
            });
        }

        foreach (var obj in objets)
        {
            var conteneur = CreerConteneurCarte(220, 345);

            var card = new ItemCard(obj)
            {
                Location = new Point(2, 0),
                Size = new Size(215, 300)
            };
            card.OnClick += (o) =>
            {
                if (FindForm() is MainForm main)
                    main.OuvrirPage(new ItemDetailsView(o, main.UtilisateurConnecte,
                        onRetour: () => main.OuvrirPage(new MesActivitesView(main.UtilisateurConnecte)),
                        onModifier: () => main.OuvrirPage(new ItemFormView(main.UtilisateurConnecte, o))));
            };
            conteneur.Controls.Add(card);

            var btnModifier = CreerBoutonAction("Modifier", vertPrincipal, Color.White);
            btnModifier.Location = new Point(2, 305);
            btnModifier.Size = new Size(100, 32);
            btnModifier.Click += (s, e) =>
            {
                if (FindForm() is MainForm main)
                    main.OuvrirPage(new ItemFormView(main.UtilisateurConnecte, obj,
                        () => main.OuvrirPage(new MesActivitesView(main.UtilisateurConnecte))));
            };
            conteneur.Controls.Add(btnModifier);

            var btnSupprimer = CreerBoutonAction("Supprimer", Color.FromArgb(231, 76, 60), Color.White);
            btnSupprimer.Location = new Point(107, 305);
            btnSupprimer.Size = new Size(105, 32);
            btnSupprimer.Click += (s, e) => SupprimerObjet(obj);
            conteneur.Controls.Add(btnSupprimer);

            pnl.Controls.Add(conteneur);
        }

        page.Controls.Add(pnl);
        return page;
    }

    // ================= ONGLET 2 : MES DEMANDES =================
    private TabPage CreerOngletDemandes()
    {
        var page = new TabPage("Mes demandes") { BackColor = fondOnglet };
        var pnl = new FlowLayoutPanel
        {
            Location = new Point(0, 0),
            Size = new Size(760, 560),
            AutoScroll = true,
            Padding = new Padding(10),
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = fondOnglet
        };

        using var db = new AppDbContext();

        var demandesRecues = db.Demandes
            .Where(d => db.Objets.Any(o => o.Id == d.ObjetId && o.ProprietaireId == utilisateurConnecte.Id))
            .ToList();

        var demandesEnvoyees = db.Demandes
            .Where(d => d.DemandeurId == utilisateurConnecte.Id)
            .ToList();

        if (demandesRecues.Count == 0 && demandesEnvoyees.Count == 0)
        {
            pnl.Controls.Add(new Label
            {
                Text = "Aucune demande pour le moment.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Margin = new Padding(20)
            });
        }

        foreach (var d in demandesRecues)
            pnl.Controls.Add(CreerCarteDemande(d, true, db));

        foreach (var d in demandesEnvoyees)
            pnl.Controls.Add(CreerCarteDemande(d, false, db));

        page.Controls.Add(pnl);
        return page;
    }

    private Panel CreerCarteDemande(Demande d, bool recue, AppDbContext db)
    {
        var objet = db.Objets.Find(d.ObjetId);
        var demandeur = db.Utilisateurs.Find(d.DemandeurId);

        var pnl = new Panel
        {
            Size = new Size(410, 140),
            BackColor = Color.White,
            Margin = new Padding(10)
        };
        pnl.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 14);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };

        var bandeau = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(6, pnl.Height),
            BackColor = d.Statut == "Acceptée" ? vertPrincipal :
                        d.Statut == "Refusée" ? Color.FromArgb(231, 76, 60) : Color.FromArgb(243, 156, 18)
        };
        pnl.Controls.Add(bandeau);

        pnl.Controls.Add(new Label
        {
            Text = objet?.Titre ?? "Objet supprimé",
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 40, 30),
            Location = new Point(18, 12),
            Size = new Size(260, 24),
            BackColor = Color.Transparent
        });

        pnl.Controls.Add(new Label
        {
            Text = recue
                ? $"👤 Demandeur : {demandeur?.Nom ?? "Inconnu"}"
                : $"👤 Propriétaire : {objet?.Proprietaire?.Nom ?? "Inconnu"}",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(90, 100, 90),
            Location = new Point(18, 40),
            Size = new Size(300, 20),
            BackColor = Color.Transparent
        });

        pnl.Controls.Add(new Label
        {
            Text = $"📅 {d.DateDemande:dd/MM/yyyy}",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.Gray,
            Location = new Point(18, 62),
            Size = new Size(200, 18),
            BackColor = Color.Transparent
        });

        var badge = new StatusBadge(d.Statut)
        {
            Location = new Point(300, 12),
            Size = new Size(95, 24)
        };
        pnl.Controls.Add(badge);

        if (recue && d.Statut == "En attente")
        {
            var btnAccepter = CreerBoutonAction("Accepter", vertPrincipal, Color.White);
            btnAccepter.Location = new Point(18, 92);
            btnAccepter.Size = new Size(110, 34);
            btnAccepter.Click += (s, e) =>
            {
                using var db2 = new AppDbContext();
                var demande = db2.Demandes.Find(d.Id);
                if (demande != null)
                {
                    demande.Statut = "Acceptée";
                    var obj = db2.Objets.Find(demande.ObjetId);
                    if (obj != null) obj.Statut = "Réservé";
                    db2.SaveChanges();
                }
                RechargerOnglets();
            };
            pnl.Controls.Add(btnAccepter);

            var btnRefuser = CreerBoutonAction("Refuser", Color.FromArgb(231, 76, 60), Color.White);
            btnRefuser.Location = new Point(136, 92);
            btnRefuser.Size = new Size(110, 34);
            btnRefuser.Click += (s, e) =>
            {
                using var db2 = new AppDbContext();
                var demande = db2.Demandes.Find(d.Id);
                if (demande != null)
                {
                    demande.Statut = "Refusée";
                    db2.SaveChanges();
                }
                RechargerOnglets();
            };
            pnl.Controls.Add(btnRefuser);
        }

        return pnl;
    }

    // ================= ONGLET 3 : MES ÉCHANGES =================
    private TabPage CreerOngletEchanges()
    {
        var page = new TabPage("Mes échanges") { BackColor = fondOnglet };
        var pnl = new FlowLayoutPanel
        {
            Location = new Point(0, 0),
            Size = new Size(760, 560),
            AutoScroll = true,
            Padding = new Padding(10),
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = fondOnglet
        };

        using var db = new AppDbContext();
        // --- INSERTION AUTO D'UN ÉCHANGE DE TEST SI LA TABLE EST VIDE ---
if (!db.Echanges.Any())
{
    var objets = db.Objets.Take(2).ToList();
    if (objets.Count >= 2)
    {
        db.Echanges.Add(new Echange
        {
            ObjetProposeId = objets[0].Id,
            ObjetDemandeId = objets[1].Id,
            UtilisateurId = utilisateurConnecte.Id,
            Statut = "En négociation",
            DateCreation = DateTime.Now
        });
        db.SaveChanges();
    }
}
// ----------------------------------------------------------------
        var echanges = db.Echanges
            .Where(e => e.UtilisateurId == utilisateurConnecte.Id)
            .ToList();

        if (echanges.Count == 0)
        {
            pnl.Controls.Add(new Label
            {
                Text = "Aucun échange pour le moment.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                AutoSize = true,
                Margin = new Padding(20)
            });
        }

        foreach (var e in echanges)
        {
            var pnlE = new Panel
            {
                Size = new Size(410, 140),
                BackColor = Color.White,
                Margin = new Padding(10)
            };
            pnlE.Paint += (s, ev) =>
            {
                ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnlE.Width - 1, pnlE.Height - 1), 14);
                using var pen = new Pen(grisBordure, 1.2f);
                ev.Graphics.DrawPath(pen, path);
            };

            var objPropose = db.Objets.Find(e.ObjetProposeId);
            var objDemande = db.Objets.Find(e.ObjetDemandeId);

            pnlE.Controls.Add(new Label
            {
                Text = $"Échange #{e.Id}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 40, 30),
                Location = new Point(16, 12),
                Size = new Size(200, 24),
                BackColor = Color.Transparent
            });

            pnlE.Controls.Add(new Label
            {
                Text = $"🔄 {objPropose?.Titre ?? "?"}  ⇄  {objDemande?.Titre ?? "?"}",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(80, 90, 80),
                Location = new Point(16, 42),
                Size = new Size(380, 22),
                BackColor = Color.Transparent
            });

            var badge = new StatusBadge(e.Statut)
            {
                Location = new Point(300, 12),
                Size = new Size(95, 24)
            };
            pnlE.Controls.Add(badge);

            if (e.Statut == "En négociation")
            {
                var btnConfirmer = CreerBoutonAction("Confirmer", vertPrincipal, Color.White);
                btnConfirmer.Location = new Point(16, 92);
                btnConfirmer.Size = new Size(120, 34);
                btnConfirmer.Click += (s, ev) =>
                {
                    using var db2 = new AppDbContext();
                    var ech = db2.Echanges.Find(e.Id);
                    if (ech != null)
                    {
                        ech.Statut = "Terminé";
                        var objP = db2.Objets.Find(ech.ObjetProposeId);
                        var objD = db2.Objets.Find(ech.ObjetDemandeId);
                        if (objP != null) objP.Statut = "Donné";
                        if (objD != null) objD.Statut = "Donné";
                        db2.SaveChanges();
                    }
                    RechargerOnglets();
                };
                pnlE.Controls.Add(btnConfirmer);

                var btnAnnuler = CreerBoutonAction("Annuler", Color.FromArgb(231, 76, 60), Color.White);
                btnAnnuler.Location = new Point(144, 92);
                btnAnnuler.Size = new Size(120, 34);
                btnAnnuler.Click += (s, ev) =>
                {
                    using var db2 = new AppDbContext();
                    var ech = db2.Echanges.Find(e.Id);
                    if (ech != null)
                    {
                        ech.Statut = "Annulé";
                        db2.SaveChanges();
                    }
                    RechargerOnglets();
                };
                pnlE.Controls.Add(btnAnnuler);
            }

            pnl.Controls.Add(pnlE);
        }

        page.Controls.Add(pnl);
        return page;
    }

    // ================= HELPERS =================
    private Panel CreerConteneurCarte(int w, int h)
    {
        var pnl = new Panel
        {
            Size = new Size(w, h),
            BackColor = Color.Transparent,
            Margin = new Padding(5)
        };
        return pnl;
    }

    private void SupprimerObjet(Objet obj)
    {
        var res = MessageBox.Show($"Supprimer définitivement \"{obj.Titre}\" ?",
            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (res != DialogResult.Yes) return;

        using var db = new AppDbContext();

        var demandesLiees = db.Demandes.Where(d => d.ObjetId == obj.Id).ToList();
        if (demandesLiees.Count > 0)
            db.Demandes.RemoveRange(demandesLiees);

        var objetDb = db.Objets.Find(obj.Id);
        if (objetDb != null)
            db.Objets.Remove(objetDb);

        db.SaveChanges();
        RechargerOnglets();
    }

    private Button CreerBoutonAction(string texte, Color fond, Color texteColor)
    {
        var btn = new Button
        {
            Text = "",
            Tag = texte,
            BackColor = fond,
            ForeColor = texteColor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 14);
            using var fill = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(fill, path);
            TextRenderer.DrawText(e.Graphics, texte, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        return btn;
    }
}