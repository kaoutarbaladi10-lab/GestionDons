using GestionDons.Components;
using GestionDons.Models;

namespace GestionDons.Views;

public class MainForm : Form
{
    private readonly Panel pnlContenu = new();
    private readonly NavSidebar sidebar = new();

    private bool deconnexion;

    public Utilisateur UtilisateurConnecte { get; }

    public MainForm(Utilisateur user)
    {
        UtilisateurConnecte = user;

        Text = "DonsApp";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1150, 720);
        MinimumSize = new Size(1000, 650);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        pnlContenu.Dock = DockStyle.Fill;
        Controls.Add(pnlContenu);
        Controls.Add(sidebar);

        // Kaoutar
        sidebar.Ajouter("🏠", "Accueil", () => OuvrirPage(new DashboardView(user)));
        // Fayza
        sidebar.Ajouter("🔍", "Catalogue", () => OuvrirPage(new CatalogueView(user)));
        sidebar.Ajouter("📦", "Mes Activités", () => OuvrirPage(new MesActivitesView(user)));
        // Chaimae
        sidebar.Ajouter("➕", "Publier un objet", () => OuvrirPage(new ItemFormView(user, null, () =>
        {
            ReactiverAccueil();
            OuvrirPage(new DashboardView(user));
        })));
        // Kaoutar
        sidebar.Ajouter("👤", "Profil", () => OuvrirPage(new ProfilView(user)));

        // Ferme aussi la fenêtre de connexion cachée
        FormClosed += (s, e) => { if (!deconnexion) Application.Exit(); };

        ReactiverAccueil();
        OuvrirPage(new DashboardView(user));
    }

    public void OuvrirPage(UserControl page)
    {
        var anciennes = pnlContenu.Controls.Cast<Control>().ToList();
        pnlContenu.Controls.Clear();
        // Libère l'ancienne page après la fin de son événement en cours
        if (IsHandleCreated) BeginInvoke(() => anciennes.ForEach(c => c.Dispose()));
        page.Dock = DockStyle.Fill;
        pnlContenu.Controls.Add(page);
    }

    public void Deconnecter()
    {
        var login = Application.OpenForms.OfType<LoginView>().FirstOrDefault();
        if (login == null) return;
        deconnexion = true;
        ViderChamps(login);
        login.Show();
        Close();
    }

    // Efface l'email et le mot de passe saisis précédemment
    private static void ViderChamps(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is TextBox t) t.Clear();
            ViderChamps(c);
        }
    }

    public void ReactiverAccueil() => sidebar.Activer(0);
}
