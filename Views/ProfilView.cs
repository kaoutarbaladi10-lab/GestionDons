using GestionDons.Components;
using GestionDons.Data;
using GestionDons.Models;

namespace GestionDons.Views;

public class ProfilView : UserControl
{
    private readonly Utilisateur user;

    public ProfilView(Utilisateur utilisateur)
    {
        user = utilisateur;
        BackColor = Theme.Fond;
        Theme.AppliquerFond(this);

        var onglets = new TabControl
        {
            Dock = DockStyle.Fill, DrawMode = TabDrawMode.OwnerDrawFixed,
            Padding = new Point(30, 8), Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        onglets.DrawItem += (s, e) =>
        {
            var r = onglets.GetTabRect(e.Index);
            bool sel = onglets.SelectedIndex == e.Index;
            using var fond = new SolidBrush(sel ? Theme.Vert : Color.FromArgb(235, 243, 235));
            e.Graphics.FillRectangle(fond, r);
            TextRenderer.DrawText(e.Graphics, onglets.TabPages[e.Index].Text, e.Font, r,
                sel ? Color.White : Theme.VertFonce,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        onglets.TabPages.Add(OngletProfil());

        Controls.Add(onglets);
        Controls.Add(new TopBar("Mon profil", "Gérez vos informations et votre sécurité",
            "Se déconnecter", () =>
            {
                if (MessageBox.Show("Voulez-vous vous déconnecter ?", "DonsApp",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes
                    && FindForm() is MainForm main)
                    main.Deconnecter();
            }));
    }

    private static TextBox Champ(Control parent, string libelle, int y, string valeur = "", bool secret = false)
    {
        parent.Controls.Add(new Label
        {
            Text = libelle, AutoSize = true, Location = new Point(18, y),
            ForeColor = Color.DimGray, BackColor = Color.White
        });
        var t = new TextBox
        {
            Text = valeur, Location = new Point(18, y + 26), Width = 320,
            BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10.5f),
            UseSystemPasswordChar = secret
        };
        parent.Controls.Add(t);
        return t;
    }

    private TabPage OngletProfil()
    {
        var page = new TabPage("Mes informations") { BackColor = Theme.Fond, AutoScroll = true };
        Theme.AppliquerFond(page);

        var infos = Theme.Carte("Informations personnelles");
        infos.SetBounds(16, 16, 360, 414);
        var nom = Champ(infos, "Nom complet", 48, user.Nom);
        var email = Champ(infos, "Adresse email", 114, user.Email);
        var tel = Champ(infos, "Téléphone", 180, user.Telephone);
        var ville = Champ(infos, "Ville", 246, user.Ville);
        var coord = new CheckBox
        {
            Text = "Afficher mes coordonnées", Checked = user.AfficherCoordonnees,
            AutoSize = true, Location = new Point(18, 316), BackColor = Color.White
        };
        var enregistrer = Theme.Bouton("Enregistrer", Theme.Vert, 320);
        enregistrer.Location = new Point(18, 362);
        enregistrer.Click += (s, e) =>
        {
            string n = nom.Text.Trim(), m = email.Text.Trim();
            if (n == "" || !m.Contains('@')) { Info("Saisissez un nom et un email valide."); return; }
            using var db = new AppDbContext();
            if (db.Utilisateurs.Any(u => u.Email == m && u.Id != user.Id)) { Info("Cet email est déjà utilisé."); return; }
            var u = db.Utilisateurs.Find(user.Id);
            if (u == null) return;
            u.Nom = user.Nom = n;
            u.Email = user.Email = m;
            u.Telephone = user.Telephone = tel.Text.Trim();
            u.Ville = user.Ville = ville.Text.Trim();
            u.AfficherCoordonnees = user.AfficherCoordonnees = coord.Checked;
            db.SaveChanges();
            Info("Profil mis à jour.");
        };
        infos.Controls.Add(coord);
        infos.Controls.Add(enregistrer);

        var securite = Theme.Carte("Changer le mot de passe");
        securite.SetBounds(392, 16, 360, 314);
        var ancien = Champ(securite, "Mot de passe actuel", 48, secret: true);
        var nouveau = Champ(securite, "Nouveau mot de passe", 114, secret: true);
        var confirme = Champ(securite, "Confirmer le nouveau", 180, secret: true);
        var changer = Theme.Bouton("Changer le mot de passe", Theme.Vert, 320);
        changer.Location = new Point(18, 256);
        changer.Click += (s, e) =>
        {
            using var db = new AppDbContext();
            var u = db.Utilisateurs.Find(user.Id);
            if (u == null) return;
            if (ancien.Text != u.MotDePasseHash) { Info("Mot de passe actuel incorrect."); return; }
            if (nouveau.Text.Length < 6) { Info("Le nouveau mot de passe doit avoir au moins 6 caractères."); return; }
            if (nouveau.Text != confirme.Text) { Info("Les deux mots de passe ne correspondent pas."); return; }
            u.MotDePasseHash = user.MotDePasseHash = nouveau.Text;
            db.SaveChanges();
            ancien.Clear(); nouveau.Clear(); confirme.Clear();
            Info("Mot de passe modifié.");
        };
        securite.Controls.Add(changer);

        page.Controls.Add(infos);
        page.Controls.Add(securite);
        return page;
    }

    private static void Info(string message) => MessageBox.Show(message, "DonsApp");
}
