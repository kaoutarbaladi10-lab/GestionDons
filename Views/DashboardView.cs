using System.Drawing.Drawing2D;
using GestionDons.Components;
using GestionDons.Data;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Views;

public class DashboardView : UserControl
{
    private static readonly Dictionary<string, double> Co2 = new()
    {
        ["Vêtements"] = 8, ["Meubles"] = 45, ["Électronique"] = 60,
        ["Livres"] = 1.5, ["Jouets"] = 4, ["Sport"] = 10, ["Autres"] = 5
    };

    private readonly Utilisateur user;
    private readonly StatCard[] cartes;
    private readonly List<(DateTime Date, string Icone, string Texte)> notifs = new();
    private readonly List<(string Icone, string Nom, bool Obtenu)> badges;
    private readonly List<(string Mois, int Total)> activite = new();
    private readonly int dons, echanges, autres;
    private Rectangle zoneAvatar, zoneVoirTout;

    public DashboardView(Utilisateur utilisateur)
    {
        user = utilisateur;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Fond;
        Theme.AppliquerFond(this);

        using var db = new AppDbContext();
        var tous = db.Objets.ToDictionary(o => o.Id);
        var miens = tous.Values.Where(o => o.ProprietaireId == user.Id).ToList();
        var demandes = db.Demandes.ToList();
        var trocs = db.Echanges.ToList();

        // Impact écologique
        var echanges_ids = trocs.Where(t => t.Statut == "Terminé")
            .SelectMany(t => new[] { t.ObjetProposeId, t.ObjetDemandeId }).ToHashSet();
        var donnes = miens.Where(o => o.Statut == "Donné").ToList();
        echanges = miens.Count(o => echanges_ids.Contains(o.Id));
        dons = donnes.Count(o => !echanges_ids.Contains(o.Id));
        autres = miens.Count - dons - echanges;
        double co2 = donnes.Sum(o => Co2.GetValueOrDefault(o.Categorie, 5));

        badges = new()
        {
            ("❤", "Premier don", donnes.Count >= 1),
            ("🌱", "100 kg sauvés", co2 >= 100),
            ("★", "Éco-héros", donnes.Count >= 10),
            ("📦", "Super partageur", miens.Count >= 20)
        };

        // Activité : publications, demandes et échanges des 6 derniers mois
        var dates = miens.Select(o => o.DatePublication)
            .Concat(demandes.Where(d => d.DemandeurId == user.Id).Select(d => d.DateDemande))
            .Concat(trocs.Where(t => t.UtilisateurId == user.Id).Select(t => t.DateCreation)).ToList();
        var fr = new System.Globalization.CultureInfo("fr-FR");
        for (int i = 5; i >= 0; i--)
        {
            var m = DateTime.Now.AddMonths(-i);
            activite.Add((m.ToString("MMM", fr), dates.Count(d => d.Year == m.Year && d.Month == m.Month)));
        }

        // Notifications
        string Titre(int id) => tous.TryGetValue(id, out var o) ? o.Titre : "objet supprimé";
        bool AMoi(int id) => tous.TryGetValue(id, out var o) && o.ProprietaireId == user.Id;
        foreach (var d in demandes)
        {
            if (AMoi(d.ObjetId))
                notifs.Add((d.DateDemande, "❤", $"Demande reçue : {Titre(d.ObjetId)} ({d.Statut})"));
            else if (d.DemandeurId == user.Id)
                notifs.Add((d.DateDemande, "📤", $"Votre demande {Titre(d.ObjetId)} : {d.Statut}"));
        }
        foreach (var t in trocs.Where(x => x.UtilisateurId == user.Id || AMoi(x.ObjetDemandeId)))
            notifs.Add((t.DateCreation, "🔄", $"Échange {Titre(t.ObjetDemandeId)} : {t.Statut}"));
        notifs.Sort((a, b) => b.Date.CompareTo(a.Date));

        cartes = new[]
        {
            new StatCard("📦", "objets publiés", miens.Count.ToString(), Theme.Vert),
            new StatCard("💚", "dons réalisés", donnes.Count.ToString(), Theme.VertFonce),
            new StatCard("🌱", "CO₂ évité (estimé)", $"{co2:0} kg", Theme.Vert),
            new StatCard("🏆", "badges obtenus", badges.Count(b => b.Obtenu).ToString(), Theme.Orange)
        };
        Controls.AddRange(cartes);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (cartes == null) return;
        int w = Width - 36;
        zoneAvatar = new Rectangle(Width - 58, 16, 38, 38);
        int c = (w - 36) / 4;
        for (int i = 0; i < 4; i++) cartes[i].SetBounds(18 + i * (c + 12), 86, c, 100);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var normal = new Font("Segoe UI", 9);
        using var gras = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        using var grand = new Font("Segoe UI", 16, FontStyle.Bold);

        using (var vert = new SolidBrush(Theme.Vert)) g.FillEllipse(vert, zoneAvatar);
        Centre(g, user.Nom.Length > 0 ? user.Nom[..1].ToUpper() : "?", gras, zoneAvatar, Color.White);

        // Accueil
        Texte(g, $"Bonjour, {user.Nom.Split(' ')[0]} 👋", grand, new Point(18, 16), Theme.VertFonce);
        Texte(g, "Ensemble, faisons une différence !", normal, new Point(21, 18 + grand.Height), Color.DimGray);
        DessinerGlobe(g, new Rectangle(Width - 170, 10, 68, 68));

        int haut = 200, bas = 94, h = Math.Max(200, Height - haut - bas - 26);
        int w = Width - 36 - 24;
        var impact = new Rectangle(18, haut, w * 31 / 100, h);
        var graphe = new Rectangle(impact.Right + 12, haut, w * 36 / 100, h);
        var notif = new Rectangle(graphe.Right + 12, haut, Width - 18 - graphe.Right - 12, h);
        var zoneBadges = new Rectangle(18, haut + h + 12, Width - 36, bas);
        foreach (var r in new[] { impact, graphe, notif, zoneBadges }) Carte(g, r);

        DessinerImpact(g, impact, gras, normal);
        DessinerActivite(g, graphe, gras, normal);
        DessinerNotifs(g, notif, gras, normal);

        Texte(g, "Vos badges", gras, new Point(zoneBadges.X + 12, zoneBadges.Y + 10), Theme.VertFonce);
        int bw = (zoneBadges.Width - 24) / 4, x = zoneBadges.X + 12;
        foreach (var b in badges)
        {
            var rond = new Rectangle(x, zoneBadges.Y + 44, 36, 36);
            using var fond = new SolidBrush(b.Obtenu ? Theme.VertClair : Theme.Bordure);
            g.FillEllipse(fond, rond);
            Centre(g, b.Obtenu ? b.Icone : "🔒", gras, rond, Theme.VertFonce);
            Ligne(g, b.Nom, normal, new Rectangle(x + 42, rond.Y, bw - 46, 36), b.Obtenu ? Color.Black : Color.Gray);
            x += bw;
        }
    }

