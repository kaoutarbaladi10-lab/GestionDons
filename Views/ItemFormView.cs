using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using GestionDons.Data;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

public class ItemFormView : UserControl
{
    private readonly Utilisateur utilisateur;
    private readonly Objet? objetAModifier;
    private readonly Action onRetour;

    // Champs
    private readonly TextBox txtTitre = new();
    private readonly TextBox txtDescription = new();
    private readonly ComboBox cboCategorie = new();
    private readonly RadioButton rbNeuf = new();
    private readonly RadioButton rbBon = new();
    private readonly RadioButton rbUse = new();
    private readonly Button btnDon = new();
    private readonly Button btnEchange = new();
    private readonly Button btnLesDeux = new();
    private string typeOffreSelectionne = "Don";

    private readonly TextBox txtVille = new();
    private readonly TextBox txtTelephone = new();

    // Photos
    private readonly Panel pnlZonePhotos = new();
    private readonly FlowLayoutPanel pnlMiniatures = new();
    private readonly List<string> photosSelectionnees = new();

    // Boutons bas
    private readonly Button btnPublier = new();
    private readonly Button btnAnnuler = new();

    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color grisBordure = Color.FromArgb(220, 220, 220);

    public ItemFormView(Utilisateur user, Objet? objet = null, Action? onRetour = null)
    {
        utilisateur = user;
        objetAModifier = objet;
        this.onRetour = onRetour ?? (() => { });

        // --- Fond avec feuilles ---
        var fondPath = Path.Combine(AppContext.BaseDirectory, "Images", "fond_objet1.png");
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

        if (objetAModifier != null)
            RemplirPourModification();
    }

    private void ConstruireInterface()
    {
        // --- En-tête ---
        var lblRetour = new Label
        {
            Text = "←",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),  // aussi agrandi
            ForeColor = Color.FromArgb(60, 60, 60),
            BackColor = Color.Transparent,
            Location = new Point(18, 15),
            Size = new Size(35, 45),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand
        };
        lblRetour.Click += (s, e) =>
        {
            if (FindForm() is MainForm main)
            {
                main.OuvrirPage(new DashboardPlaceholder(main.UtilisateurConnecte));
                main.ReactiverAccueil();
            }
            else
            {
                onRetour();
            }
        };
        Controls.Add(lblRetour);

