using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using GestionDons.Data;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

// Chaimae :

public class LoginView : Form
{
    // Couleurs du thème
    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color grisBordure = Color.FromArgb(225, 225, 225);

    // Conteneurs principaux
    private readonly Panel pnlCarte = new();
    private readonly Panel pnlConnexion = new();
    private readonly Panel pnlInscription = new();
    private readonly Button btnTabConnexion = new();
    private readonly Button btnTabInscription = new();

    // Champs Connexion
    private readonly TextBox txtEmailCo = new();
    private readonly TextBox txtMdpCo = new();
    private readonly Button btnConnexion = new();

    // Champs Inscription
    private readonly TextBox txtNomInsc = new();
    private readonly TextBox txtVilleInsc = new();
    private readonly TextBox txtEmailInsc = new();
    private readonly TextBox txtMdpInsc = new();
    private readonly Button btnInscription = new();

    public LoginView()
    {
        Text = "DonsApp - Connexion";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(520, 620);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(520, 620);
        MaximumSize = new Size(520, 620);

        // --- Arrière-plan feuillage ---
        var bgPath = Path.Combine(AppContext.BaseDirectory, "Images", "background.png");
        if (File.Exists(bgPath))
        {
            BackgroundImage = Image.FromFile(bgPath);
            BackgroundImageLayout = ImageLayout.Stretch;
        }
        else
        {
            BackColor = Color.FromArgb(232, 245, 233);
        }

        ConstruireInterface();
        AfficherConnexion();
    }

    private void ConstruireInterface()
    {
        // --- Carte blanche centrale ---
        pnlCarte.BackColor = Color.White;
        pnlCarte.Size = new Size(380, 500);
        pnlCarte.Location = new Point((ClientSize.Width - pnlCarte.Width) / 2,
                                      (ClientSize.Height - pnlCarte.Height) / 2);
        pnlCarte.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(
                new Rectangle(0, 0, pnlCarte.Width - 1, pnlCarte.Height - 1), 20);
            pnlCarte.Region = new Region(path);
            using var pen = new Pen(Color.FromArgb(220, 240, 225), 1.2f);
            e.Graphics.DrawPath(pen, path);
        };
        Controls.Add(pnlCarte);

        // --- Logo ---
        var logoPath = Path.Combine(AppContext.BaseDirectory, "Images", "logo.png");
        if (File.Exists(logoPath))
        {
            var picLogo = new PictureBox
            {
                Image = Image.FromFile(logoPath),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(130, 85),
                Location = new Point((pnlCarte.Width - 130) / 2, 20)
            };
            pnlCarte.Controls.Add(picLogo);
        }
        else
        {
            var lblLogo = new Label
            {
                Text = "🌿 DonsApp",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 90, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(220, 50),
                Location = new Point((pnlCarte.Width - 220) / 2, 35)
            };
            pnlCarte.Controls.Add(lblLogo);
        }

        // --- Onglets ---
        ConfigurerOnglet(btnTabConnexion, "Connexion", 30, 125);
        btnTabConnexion.Click += (s, e) => AfficherConnexion();
        pnlCarte.Controls.Add(btnTabConnexion);

        ConfigurerOnglet(btnTabInscription, "Inscription", 205, 125);
        btnTabInscription.Click += (s, e) => AfficherInscription();
        pnlCarte.Controls.Add(btnTabInscription);

        // --- Panneau Connexion ---
        pnlConnexion.Location = new Point(25, 175);
        pnlConnexion.Size = new Size(330, 310);
        pnlConnexion.BackColor = Color.White;
        pnlCarte.Controls.Add(pnlConnexion);

        CreerChamp(pnlConnexion, "📧", txtEmailCo, "Adresse email", 0, false);
        CreerChamp(pnlConnexion, "🔒", txtMdpCo, "Mot de passe", 60, true);

        ConfigurerBouton(btnConnexion, "Se connecter", 0, 130);
        btnConnexion.Click += BtnConnexion_Click;
        pnlConnexion.Controls.Add(btnConnexion);

        var lnkMdpOublie = new LinkLabel
        {
            Text = "Mot de passe oublié ?",
            LinkColor = Color.FromArgb(46, 134, 193),
            Font = new Font("Segoe UI", 9),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(330, 22),
            Location = new Point(0, 185)
        };
        pnlConnexion.Controls.Add(lnkMdpOublie);

        var lblBas = new Label
        {
            Text = "Pas de compte ? S'inscrire",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(60, 60, 60),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(330, 22),
            Location = new Point(0, 255)
        };
        lblBas.Cursor = Cursors.Hand;
        lblBas.Click += (s, e) => AfficherInscription();
        pnlConnexion.Controls.Add(lblBas);

        // --- Panneau Inscription ---
        pnlInscription.Location = new Point(25, 175);
        pnlInscription.Size = new Size(330, 310);
        pnlInscription.BackColor = Color.White;
        pnlCarte.Controls.Add(pnlInscription);

        CreerChamp(pnlInscription, "👤", txtNomInsc, "Nom complet", 0, false);
        CreerChamp(pnlInscription, "📍", txtVilleInsc, "Ville", 60, false);
        CreerChamp(pnlInscription, "📧", txtEmailInsc, "Adresse email", 120, false);
        CreerChamp(pnlInscription, "🔒", txtMdpInsc, "Mot de passe", 180, true);