    private void DessinerImpact(Graphics g, Rectangle r, Font gras, Font normal)
    {
        Texte(g, "Impact écologique", gras, new Point(r.X + 12, r.Y + 10), Theme.VertFonce);
        var parts = new[] { ("Dons", dons, Theme.Vert), ("Échanges", echanges, Theme.VertClair), ("Autres", autres, Theme.Bordure) };
        int total = dons + echanges + autres;
        int d = Math.Max(60, Math.Min(r.Width - 60, r.Height - 160));
        var cercle = new Rectangle(r.X + (r.Width - d) / 2, r.Y + 52, d, d);
        float angle = -90;
        using (var vide = new Pen(Theme.Bordure, 20)) if (total == 0) g.DrawEllipse(vide, cercle);
        int y = cercle.Bottom + 20;
        foreach (var (nom, n, couleur) in parts)
        {
            if (n > 0)
            {
                using var pen = new Pen(couleur, 20);
                g.DrawArc(pen, cercle, angle, 360f * n / total);
                angle += 360f * n / total;
            }
            using var brush = new SolidBrush(couleur);
            g.FillEllipse(brush, r.X + 14, y + 5, 10, 10);
            Texte(g, $"{nom} : {(total == 0 ? 0 : 100.0 * n / total):0} %", normal, new Point(r.X + 30, y), Color.DimGray);
            y += normal.Height + 4;
        }
    }

