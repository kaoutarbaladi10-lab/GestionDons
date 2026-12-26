using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

public class MainForm : Form
{
    private readonly Utilisateur utilisateurConnecte;
    private readonly Panel pnlSidebar = new();
    private readonly Panel pnlContenu = new();
    private Button? boutonActif;
    private Button? boutonAccueil;

    public Utilisateur UtilisateurConnecte => utilisateurConnecte;

    public MainForm(Utilisateur user)
    {
        utilisateurConnecte = user;

        Text = "DonsApp";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1150, 720);
        MinimumSize = new Size(1000, 650);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        ConstruireInterface();
        OuvrirPage(new DashboardPlaceholder(utilisateurConnecte));
    }

    private void ConstruireInterface()
    {
        // 1. Contenu central
        pnlContenu.Dock = DockStyle.Fill;
        pnlContenu.BackColor = Color.FromArgb(245, 247, 250);
        Controls.Add(pnlContenu);

        // 2. Sidebar
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Width = 230;
        pnlSidebar.BackColor = Color.White;
        pnlSidebar.Paint += (s, e) =>
        {
            using var pen = new Pen(Color.FromArgb(232, 236, 239), 1);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        };
        Controls.Add(pnlSidebar);

        ConstruireSidebar();
    }

    private void ConstruireSidebar()
    {
        // --- Logo centré et agrandi ---
        var logoPath = Path.Combine(AppContext.BaseDirectory, "Images", "logo.png");
        if (File.Exists(logoPath))
        {
            var pic = new PictureBox
            {
                Image = Image.FromFile(logoPath),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(180, 95),
                Location = new Point((pnlSidebar.Width - 180) / 2, 15),
                BackColor = Color.White
            };
            pnlSidebar.Controls.Add(pic);
        }

        // --- Boutons du menu agrandis et bien espacés ---
        int y = 125;
        const int x = 12;
        const int w = 206;
        const int h = 46;
        const int gap = 12;

        // Kaoutar :
        boutonAccueil = AjouterBoutonMenu("🏠", "Accueil", x, y, w, h, () =>
        {
            OuvrirPage(new DashboardPlaceholder(utilisateurConnecte));
        });
        y += h + gap;
        // Fayza :

        AjouterBoutonMenu("🔍", "Catalogue", x, y, w, h, () =>
        {
            OuvrirPage(new PlaceholderView("Catalogue (Fayza)"));
        });
        y += h + gap;

        AjouterBoutonMenu("📦", "Mes Activités", x, y, w, h, () =>
        {
            OuvrirPage(new PlaceholderView("Mes Activités (Fayza)"));
        });
        y += h + gap;

        // Chaimae :
        AjouterBoutonMenu("➕", "Publier un objet", x, y, w, h, () =>
        {
            OuvrirPage(new ItemFormView(utilisateurConnecte, null, () =>
            {
                ReactiverAccueil();
                OuvrirPage(new DashboardPlaceholder(utilisateurConnecte));
            }));
        });
        y += h + gap;

        // Kaoutar :

        AjouterBoutonMenu("👤", "Profil", x, y, w, h, () =>
        {
            OuvrirPage(new PlaceholderView("Profil (Kaoutar)"));
        });
        y += h + gap;
        // Chaimae :
        AjouterBoutonMenu("🧪", "Test Détails", x, y, w, h, () =>
        {
            using var db = new GestionDons.Data.AppDbContext();
            var obj = db.Objets.OrderByDescending(o => o.Id).FirstOrDefault();

            if (obj == null)
            {
                MessageBox.Show("Aucun objet en base. Publie d'abord un objet via 'Publier un objet'.",
                    "Aucun objet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OuvrirPage(new ItemDetailsView(obj, utilisateurConnecte,
                onRetour: () =>
                {
                    ReactiverAccueil();
                    OuvrirPage(new DashboardPlaceholder(utilisateurConnecte));
                },
                onModifier: () =>
                {
                    OuvrirPage(new ItemFormView(utilisateurConnecte, obj, () =>
                    {
                        ReactiverAccueil();
                        OuvrirPage(new DashboardPlaceholder(utilisateurConnecte));
                    }));
                }));
        });

        if (boutonAccueil != null) ActiverBouton(boutonAccueil);
    }

    private Button AjouterBoutonMenu(string icone, string texte, int x, int y, int w, int h, Action onClick)
    {
        var btn = new Button
        {
            Text = "",
            Location = new Point(x, y),
            Size = new Size(w, h),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;

        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (btn == boutonActif)
            {
                using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 10);
                using var brush = new SolidBrush(Color.FromArgb(167, 224, 178));
                e.Graphics.FillPath(brush, path);
            }

            Color couleurTexte = btn == boutonActif
                ? Color.FromArgb(27, 94, 32)
                : Color.FromArgb(70, 70, 70);

            using var fontIcone = new Font("Segoe UI Emoji", 12);
            TextRenderer.DrawText(e.Graphics, icone, fontIcone,
                new Rectangle(14, 0, 30, btn.Height),
                couleurTexte,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            using var fontTexte = new Font("Segoe UI", 10.5f, btn == boutonActif ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(e.Graphics, texte, fontTexte,
                new Rectangle(46, 0, btn.Width - 52, btn.Height),
                couleurTexte,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        };

        btn.Click += (s, e) =>
        {
            ActiverBouton(btn);
            onClick();
        };

        pnlSidebar.Controls.Add(btn);
        return btn;
    }

    private void ActiverBouton(Button btn)
    {
        boutonActif = btn;
        foreach (var b in pnlSidebar.Controls.OfType<Button>())
            b.Invalidate();
    }

    public void OuvrirPage(UserControl page)
    {
        pnlContenu.Controls.Clear();
        page.Dock = DockStyle.Fill;
        pnlContenu.Controls.Add(page);
    }

    public void ReactiverAccueil()
    {
        if (boutonAccueil != null)
            ActiverBouton(boutonAccueil);
    }
}

// --- Vues temporaires ---
public class PlaceholderView : UserControl
{
    public PlaceholderView(string titre)
    {
        BackColor = Color.White;
        Controls.Add(new Label
        {
            Text = titre,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(39, 174, 96),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        });
    }
}

public class DashboardPlaceholder : UserControl
{
    public DashboardPlaceholder(Utilisateur user)
    {
        BackColor = Color.White;
        Controls.Add(new Label
        {
            Text = $"Bonjour {user.Nom} 👋\n\nDashboard (à remplacer par Kaoutar)",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(39, 174, 96),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter
        });
    }
}