using System.Drawing.Drawing2D;
using GestionDons.Helpers;

namespace GestionDons.Components;

public static class Theme
{
    public static readonly Color Vert = Color.FromArgb(39, 174, 96);
    public static readonly Color VertFonce = Color.FromArgb(27, 94, 32);
    public static readonly Color VertClair = Color.FromArgb(167, 224, 178);
    public static readonly Color Fond = Color.FromArgb(250, 253, 250);
    public static readonly Color Bordure = Color.FromArgb(225, 230, 225);
    public static readonly Color Orange = Color.FromArgb(243, 156, 18);
    public static readonly Color Bleu = Color.FromArgb(52, 152, 219);
    public static readonly Color Rouge = Color.FromArgb(231, 76, 60);

    private static Image? fond;

    public static void AppliquerFond(Control c)
    {
        var chemin = Path.Combine(AppContext.BaseDirectory, "Images", "fond_objet.png");
        if (!File.Exists(chemin)) return;
        c.BackgroundImage = fond ??= Image.FromFile(chemin);
        c.BackgroundImageLayout = ImageLayout.Stretch;
    }

    public static Panel Carte(string? titre = null)
    {
        var p = new CartePanel();
        if (titre != null)
            p.Controls.Add(new Label
            {
                Text = titre, AutoSize = true, Location = new Point(16, 12), BackColor = Color.White,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = VertFonce
            });
        return p;
    }

    public static Button Bouton(string texte, Color fond, int largeur, int hauteur = 36)
    {
        var b = new Button
        {
            Text = texte, Size = new Size(largeur, hauteur), BackColor = fond, ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
        };
        b.FlatAppearance.BorderSize = 0;
        UiHelper.Arrondir(b, 14);
        return b;
    }

    private class CartePanel : Panel
    {
        public CartePanel()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 14);
            using var pen = new Pen(Bordure, 1.2f);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
