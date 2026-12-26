using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GestionDons.Data;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

public class ItemDetailsView : UserControl
{
    private readonly Objet objet;
    private readonly Utilisateur utilisateurConnecte;
    private readonly Action onRetour;
    private readonly Action? onModifier;

    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color grisBordure = Color.FromArgb(220, 220, 220);

    public ItemDetailsView(Objet obj, Utilisateur user, Action? onRetour = null, Action? onModifier = null)
    {
        objet = obj;
        utilisateurConnecte = user;
        this.onRetour = onRetour ?? (() => { });
        this.onModifier = onModifier;

        var fondPath = Path.Combine(AppContext.BaseDirectory, "Images", "fond_objet.png");
        if (File.Exists(fondPath))
        {
            BackgroundImage = Image.FromFile(fondPath);
            BackgroundImageLayout = ImageLayout.Stretch;
        }
        else
        {
            BackColor = Color.White;
        }

        ConstruireInterface();
    }

    private void ConstruireInterface()
    {
        // --- En-tête ---
        var lblRetour = new Label
        {
            Text = "←",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 60, 60),
            BackColor = Color.Transparent,
            Location = new Point(18, 15),
            Size = new Size(35, 45),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        lblRetour.Click += (s, e) => onRetour();
        Controls.Add(lblRetour);

        var lblTitrePage = new Label
        {
            Text = "Détails de l'objet",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            Location = new Point(55, 15),
            Size = new Size(500, 45),
            UseMnemonic = false
        };
        Controls.Add(lblTitrePage);

        // ================= COLONNE GAUCHE : PHOTO =================
        int xG = 25;
        int yG = 80;
        int wG = 360;

        var pnlPhoto = new Panel
        {
            Location = new Point(xG, yG),
            Size = new Size(wG, 280),
            BackColor = Color.White
        };
        pnlPhoto.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnlPhoto.Width - 1, pnlPhoto.Height - 1), 14);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };

        var pic = new PictureBox
        {
            SizeMode = PictureBoxSizeMode.Zoom,
            Location = new Point(10, 10),
            Size = new Size(wG - 20, 260),
            BackColor = Color.White
        };
        if (!string.IsNullOrEmpty(objet.PhotoPath) && File.Exists(objet.PhotoPath))
            pic.Image = Image.FromFile(objet.PhotoPath);
        pnlPhoto.Controls.Add(pic);
        Controls.Add(pnlPhoto);

        // ================= COLONNE DROITE : INFOS =================
        int xD = 420;
        int yD = 80;
        int wD = 400;

        // Titre de l'objet (corrigé : AutoSize + UseMnemonic=false + décalage)
        var lblTitre = new Label
        {
            Text = objet.Titre,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(27, 94, 32),
            BackColor = Color.Transparent,
            Location = new Point(xD + 2, yD),
            AutoSize = true,
            UseMnemonic = false
        };
        Controls.Add(lblTitre);
        yD += 42;

        var lblDesc = new Label
        {
            Text = objet.Description,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(60, 60, 60),
            BackColor = Color.Transparent,
            Location = new Point(xD, yD),
            Size = new Size(wD, 80),
            UseMnemonic = false
        };
        Controls.Add(lblDesc);
        yD += 90;

        var lblBadges = new Label
        {
            Text = $"🏷 {objet.Categorie}    •    {objet.Etat}    •    {objet.TypeOffre}",
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            BackColor = Color.Transparent,
            Location = new Point(xD, yD),
            Size = new Size(wD, 25),
            UseMnemonic = false
        };
        Controls.Add(lblBadges);
        yD += 30;

        var lblVilleDate = new Label
        {
            Text = $"📍 {objet.Ville}    •    📅 {objet.DatePublication:dd/MM/yyyy}",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(90, 90, 90),
            BackColor = Color.Transparent,
            Location = new Point(xD, yD),
            Size = new Size(wD, 25),
            UseMnemonic = false
        };
        Controls.Add(lblVilleDate);
        yD += 45;

        // ================= CARTE PROPRIÉTAIRE =================
        using var db = new AppDbContext();
        var proprietaire = db.Utilisateurs.Find(objet.ProprietaireId);

        var pnlProprietaire = new Panel
        {
            Location = new Point(xD, yD),
            Size = new Size(wD, 160),
            BackColor = Color.FromArgb(245, 250, 245)
        };
        pnlProprietaire.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnlProprietaire.Width - 1, pnlProprietaire.Height - 1), 12);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };
        Controls.Add(pnlProprietaire);

        if (proprietaire != null)
        {
            // Nom du propriétaire (corrigé : AutoSize + UseMnemonic=false)
            var lblNomProp = new Label
            {
                Text = $"👤 {proprietaire.Nom}",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30),
                BackColor = Color.Transparent,
                Location = new Point(15, 12),
                AutoSize = true,
                UseMnemonic = false
            };
            pnlProprietaire.Controls.Add(lblNomProp);

            var lblEmail = new Label
            {
                Text = $"📧 {proprietaire.Email}",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(70, 70, 70),
                BackColor = Color.Transparent,
                Location = new Point(15, 45),
                Size = new Size(370, 22),
                UseMnemonic = false
            };
            pnlProprietaire.Controls.Add(lblEmail);

            string tel = string.IsNullOrWhiteSpace(objet.Telephone)
                ? proprietaire.Telephone
                : objet.Telephone;

            var lblTel = new Label
            {
                Text = $"📱 {tel}",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(70, 70, 70),
                BackColor = Color.Transparent,
                Location = new Point(15, 70),
                Size = new Size(370, 22),
                UseMnemonic = false
            };
            pnlProprietaire.Controls.Add(lblTel);

            var btnWhatsApp = CreerBoutonContact("📱 WhatsApp", Color.FromArgb(37, 211, 102));
            btnWhatsApp.Location = new Point(15, 105);
            btnWhatsApp.Click += (s, e) =>
            {
                string num = NettoyerTel(tel);
                OuvrirLien($"https://wa.me/{num}?text=Bonjour, je suis intéressé(e) par votre objet \"{objet.Titre}\"");
            };
            pnlProprietaire.Controls.Add(btnWhatsApp);

            var btnEmail = CreerBoutonContact("✉ Email", Color.FromArgb(52, 152, 219));
            btnEmail.Location = new Point(130, 105);
            btnEmail.Click += (s, e) =>
                OuvrirLien($"mailto:{proprietaire.Email}?subject=Demande pour \"{objet.Titre}\"");
            pnlProprietaire.Controls.Add(btnEmail);

            var btnAppeler = CreerBoutonContact("📞 Appeler", Color.FromArgb(100, 100, 100));
            btnAppeler.Location = new Point(245, 105);
            btnAppeler.Click += (s, e) => OuvrirLien($"tel:{tel}");
            pnlProprietaire.Controls.Add(btnAppeler);
        }

        yD += 180;

        // ================= BOUTONS D'ACTION =================
        bool estProprietaire = objet.ProprietaireId == utilisateurConnecte.Id;

        if (!estProprietaire)
        {
            var btnReserver = CreerBoutonAction("Réserver cet objet", vertPrincipal, Color.White);
            btnReserver.Location = new Point(xD, yD);
            btnReserver.Click += BtnReserver_Click;
            Controls.Add(btnReserver);

            // Bouton Proposer un échange (si l'objet accepte l'échange)
            if (objet.TypeOffre == "Échange" || objet.TypeOffre == "Les deux")
            {
                var btnEchange = CreerBoutonAction("🔄 Proposer un échange", Color.FromArgb(52, 152, 219), Color.White);
                btnEchange.Location = new Point(xD, yD + 52);
                btnEchange.Click += BtnProposerEchange_Click;
                Controls.Add(btnEchange);
            }
        }
        else
        {
            var lblProp = new Label
            {
                Text = "C'est votre propre objet.",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                Location = new Point(xD, yD + 10),
                Size = new Size(300, 25),
                UseMnemonic = false
            };
            Controls.Add(lblProp);

            if (onModifier != null)
            {
                var btnModifier = CreerBoutonAction("Modifier", vertPrincipal, Color.White);
                btnModifier.Location = new Point(xD, yD + 45);
                btnModifier.Click += (s, e) => onModifier();
                Controls.Add(btnModifier);
            }
        }
    }

    private Button CreerBoutonContact(string texte, Color couleur)
    {
        var btn = new Button
        {
            Text = texte,
            Size = new Size(105, 36),
            BackColor = couleur,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 16);
            using var fill = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(fill, path);
            TextRenderer.DrawText(e.Graphics, texte, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        return btn;
    }

    private Button CreerBoutonAction(string texte, Color fond, Color texteColor)
    {
        var btn = new Button
        {
            Text = "",
            Tag = texte,
            Size = new Size(220, 42),
            BackColor = fond,
            ForeColor = texteColor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 18);
            using var fill = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(fill, path);
            TextRenderer.DrawText(e.Graphics, texte, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        return btn;
    }

    private string NettoyerTel(string tel) =>
        tel.Replace("+", "").Replace(" ", "").Replace("-", "").Replace(".", "");

    private void OuvrirLien(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Impossible d'ouvrir le lien : " + ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnReserver_Click(object? sender, EventArgs e)
    {
        using var db = new AppDbContext();

        bool existe = db.Demandes.Any(d =>
            d.ObjetId == objet.Id &&
            d.DemandeurId == utilisateurConnecte.Id &&
            d.Statut == "En attente");

        if (existe)
        {
            MessageBox.Show("Vous avez déjà une demande en attente pour cet objet.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        db.Demandes.Add(new Demande
        {
            ObjetId = objet.Id,
            DemandeurId = utilisateurConnecte.Id,
            DateDemande = DateTime.Now,
            Statut = "En attente"
        });
        db.SaveChanges();

        MessageBox.Show("Demande de réservation envoyée !", "Succès",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnProposerEchange_Click(object? sender, EventArgs e)
    {
        using var db = new AppDbContext();

        var mesObjets = db.Objets
            .Where(o => o.ProprietaireId == utilisateurConnecte.Id && o.Statut == "Disponible")
            .ToList();

        if (mesObjets.Count == 0)
        {
            MessageBox.Show("Vous n'avez aucun objet disponible à proposer en échange.",
                "Aucun objet", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new Form
        {
            Text = "Choisir un objet à proposer",
            Size = new Size(400, 320),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.White
        };

        var lst = new ListBox
        {
            Location = new Point(15, 15),
            Size = new Size(355, 200),
            Font = new Font("Segoe UI", 10),
            DisplayMember = "Titre"
        };
        foreach (var o in mesObjets)
            lst.Items.Add(o);
        dlg.Controls.Add(lst);

        var btnOk = new Button
        {
            Text = "Proposer",
            Location = new Point(175, 230),
            Size = new Size(105, 35),
            BackColor = vertPrincipal,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            DialogResult = DialogResult.OK
        };
        btnOk.FlatAppearance.BorderSize = 0;
        dlg.Controls.Add(btnOk);

        var btnAnnuler = new Button
        {
            Text = "Annuler",
            Location = new Point(285, 230),
            Size = new Size(85, 35),
            BackColor = Color.FromArgb(230, 230, 230),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f),
            DialogResult = DialogResult.Cancel
        };
        btnAnnuler.FlatAppearance.BorderSize = 0;
        dlg.Controls.Add(btnAnnuler);

        if (dlg.ShowDialog() != DialogResult.OK || lst.SelectedItem is not Objet objetPropose)
            return;

        bool existe = db.Echanges.Any(ec =>
            ec.ObjetProposeId == objetPropose.Id &&
            ec.ObjetDemandeId == objet.Id &&
            ec.Statut == "En négociation");

        if (existe)
        {
            MessageBox.Show("Un échange est déjà en négociation pour ces objets.",
                "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        db.Echanges.Add(new Echange
        {
            ObjetProposeId = objetPropose.Id,
            ObjetDemandeId = objet.Id,
            UtilisateurId = utilisateurConnecte.Id,
            Statut = "En négociation",
            DateCreation = DateTime.Now
        });
        db.SaveChanges();

        MessageBox.Show("Proposition d'échange envoyée ! Retrouvez-la dans Mes Activités > Mes échanges.",
            "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}