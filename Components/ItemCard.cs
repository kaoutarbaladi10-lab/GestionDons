using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using GestionDons.Helpers;
using GestionDons.Models;

namespace GestionDons.Components;

public class ItemCard : UserControl
{
    private readonly Color vertPrincipal = Color.FromArgb(39, 174, 96);
    private readonly Color grisBordure = Color.FromArgb(225, 230, 225);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Objet Objet { get; }

    public new event Action<Objet>? OnClick;

    public ItemCard(Objet objet)
    {
        Objet = objet;
        Size = new Size(210, 305);
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        Margin = new Padding(10);

        DoubleBuffered = true;
        Construire();

        Click += (s, e) => OnClick?.Invoke(Objet);
        foreach (Control c in Controls)
            c.Click += (s, e) => OnClick?.Invoke(Objet);
    }

    private void Construire()
    {
        // Photo avec fond doux
        var pnlPhoto = new Panel
        {
            Location = new Point(10, 10),
            Size = new Size(190, 135),
            BackColor = Color.FromArgb(247, 250, 247)
        };
        pnlPhoto.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, pnlPhoto.Width - 1, pnlPhoto.Height - 1), 10);
            pnlPhoto.Region = new Region(path);
        };

        var pic = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };
        if (!string.IsNullOrEmpty(Objet.PhotoPath) && File.Exists(Objet.PhotoPath))
            pic.Image = Image.FromFile(Objet.PhotoPath);
        pic.Click += (s, e) => OnClick?.Invoke(Objet);
        pnlPhoto.Controls.Add(pic);
        Controls.Add(pnlPhoto);

        // Badge TypeOffre
        var lblType = new Label
        {
            Text = Objet.TypeOffre,
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Objet.TypeOffre == "Don" ? vertPrincipal : Color.FromArgb(52, 152, 219),
            Location = new Point(140, 18),
            Size = new Size(52, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };
        lblType.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiHelper.RoundedRect(new Rectangle(0, 0, lblType.Width, lblType.Height), 8);
            e.Graphics.Clear(Color.Transparent);
            using var brush = new SolidBrush(lblType.BackColor);
            e.Graphics.FillPath(brush, path);
            TextRenderer.DrawText(e.Graphics, lblType.Text, lblType.Font,
                new Rectangle(0, 0, lblType.Width, lblType.Height), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        Controls.Add(lblType);

        // Titre (descendu à Y=160 pour laisser respirer après la photo)
        var lblTitre = new Label
        {
            Text = Objet.Titre,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 40, 30),
            Location = new Point(14, 160),
            Size = new Size(184, 26),
            AutoEllipsis = false,
            UseMnemonic = false
        };
        lblTitre.Click += (s, e) => OnClick?.Invoke(Objet);
        Controls.Add(lblTitre);

        // Ville
        var lblVille = new Label
        {
            Text = $"📍 {Objet.Ville}",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(110, 115, 110),
            Location = new Point(14, 188),
            Size = new Size(120, 20),
            UseMnemonic = false
        };
        lblVille.Click += (s, e) => OnClick?.Invoke(Objet);
        Controls.Add(lblVille);

        // Catégorie / état
        var lblCat = new Label
        {
            Text = $"{Objet.Categorie} • {Objet.Etat}",
            Font = new Font("Segoe UI", 8f),
            ForeColor = Color.FromArgb(130, 135, 130),
            Location = new Point(14, 208),
            Size = new Size(184, 18),
            AutoEllipsis = false,
            UseMnemonic = false
        };
        lblCat.Click += (s, e) => OnClick?.Invoke(Objet);
        Controls.Add(lblCat);

        // StatusBadge
        var badge = new StatusBadge(Objet.Statut)
        {
            Location = new Point(14, 236),
            Size = new Size(92, 24)
        };
        badge.Click += (s, e) => OnClick?.Invoke(Objet);
        Controls.Add(badge);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using var shadowPath = UiHelper.RoundedRect(new Rectangle(3, 4, Width - 7, Height - 7), 14);
        using var shadowBrush = new SolidBrush(Color.FromArgb(18, 0, 0, 0));
        e.Graphics.FillPath(shadowBrush, shadowPath);

        using var path = UiHelper.RoundedRect(new Rectangle(0, 0, Width - 5, Height - 5), 14);
        using var fill = new SolidBrush(Color.White);
        e.Graphics.FillPath(fill, path);
        using var pen = new Pen(grisBordure, 1.2f);
        e.Graphics.DrawPath(pen, path);
    }
}