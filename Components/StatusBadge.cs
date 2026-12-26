using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using GestionDons.Helpers;

namespace GestionDons.Components;

public class StatusBadge : Label
{
    private string _statut = "Disponible";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Statut
    {
        get => _statut;
        set
        {
            _statut = value ?? "Disponible";
            AppliquerCouleur();
        }
    }

    public StatusBadge(string statut = "Disponible")
    {
        _statut = statut;
        AutoSize = false;
        Size = new Size(90, 24);
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        ForeColor = Color.White;
        BackColor = Color.FromArgb(39, 174, 96);
        AppliquerCouleur();
    }

    private void AppliquerCouleur()
    {
        switch (_statut)
        {
            case "Disponible":
                BackColor = Color.FromArgb(39, 174, 96);   // vert
                break;
            case "Réservé":
            case "En attente":
            case "En négociation":
                BackColor = Color.FromArgb(243, 156, 18); // orange
                break;
            case "Donné":
            case "Terminé":
            case "Acceptée":
                BackColor = Color.FromArgb(52, 152, 219); // bleu
                break;
            case "Refusée":
            case "Annulé":
                BackColor = Color.FromArgb(231, 76, 60);  // rouge
                break;
            default:
                BackColor = Color.FromArgb(120, 120, 120); // gris
                break;
        }
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = UiHelper.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12);
        using var fill = new SolidBrush(BackColor);
        e.Graphics.FillPath(fill, path);

        TextRenderer.DrawText(e.Graphics, _statut, Font,
            new Rectangle(0, 0, Width, Height), ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}