        var lblTitrePage = new Label
        {
            Text = objetAModifier == null ? "Publier un objet" : "Modifier l'objet",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),  // agrandi à 20
            ForeColor = Color.FromArgb(30, 30, 30),
            BackColor = Color.Transparent,
            Location = new Point(55, 15),   // remonté un peu pour compenser la hauteur
            Size = new Size(500, 45),       // plus large et plus haut
            TextAlign = ContentAlignment.MiddleLeft
        };
        Controls.Add(lblTitrePage);

        // ================= COLONNE GAUCHE =================
        int xG = 25;
        int yG = 70;
        int wG = 360;

        // Titre
        AjouterLabel("Titre de l'objet", xG, ref yG);
        CreerChampArrondi(this, txtTitre, xG, yG, wG, 38);
        txtTitre.PlaceholderText = "Vélo de ville";
        yG += 55;

        // Description
        AjouterLabel("Description", xG, ref yG);
        var pnlDesc = CreerConteneurArrondi(xG, yG, wG, 90);
        txtDescription.Multiline = true;
        txtDescription.BorderStyle = BorderStyle.None;
        txtDescription.BackColor = Color.White;
        txtDescription.Font = new Font("Segoe UI", 10);
        txtDescription.Location = new Point(10, 8);
        txtDescription.Size = new Size(wG - 20, 74);
        txtDescription.PlaceholderText = "Vélo en bon état, idéal pour la ville...";
        pnlDesc.Controls.Add(txtDescription);
        Controls.Add(pnlDesc);
        yG += 110;

        // Catégorie
        AjouterLabel("Catégorie", xG, ref yG);
        var pnlCat = CreerConteneurArrondi(xG, yG, wG, 40);
        cboCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategorie.FlatStyle = FlatStyle.Flat;
        cboCategorie.Font = new Font("Segoe UI", 10);
        cboCategorie.Items.AddRange(new object[] { "Vêtements", "Meubles", "Électronique", "Livres", "Jouets", "Sport", "Autres" });
        cboCategorie.SelectedIndex = 0;
        cboCategorie.Location = new Point(10, 7);
        cboCategorie.Width = wG - 20;
        pnlCat.Controls.Add(cboCategorie);
        Controls.Add(pnlCat);
        yG += 60;

        // État
        AjouterLabel("État", xG, ref yG);
        rbNeuf.Text = "Neuf";
        rbBon.Text = "Bon état";
        rbUse.Text = "Usé";
        rbBon.Checked = true;
        foreach (var rb in new[] { rbNeuf, rbBon, rbUse })
        {
            rb.Font = new Font("Segoe UI", 9.5f);
            rb.AutoSize = true;
            rb.BackColor = Color.Transparent;
            Controls.Add(rb);
        }
        rbNeuf.Location = new Point(xG, yG);
        rbBon.Location = new Point(xG + 85, yG);
        rbUse.Location = new Point(xG + 195, yG);
        yG += 45;

        // Type d'offre
        AjouterLabel("Type d'offre :", xG, ref yG);
        ConfigurerBoutonPilule(btnDon, "Don", xG, yG, true);
        btnDon.Click += (s, e) => SelectionnerTypeOffre("Don");

        ConfigurerBoutonPilule(btnEchange, "Échange", xG + 100, yG, false);
        btnEchange.Click += (s, e) => SelectionnerTypeOffre("Échange");

        ConfigurerBoutonPilule(btnLesDeux, "Les deux", xG + 215, yG, false);
        btnLesDeux.Click += (s, e) => SelectionnerTypeOffre("Les deux");

        Controls.AddRange(new Control[] { btnDon, btnEchange, btnLesDeux });
        yG += 55;

        // Ville (gauche)
        AjouterLabel("Localisation (Ville)", xG, ref yG);
        CreerChampArrondi(this, txtVille, xG, yG, wG, 38);
        txtVille.PlaceholderText = "Casablanca";
        yG += 60;

        // ================= COLONNE DROITE =================
        int xD = 420;
        int yD = 70;
        int wD = 360;

        AjouterLabel("Photos", xD, ref yD);

        // Zone de drop / clic pointillée
        pnlZonePhotos.Location = new Point(xD, yD);
        pnlZonePhotos.Size = new Size(wD, 120);
        pnlZonePhotos.BackColor = Color.FromArgb(250, 250, 250);
        pnlZonePhotos.Cursor = Cursors.Hand;
        pnlZonePhotos.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(180, 180, 180), 1.5f) { DashStyle = DashStyle.Dash };
            using var path = UiHelper.RoundedRect(new Rectangle(1, 1, pnlZonePhotos.Width - 3, pnlZonePhotos.Height - 3), 12);
            e.Graphics.DrawPath(pen, path);
        };
        pnlZonePhotos.Click += (s, e) => ChoisirPhotos();

        var lblIconeCam = new Label
        {
            Text = "📷",
            Font = new Font("Segoe UI Emoji", 22),
            ForeColor = Color.FromArgb(110, 110, 110),
            Dock = DockStyle.Top,
            Height = 45,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        lblIconeCam.Click += (s, e) => ChoisirPhotos();
        pnlZonePhotos.Controls.Add(lblIconeCam);

        var lblAjouter = new Label
        {
            Text = "Ajouter des photos\n(glisser-déposer)",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(90, 90, 90),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 48),
            Size = new Size(wD, 55),
            BackColor = Color.Transparent
        };
        lblAjouter.Click += (s, e) => ChoisirPhotos();
        pnlZonePhotos.Controls.Add(lblAjouter);

        Controls.Add(pnlZonePhotos);
        yD += 135;

        // Miniatures photos
        pnlMiniatures.Location = new Point(xD, yD);
        pnlMiniatures.Size = new Size(wD, 75);
        pnlMiniatures.BackColor = Color.White;
        pnlMiniatures.WrapContents = false;
        pnlMiniatures.AutoScroll = true;
        Controls.Add(pnlMiniatures);
        yD += 90;

        // ================= CONTACT (Téléphone / WhatsApp) =================
        AjouterLabel("Contact (Téléphone / WhatsApp)", xD, ref yD);

        var pnlContact = new Panel
        {
            Location = new Point(xD, yD),
            Size = new Size(wD, 55),
            BackColor = Color.FromArgb(228, 238, 228)
        };
        pnlContact.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnlContact.Width - 1, pnlContact.Height - 1), 12);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };

        var lblTelIcone = new Label
        {
            Text = "📱",
            Font = new Font("Segoe UI Emoji", 16),
            ForeColor = vertPrincipal,
            Location = new Point(10, 10),
            Size = new Size(30, 35),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        pnlContact.Controls.Add(lblTelIcone);

        txtTelephone.BorderStyle = BorderStyle.None;
        txtTelephone.Font = new Font("Segoe UI", 10);
        txtTelephone.BackColor = Color.FromArgb(228, 238, 228);
        txtTelephone.ForeColor = Color.FromArgb(50, 50, 50);
        txtTelephone.PlaceholderText = "+212 6 12 34 56 78";
        txtTelephone.Location = new Point(45, 16);
        txtTelephone.Width = wD - 55;
        pnlContact.Controls.Add(txtTelephone);

        Controls.Add(pnlContact);
        yD += 70;

        // ================= BOUTONS BAS =================
        int yBas = Math.Max(yG, yD) + 15;

        ConfigurerBoutonAction(btnPublier, objetAModifier == null ? "Publier" : "Enregistrer", true);
        btnPublier.Location = new Point(xD, yBas);
        btnPublier.Size = new Size(150, 42);
        btnPublier.Click += BtnPublier_Click;
        Controls.Add(btnPublier);

        ConfigurerBoutonAction(btnAnnuler, "Annuler", false);
        btnAnnuler.Location = new Point(xD + 170, yBas);
        btnAnnuler.Size = new Size(150, 42);
        btnAnnuler.Click += (s, e) => onRetour();
        Controls.Add(btnAnnuler);
    }

    private void AjouterLabel(string texte, int x, ref int y)
    {
        var lbl = new Label
        {
            Text = texte,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(50, 50, 50),
            BackColor = Color.Transparent,
            Location = new Point(x, y),
            Size = new Size(300, 22)
        };
        Controls.Add(lbl);
        y += 24;
    }

    private Panel CreerConteneurArrondi(int x, int y, int w, int h)
    {
        var pnl = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = Color.White
        };
        pnl.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 10);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };
        return pnl;
    }

    private void CreerChampArrondi(Control parent, TextBox txt, int x, int y, int w, int h)
    {
        var pnl = CreerConteneurArrondi(x, y, w, h);
        txt.BorderStyle = BorderStyle.None;
        txt.Font = new Font("Segoe UI", 10);
        txt.BackColor = Color.White;
        txt.Location = new Point(12, (h - txt.PreferredHeight) / 2);
        txt.Width = w - 24;
        pnl.Controls.Add(txt);
        parent.Controls.Add(pnl);
    }

    private void ConfigurerBoutonPilule(Button btn, string texte, int x, int y, bool actif)
    {
        btn.Text = "";
        btn.Tag = texte;
        btn.Location = new Point(x, y);
        btn.Size = new Size(90, 32);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = actif ? 0 : 1;
        btn.FlatAppearance.BorderColor = grisBordure;
        btn.BackColor = actif ? vertPrincipal : Color.White;
        btn.ForeColor = actif ? Color.White : Color.FromArgb(70, 70, 70);
        btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;

        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 16);
            using var fill = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(fill, path);
            if (!btn.BackColor.Equals(vertPrincipal))
            {
                using var pen = new Pen(grisBordure, 1);
                e.Graphics.DrawPath(pen, path);
            }
            TextRenderer.DrawText(e.Graphics, texte, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    private void ConfigurerBoutonAction(Button btn, string texte, bool primaire)
    {
        btn.Text = "";
        btn.Tag = texte;
        btn.BackColor = primaire ? vertPrincipal : Color.FromArgb(245, 245, 245);
        btn.ForeColor = primaire ? Color.White : Color.FromArgb(60, 60, 60);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;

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
    }

    private void SelectionnerTypeOffre(string type)
    {
        typeOffreSelectionne = type;

        var boutons = new[] { (btnDon, "Don"), (btnEchange, "Échange"), (btnLesDeux, "Les deux") };
        foreach (var (b, t) in boutons)
        {
            bool actif = t == type;
            b.BackColor = actif ? vertPrincipal : Color.White;
            b.ForeColor = actif ? Color.White : Color.FromArgb(70, 70, 70);
            b.Invalidate();
        }
    }

    private void ChoisirPhotos()
    {
        using var dlg = new OpenFileDialog
        {
            Multiselect = true,
            Filter = "Images|*.jpg;*.jpeg;*.png"
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            foreach (var fichier in dlg.FileNames)
            {
                if (photosSelectionnees.Count >= 5) break;
                photosSelectionnees.Add(fichier);
                AjouterMiniature(fichier);
            }
        }
    }

    private void AjouterMiniature(string chemin)
    {
        var pic = new PictureBox
        {
            Image = Image.FromFile(chemin),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(68, 68),
            Margin = new Padding(4),
            BorderStyle = BorderStyle.FixedSingle,
            Cursor = Cursors.Hand
        };
        pic.Click += (s, e) =>
        {
            photosSelectionnees.Remove(chemin);
            pnlMiniatures.Controls.Remove(pic);
            pic.Dispose();
        };
        pnlMiniatures.Controls.Add(pic);
    }

    private void RemplirPourModification()
    {
        if (objetAModifier == null) return;

        txtTitre.Text = objetAModifier.Titre;
        txtDescription.Text = objetAModifier.Description;
        cboCategorie.SelectedItem = objetAModifier.Categorie;
        rbNeuf.Checked = objetAModifier.Etat == "Neuf";
        rbBon.Checked = objetAModifier.Etat == "Bon état";
        rbUse.Checked = objetAModifier.Etat == "Usé";
        txtVille.Text = objetAModifier.Ville;
        txtTelephone.Text = objetAModifier.Telephone ?? "";

        SelectionnerTypeOffre(objetAModifier.TypeOffre);

        if (!string.IsNullOrEmpty(objetAModifier.PhotoPath) && File.Exists(objetAModifier.PhotoPath))
        {
            photosSelectionnees.Add(objetAModifier.PhotoPath);
            AjouterMiniature(objetAModifier.PhotoPath);
        }
    }

    private void BtnPublier_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitre.Text) ||
            string.IsNullOrWhiteSpace(txtDescription.Text) ||
            string.IsNullOrWhiteSpace(txtVille.Text))
        {
            MessageBox.Show("Titre, description et ville sont obligatoires.", "Champs manquants",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string etat = rbNeuf.Checked ? "Neuf" : rbBon.Checked ? "Bon état" : "Usé";
        string photoPath = photosSelectionnees.Count > 0 ? photosSelectionnees[0] : "";

        using var db = new AppDbContext();

        if (objetAModifier == null)
        {
            db.Objets.Add(new Objet
            {
                Titre = txtTitre.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Categorie = cboCategorie.Text,
                Etat = etat,
                TypeOffre = typeOffreSelectionne,
                Ville = txtVille.Text.Trim(),
                Telephone = txtTelephone.Text.Trim(),
                Statut = "Disponible",
                PhotoPath = photoPath,
                DatePublication = DateTime.Now,
                ProprietaireId = utilisateur.Id
            });
            MessageBox.Show("Objet publié avec succès !", "Succès");
        }
        else
        {
            var obj = db.Objets.Find(objetAModifier.Id);
            if (obj != null)
            {
                obj.Titre = txtTitre.Text.Trim();
                obj.Description = txtDescription.Text.Trim();
                obj.Categorie = cboCategorie.Text;
                obj.Etat = etat;
                obj.TypeOffre = typeOffreSelectionne;
                obj.Ville = txtVille.Text.Trim();
                obj.Telephone = txtTelephone.Text.Trim();
                obj.PhotoPath = photoPath;
                MessageBox.Show("Objet modifié avec succès !", "Succès");
            }
        }

        db.SaveChanges();
        onRetour();
    }
}