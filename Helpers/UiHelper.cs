using System.Drawing;
using System.Drawing.Drawing2D;


namespace GestionDons.Helpers;

public static class UiHelper
{
    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var size = new Size(diameter, diameter);
        var arc = new Rectangle(bounds.Location, size);
        var path = new GraphicsPath();

        if (radius == 0) { path.AddRectangle(bounds); return path; }

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void Arrondir(Control ctrl, int radius)
    {
        if (ctrl.Width <= 0 || ctrl.Height <= 0) return;
        using var path = RoundedRect(new Rectangle(0, 0, ctrl.Width, ctrl.Height), radius);
        ctrl.Region = new Region(path);
    }
}