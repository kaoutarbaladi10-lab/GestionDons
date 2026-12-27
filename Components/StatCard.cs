using System.Drawing.Drawing2D;
using GestionDons.Helpers;

namespace GestionDons.Components;

public class StatCard : Control
{
    private readonly string icone, titre, valeur;
    private readonly Color accent;

    public StatCard(string icone, string titre, string valeur, Color accent)
    {
        this.icone = icone;
        this.titre = titre;
        this.valeur = valeur;
        this.accent = accent;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(200, 100);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = UiHelper.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 14);
        using var pen = new Pen(Theme.Bordure, 1.2f);
        g.FillPath(Brushes.White, path);
        g.DrawPath(pen, path);
        using var barre = new SolidBrush(accent);
        g.FillRectangle(barre, 0, 22, 5, Height - 44);

        using var fIcone = new Font("Segoe UI Emoji", 16);
        using var fValeur = new Font("Segoe UI", 20, FontStyle.Bold);
        using var fTitre = new Font("Segoe UI", 9);
        TextRenderer.DrawText(g, icone, fIcone, new Point(Width - 48, 14), accent);
        TextRenderer.DrawText(g, valeur, fValeur, new Point(14, 14), Theme.VertFonce);
        TextRenderer.DrawText(g, titre, fTitre, new Rectangle(16, 62, Width - 24, 24),
            Color.DimGray, TextFormatFlags.EndEllipsis);
    }
}
