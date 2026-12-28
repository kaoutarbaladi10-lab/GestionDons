using System;
using System.Collections.Generic;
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

public class CatalogueView : UserControl
{
    private readonly Utilisateur utilisateurConnecte;
    private readonly AppDbContext db = new();

    private readonly TextBox txtRecherche = new();
    private readonly FlowLayoutPanel pnlCategories = new();
    private readonly FlowLayoutPanel pnlEtats = new();
    private readonly FlowLayoutPanel pnlTypes = new();
    private readonly TrackBar trkRayon = new();
    private readonly Label lblRayonValeur = new();
    private readonly Button btnGrille = new();
    private readonly Button btnCarte = new();
    private readonly FlowLayoutPanel pnlResultats = new();

    private readonly List<Button> boutonsCategories = new();
    private readonly List<Button> boutonsEtats = new();
    private readonly List<Button> boutonsTypes = new();

    private readonly HashSet<string> categoriesSelectionnees = new();
    private string etatSelectionne = "Tous";
    private string typeSelectionne = "Tous";
    private bool modeGrille = true;

    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color vertFonce = Color.FromArgb(27, 94, 32);
    private readonly Color grisBordure = Color.FromArgb(225, 230, 225);
    private readonly Color fondFiltre = Color.FromArgb(252, 255, 252);