        ConfigurerBouton(btnInscription, "S'inscrire", 0, 240);
        btnInscription.Click += BtnInscription_Click;
        pnlInscription.Controls.Add(btnInscription);
    }

    private void ConfigurerOnglet(Button btn, string texte, int x, int y)
    {
        btn.Text = texte;
        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Color.Transparent;
        btn.SetBounds(x, y, 145, 36);
        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), 12);
            using var brush = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    private void ConfigurerBouton(Button btn, string texte, int x, int y)
    {
        btn.Text = texte;
        btn.BackColor = vertPrincipal;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btn.SetBounds(x, y, 330, 40);
        btn.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), 20);
            using var brush = new SolidBrush(btn.BackColor);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font,
                new Rectangle(0, 0, btn.Width, btn.Height), btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    private void CreerChamp(Control parent, string icone, TextBox txt, string placeholder, int y, bool estMotDePasse)
    {
        var pnl = new Panel
        {
            BackColor = Color.White,
            Size = new Size(330, 42),
            Location = new Point(0, y)
        };

        pnl.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 18);
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(grisBordure, 1.2f);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(pen, path);
        };

        var lblIcone = new Label
        {
            Text = icone,
            Font = new Font("Segoe UI Emoji", 11),
            Size = new Size(35, 42),
            Location = new Point(6, 0),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.White
        };
        pnl.Controls.Add(lblIcone);

        txt.BorderStyle = BorderStyle.None;
        txt.Font = new Font("Segoe UI", 10);
        txt.BackColor = Color.White;
        txt.ForeColor = Color.FromArgb(50, 50, 50);
        txt.Location = new Point(44, 11);
        txt.Width = estMotDePasse ? 230 : 270;
        txt.PlaceholderText = placeholder;
        if (estMotDePasse) txt.PasswordChar = '•';
        pnl.Controls.Add(txt);

        if (estMotDePasse)
        {
            var lblOeil = new Label
            {
                Text = "👁",
                Font = new Font("Segoe UI Emoji", 11),
                Size = new Size(35, 42),
                Location = new Point(290, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                BackColor = Color.White
            };
            lblOeil.Click += (s, e) =>
            {
                txt.PasswordChar = txt.PasswordChar == '\0' ? '•' : '\0';
            };
            pnl.Controls.Add(lblOeil);
        }

        parent.Controls.Add(pnl);
    }

    private void AfficherConnexion()
    {
        btnTabConnexion.BackColor = vertPrincipal;
        btnTabConnexion.ForeColor = Color.White;
        btnTabInscription.BackColor = Color.FromArgb(245, 245, 245);
        btnTabInscription.ForeColor = Color.FromArgb(90, 90, 90);
        btnTabConnexion.Invalidate();
        btnTabInscription.Invalidate();

        pnlConnexion.Visible = true;
        pnlInscription.Visible = false;
    }

    private void AfficherInscription()
    {
        btnTabInscription.BackColor = vertPrincipal;
        btnTabInscription.ForeColor = Color.White;
        btnTabConnexion.BackColor = Color.FromArgb(245, 245, 245);
        btnTabConnexion.ForeColor = Color.FromArgb(90, 90, 90);
        btnTabConnexion.Invalidate();
        btnTabInscription.Invalidate();

        pnlConnexion.Visible = false;
        pnlInscription.Visible = true;
    }

    private void BtnConnexion_Click(object? sender, EventArgs e)
    {
        string email = txtEmailCo.Text.Trim();
        string mdp = txtMdpCo.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
        {
            MessageBox.Show("Veuillez remplir l'email et le mot de passe.");
            return;
        }

        using var db = new AppDbContext();
        var user = db.Utilisateurs.FirstOrDefault(u => u.Email == email && u.MotDePasseHash == mdp);
        if (user != null && user.StatutCompte is "Suspendu" or "Banni")
        {
            MessageBox.Show($"Votre compte est {user.StatutCompte.ToLower()}. Contactez l'administrateur.");
        }
        else if (user != null)
        {
            var main = new MainForm(user);
            main.Show();
            this.Hide(); // cache la fenêtre de login
        }
        else
        {
            MessageBox.Show("Email ou mot de passe incorrect.");
        }
    }

    private void BtnInscription_Click(object? sender, EventArgs e)
    {
        string nom = txtNomInsc.Text.Trim();
        string ville = txtVilleInsc.Text.Trim();
        string email = txtEmailInsc.Text.Trim();
        string mdp = txtMdpInsc.Text;

        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
        {
            MessageBox.Show("Nom, email et mot de passe sont obligatoires.");
            return;
        }

        using var db = new AppDbContext();
        if (db.Utilisateurs.Any(u => u.Email == email))
        {
            MessageBox.Show("Cet email est déjà utilisé.");
            return;
        }

        db.Utilisateurs.Add(new Utilisateur
        {
            Nom = nom,
            Email = email,
            MotDePasseHash = mdp,
            Ville = ville,
            Telephone = "",
            Role = "Utilisateur",
            AfficherCoordonnees = true
        });
        db.SaveChanges();

        MessageBox.Show("Inscription réussie ! Vous pouvez vous connecter.");
        AfficherConnexion();
    }
}