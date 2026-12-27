namespace GestionDons.Components;

public class TopBar : Panel
{
    public TopBar(string titre, string sousTitre, string? texteBouton = null, Action? action = null)
    {
        Dock = DockStyle.Top;
        Height = 72;
        BackColor = Color.Transparent;

        var lblTitre = new Label
        {
            Text = titre, AutoSize = true, Location = new Point(18, 8), BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Theme.VertFonce, UseMnemonic = false
        };
        var lblSous = new Label
        {
            Text = sousTitre, AutoSize = true, BackColor = Color.Transparent,
            ForeColor = Color.DimGray, UseMnemonic = false
        };
        lblSous.Location = new Point(21, 8 + lblTitre.PreferredHeight);
        Controls.Add(lblTitre);
        Controls.Add(lblSous);
        Height = lblSous.Top + lblSous.PreferredHeight + 10;

        if (texteBouton == null) return;
        var btn = Theme.Bouton(texteBouton, Theme.Vert, 180);
        btn.Click += (s, e) => action?.Invoke();
        Resize += (s, e) => btn.Location = new Point(Width - btn.Width - 20, 16);
        Controls.Add(btn);
    }
}