    private void DessinerActivite(Graphics g, Rectangle r, Font gras, Font normal)
    {
        Ligne(g, "Mon activité (6 mois)", gras, new Rectangle(r.X + 12, r.Y + 10, r.Width - 16, 28), Theme.VertFonce);
        int max = Math.Max(1, activite.Max(a => a.Total));
        int pied = r.Bottom - normal.Height - 14, hauteur = pied - r.Y - 72;
        int pas = (r.Width - 24) / 6, x = r.X + 12;
        using var vert = new SolidBrush(Theme.Vert);
        foreach (var (mois, n) in activite)
        {
            int hb = hauteur * n / max;
            g.FillRectangle(vert, x + pas / 4, pied - hb, pas / 2, hb);
            Centre(g, n.ToString(), normal, new Rectangle(x, pied - hb - normal.Height - 2, pas, normal.Height), Theme.VertFonce);
            Centre(g, mois, normal, new Rectangle(x - 4, pied + 4, pas + 8, normal.Height), Color.DimGray);
            x += pas;
        }
    }

    private void DessinerNotifs(Graphics g, Rectangle r, Font gras, Font normal)
    {
        Ligne(g, "Notifications", gras, new Rectangle(r.X + 12, r.Y + 10, r.Width - 90, 28), Theme.VertFonce);
        zoneVoirTout = new Rectangle(r.Right - 80, r.Y + 12, 72, normal.Height + 4);
        Texte(g, "Voir tout →", normal, zoneVoirTout.Location, Theme.Vert);
        int y = r.Y + 46, pas = normal.Height * 2 + 6;
        foreach (var n in notifs)
        {
            if (y + pas > r.Bottom - 4) break;
            Texte(g, n.Icone, normal, new Point(r.X + 8, y), Theme.Vert);
            Ligne(g, n.Texte, normal, new Rectangle(r.X + 34, y, r.Width - 40, normal.Height), Color.Black);
            Texte(g, n.Date.ToString("dd/MM/yyyy"), normal, new Point(r.X + 34, y + normal.Height), Color.Gray);
            y += pas;
        }
        if (notifs.Count == 0) Texte(g, "Aucune notification.", normal, new Point(r.X + 12, y), Color.Gray);
    }

    private static void DessinerGlobe(Graphics g, Rectangle r)
    {
        using var mer = new SolidBrush(Color.FromArgb(120, 195, 230));
        using var terre = new SolidBrush(Theme.Vert);
        g.FillEllipse(mer, r);
        g.FillEllipse(terre, r.X + 10, r.Y + 10, 24, 30);
        g.FillEllipse(terre, r.X + 36, r.Y + 22, 24, 18);
        g.FillEllipse(terre, r.X + 28, r.Y + 44, 16, 18);
        g.FillEllipse(terre, r.Right - 6, r.Y + 6, 22, 12);
        g.FillEllipse(terre, r.X - 18, r.Bottom - 16, 24, 12);
    }

    private static void Carte(Graphics g, Rectangle r)
    {
        using var path = UiHelper.RoundedRect(r, 12);
        using var pen = new Pen(Theme.Bordure, 1.2f);
        g.FillPath(Brushes.White, path);
        g.DrawPath(pen, path);
    }

    private static void Texte(Graphics g, string t, Font f, Point p, Color c) =>
        TextRenderer.DrawText(g, t, f, p, c, TextFormatFlags.NoPrefix);

    private static void Ligne(Graphics g, string t, Font f, Rectangle r, Color c) =>
        TextRenderer.DrawText(g, t, f, r, c, TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

    private static void Centre(Graphics g, string t, Font f, Rectangle r, Color c) =>
        TextRenderer.DrawText(g, t, f, r, c, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool actif = zoneAvatar.Contains(e.Location) || zoneVoirTout.Contains(e.Location);
        Cursor = actif ? Cursors.Hand : Cursors.Default;
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (zoneVoirTout.Contains(e.Location)) ToutVoir();
        else if (zoneAvatar.Contains(e.Location) && FindForm() is MainForm main)
        {
            main.Controls.OfType<NavSidebar>().First().Activer(4);
            main.OuvrirPage(new ProfilView(user));
        }
    }

    private void ToutVoir()
    {
        using var f = new Form
        {
            Text = "Toutes les notifications", Size = new Size(620, 460),
            StartPosition = FormStartPosition.CenterParent
        };
        var liste = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), HorizontalScrollbar = true };
        foreach (var n in notifs) liste.Items.Add($"{n.Date:dd/MM/yyyy}   {n.Texte}");
        f.Controls.Add(liste);
        f.ShowDialog(FindForm());
    }
}

// Alias conservé : ItemFormView utilise encore ce nom
public class DashboardPlaceholder : DashboardView
{
    public DashboardPlaceholder(Utilisateur user) : base(user) { }
}
