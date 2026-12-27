using System.Drawing.Drawing2D;
using GestionDons.Helpers;

namespace GestionDons.Components;

public class NavSidebar : Panel
{
    private readonly List<Button> boutons = new();
    private Button? actif;
    private int y = 125;

    public NavSidebar()
    {
        Dock = DockStyle.Left;
        Width = 230;
        BackColor = Color.White;

        var logo = Path.Combine(AppContext.BaseDirectory, "Images", "logo.png");
        if (File.Exists(logo))
            Controls.Add(new PictureBox
            {
                Image = Image.FromFile(logo), SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(180, 95), Location = new Point(25, 15)
            });
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Color.FromArgb(232, 236, 239));
        e.Graphics.DrawLine(pen, Width - 1, 0, Width - 1, Height);
    }

    public void Ajouter(string icone, string texte, Action onClick)
    {
        var btn = new Button
        {
            Location = new Point(12, y), Size = new Size(206, 46),
            FlatStyle = FlatStyle.Flat, BackColor = Color.White, Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool sel = btn == actif;
            if (sel)
            {
                using var path = UiHelper.RoundedRect(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 10);
                using var brush = new SolidBrush(Theme.VertClair);
                g.FillPath(brush, path);
            }
            var couleur = sel ? Theme.VertFonce : Color.FromArgb(70, 70, 70);
            using var fIcone = new Font("Segoe UI Emoji", 12);
            using var fTexte = new Font("Segoe UI", 10.5f, sel ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(g, icone, fIcone, new Rectangle(14, 0, 30, btn.Height), couleur,
                TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, texte, fTexte, new Rectangle(46, 0, btn.Width - 52, btn.Height), couleur,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };
        btn.Click += (s, e) => { Activer(boutons.IndexOf(btn)); onClick(); };
        boutons.Add(btn);
        Controls.Add(btn);
        y += 58;
    }

    public void Activer(int index)
    {
        actif = boutons[index];
        foreach (var b in boutons) b.Invalidate();
    }
}