    public CatalogueView(Utilisateur user)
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
        ChargerObjets();
    }

    private void ConstruireInterface()
    {
        // ===== BARRE DE RECHERCHE =====
        var pnlRecherche = CreerPanneauArrondi(15, 15, 480, 42, Color.White);
        pnlRecherche.Controls.Add(new Label
        {
            Text = "🔍",
            Font = new Font("Segoe UI Emoji", 11),
            Location = new Point(10, 8),
            Size = new Size(28, 26),
            BackColor = Color.White
        });

        txtRecherche.BorderStyle = BorderStyle.None;
        txtRecherche.Font = new Font("Segoe UI", 10.5f);
        txtRecherche.BackColor = Color.White;
        txtRecherche.PlaceholderText = "Rechercher un objet...";
        txtRecherche.Location = new Point(38, 11);
        txtRecherche.Width = 430;
        txtRecherche.TextChanged += (s, e) => ChargerObjets();
        pnlRecherche.Controls.Add(txtRecherche);
        Controls.Add(pnlRecherche);

        // ===== TOGGLE GRILLE / CARTE =====
        ConfigurerBoutonToggle(btnGrille, "▦ Grille", 680, 19, () => BasculerMode(true));
        ConfigurerBoutonToggle(btnCarte, "☰ Carte", 775, 19, () => BasculerMode(false));

        // ===== SIDEBAR FILTRES =====
        var pnlFiltres = CreerPanneauArrondi(15, 70, 205, 580, fondFiltre);

        int y = 14;
        pnlFiltres.Controls.Add(new Label
        {
            Text = "Filtres",
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = vertFonce,
            Location = new Point(14, y),
            AutoSize = true,
            BackColor = fondFiltre
        });
        y += 32;

        // Catégories
        AjouterTitreSection(pnlFiltres, "Catégories", ref y);
        pnlCategories.Location = new Point(8, y);
        pnlCategories.Size = new Size(190, 100);
        pnlCategories.BackColor = fondFiltre;
        pnlCategories.WrapContents = true;
        pnlFiltres.Controls.Add(pnlCategories);

        foreach (var cat in new[] { "Vêtements", "Meubles", "Électronique", "Livres", "Jouets" })
        {
            var btn = CreerPilule(cat, false);
            btn.Click += (s, e) => ToggleCategorie(cat, btn);
            boutonsCategories.Add(btn);
            pnlCategories.Controls.Add(btn);
        }
        y += 110;

        // État
        AjouterTitreSection(pnlFiltres, "État", ref y);
        pnlEtats.Location = new Point(8, y);
        pnlEtats.Size = new Size(190, 75);
        pnlEtats.BackColor = fondFiltre;
        pnlEtats.WrapContents = true;
        pnlFiltres.Controls.Add(pnlEtats);

        foreach (var etat in new[] { "Tous", "Neuf", "Bon état", "Usé" })
        {
            var btn = CreerPilule(etat, etat == "Tous");
            btn.Click += (s, e) => SelectionnerEtat(etat);
            boutonsEtats.Add(btn);
            pnlEtats.Controls.Add(btn);
        }
        y += 85;

        // Type d'offre
        AjouterTitreSection(pnlFiltres, "Type d'offre", ref y);
        pnlTypes.Location = new Point(8, y);
        pnlTypes.Size = new Size(190, 40);
        pnlTypes.BackColor = fondFiltre;
        pnlTypes.WrapContents = true;
        pnlFiltres.Controls.Add(pnlTypes);

        foreach (var type in new[] { "Tous", "Don", "Échange" })
        {
            var btn = CreerPilule(type, type == "Tous");
            btn.Click += (s, e) => SelectionnerType(type);
            boutonsTypes.Add(btn);
            pnlTypes.Controls.Add(btn);
        }
        y += 55;

        // Rayon
        AjouterTitreSection(pnlFiltres, "Rayon", ref y);
        trkRayon.Minimum = 0;
        trkRayon.Maximum = 50;
        trkRayon.Value = 10;
        trkRayon.TickFrequency = 10;
        trkRayon.Location = new Point(8, y);
        trkRayon.Width = 120;
        trkRayon.BackColor = fondFiltre;
        trkRayon.ValueChanged += (s, e) =>
        {
            lblRayonValeur.Text = $"{trkRayon.Value} km";
            ChargerObjets();
        };
        pnlFiltres.Controls.Add(trkRayon);

        lblRayonValeur.Text = "10 km";
        lblRayonValeur.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        lblRayonValeur.ForeColor = vertFonce;
        lblRayonValeur.Location = new Point(135, y + 10);
        lblRayonValeur.AutoSize = true;
        lblRayonValeur.BackColor = fondFiltre;
        pnlFiltres.Controls.Add(lblRayonValeur);

        Controls.Add(pnlFiltres);

        // ===== RÉSULTATS (prend tout l'espace restant) =====
        pnlResultats.Location = new Point(235, 70);
        pnlResultats.Size = new Size(660, 590);
        pnlResultats.AutoScroll = true;
        pnlResultats.BackColor = Color.FromArgb(250, 253, 250);
        pnlResultats.WrapContents = true;
        pnlResultats.FlowDirection = FlowDirection.LeftToRight;
        pnlResultats.Padding = new Padding(5);
        Controls.Add(pnlResultats);

        BasculerMode(true);
    }

    private Panel CreerPanneauArrondi(int x, int y, int w, int h, Color fond)
    {
        var pnl = new Panel
        {
            Location = new Point(x, y),
            Size = new Size(w, h),
            BackColor = fond
        };
        pnl.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
            pnl.Region = new Region(path);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        };
        return pnl;
    }

    private void AjouterTitreSection(Panel parent, string titre, ref int y)
    {
        parent.Controls.Add(new Label
        {
            Text = titre,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(60, 70, 60),
            Location = new Point(14, y),
            AutoSize = true,
            BackColor = fondFiltre
        });
        y += 22;
    }

    private Button CreerPilule(string texte, bool actif)
    {
        var btn = new Button
        {
            Text = texte,
            AutoSize = false,
            Height = 26,
            Width = Math.Max(50, texte.Length * 7 + 18),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8f, actif ? FontStyle.Bold : FontStyle.Regular),
            BackColor = actif ? vertPrincipal : Color.White,
            ForeColor = actif ? Color.White : Color.FromArgb(70, 70, 70),
            Margin = new Padding(3),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };

        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.BorderColor = fondFiltre;
        btn.FlatAppearance.MouseOverBackColor = btn.BackColor;
        btn.FlatAppearance.MouseDownBackColor = btn.BackColor;

        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(fondFiltre);

            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 13);
            using var fill = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(fill, path);

            if (!btn.BackColor.Equals(vertPrincipal))
            {
                using var pen = new Pen(Color.FromArgb(210, 215, 210), 1);
                e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        return btn;
    }

    private void ToggleCategorie(string cat, Button btn)
    {
        if (categoriesSelectionnees.Contains(cat))
        {
            categoriesSelectionnees.Remove(cat);
            MettreAJourStylePilule(btn, false);
        }
        else
        {
            categoriesSelectionnees.Add(cat);
            MettreAJourStylePilule(btn, true);
        }
        ChargerObjets();
    }

    private void SelectionnerEtat(string etat)
    {
        etatSelectionne = etat;
        for (int i = 0; i < boutonsEtats.Count; i++)
        {
            string texte = (i == 0) ? "Tous" : (i == 1 ? "Neuf" : (i == 2 ? "Bon état" : "Usé"));
            MettreAJourStylePilule(boutonsEtats[i], texte == etat);
        }
        ChargerObjets();
    }

    private void SelectionnerType(string type)
    {
        typeSelectionne = type;
        for (int i = 0; i < boutonsTypes.Count; i++)
        {
            string texte = (i == 0) ? "Tous" : (i == 1 ? "Don" : "Échange");
            MettreAJourStylePilule(boutonsTypes[i], texte == type);
        }
        ChargerObjets();
    }

    private void MettreAJourStylePilule(Button btn, bool actif)
    {
        btn.BackColor = actif ? vertPrincipal : Color.White;
        btn.ForeColor = actif ? Color.White : Color.FromArgb(70, 70, 70);
        btn.Font = new Font("Segoe UI", 8f, actif ? FontStyle.Bold : FontStyle.Regular);
        btn.Invalidate();
    }

    private void ConfigurerBoutonToggle(Button btn, string texte, int x, int y, Action onClick)
    {
        btn.Text = texte;
        btn.Location = new Point(x, y);
        btn.Size = new Size(90, 32);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        btn.Cursor = Cursors.Hand;
        btn.Click += (s, e) => onClick();
        Controls.Add(btn);
    }

    private void BasculerMode(bool grille)
    {
        modeGrille = grille;
        btnGrille.BackColor = grille ? vertPrincipal : Color.White;
        btnGrille.ForeColor = grille ? Color.White : Color.FromArgb(70, 70, 70);
        btnCarte.BackColor = !grille ? vertPrincipal : Color.White;
        btnCarte.ForeColor = !grille ? Color.White : Color.FromArgb(70, 70, 70);
        ChargerObjets();
    }

    private void ChargerObjets()
    {
        var query = db.Objets.AsQueryable();

        if (!string.IsNullOrWhiteSpace(txtRecherche.Text))
        {
            string t = txtRecherche.Text.Trim().ToLower();
            query = query.Where(o => o.Titre.ToLower().Contains(t) || o.Description.ToLower().Contains(t));
        }

        // ⚠️ On retire le filtre catégories de la requête SQL
        // if (categoriesSelectionnees.Count > 0)
        //     query = query.Where(o => categoriesSelectionnees.Contains(o.Categorie));

        if (etatSelectionne != "Tous")
            query = query.Where(o => o.Etat == etatSelectionne);

        if (typeSelectionne != "Tous")
            query = query.Where(o => o.TypeOffre == typeSelectionne);

        if (trkRayon.Value <= 10 && !string.IsNullOrWhiteSpace(utilisateurConnecte.Ville))
            query = query.Where(o => o.Ville == utilisateurConnecte.Ville);

        // Récupération des objets en mémoire
        var objets = query
            .OrderByDescending(o => o.DatePublication)
            .ToList();

        // ✅ Filtrage des catégories EN MÉMOIRE (C#), pas en SQL
        if (categoriesSelectionnees.Count > 0)
        {
            objets = objets
                .Where(o => categoriesSelectionnees.Contains(o.Categorie))
                .ToList();
        }

        pnlResultats.Controls.Clear();
        foreach (var obj in objets)
        {
            var card = new ItemCard(obj);
            card.OnClick += OuvrirDetails;

            if (!modeGrille)
                card.Size = new Size(630, 110);

            pnlResultats.Controls.Add(card);
        }
    }

    private void OuvrirDetails(Objet objet)
    {
        if (FindForm() is MainForm main)
        {
            main.OuvrirPage(new ItemDetailsView(objet, main.UtilisateurConnecte,
                onRetour: () => main.OuvrirPage(new CatalogueView(main.UtilisateurConnecte)),
                onModifier: () => main.OuvrirPage(new ItemFormView(main.UtilisateurConnecte, objet))));
        }
    }
}