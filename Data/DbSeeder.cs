using GestionDons.Models;

namespace GestionDons.Data;

// Données FICTIVES pour tester l'application
public static class DbSeeder
{
    // Remplace le logo (6 Mo en mémoire par carte) par de petites images de test
    public static void AlegerPhotos()
    {
        using var db = new AppDbContext();
        var lourds = db.Objets.Where(o => o.PhotoPath.EndsWith("logo.png")).ToList();
        if (lourds.Count == 0) return;

        var dossier = Path.Combine(AppContext.BaseDirectory, "Images", "test");
        Directory.CreateDirectory(dossier);
        foreach (var o in lourds)
        {
            var chemin = Path.Combine(dossier, $"{o.Categorie}.png");
            if (!File.Exists(chemin))
            {
                using var image = new Bitmap(200, 150);
                using var g = Graphics.FromImage(image);
                using var font = new Font("Segoe UI", 14, FontStyle.Bold);
                g.Clear(Color.FromArgb(226, 244, 230));
                TextRenderer.DrawText(g, o.Categorie, font, new Rectangle(0, 0, 200, 150),
                    Color.FromArgb(27, 94, 32), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                image.Save(chemin, System.Drawing.Imaging.ImageFormat.Png);
            }
            o.PhotoPath = chemin;
        }
        db.SaveChanges();
    }

    public static string Remplir(string email)
    {
        using var db = new AppDbContext();
        var moi = db.Utilisateurs.FirstOrDefault(u => u.Email == email);
        if (moi == null) return $"Aucun compte avec l'email {email}. Inscrivez-vous d'abord.";
        if (db.Utilisateurs.Any(u => u.Email.EndsWith("@test.ma"))) return "Les données de test existent déjà.";

        var alea = new Random(42);
        string[] noms = { "Ahmed", "Salma", "Youssef", "Imane", "Omar", "Sara", "Hamza", "Nour", "Mehdi", "Hiba",
                          "Anas", "Meryem", "Ilyas", "Aya", "Reda", "Lina", "Karim", "Asmae", "Zakaria", "Douae" };
        string[] villes = { "Oujda", "Berkane", "Nador", "Taourirt", "Fès", "Rabat", "Casablanca" };
        var autres = noms.Select((n, i) => new Utilisateur
        {
            Nom = n, Email = $"{n.ToLower()}@test.ma", MotDePasseHash = "test123",
            Ville = villes[i % villes.Length], Telephone = $"060000{i:0000}"
        }).ToList();
        db.Utilisateurs.AddRange(autres);
        moi.Role = "Admin";
        db.SaveChanges();

        var modeles = new (string Titre, string Cat)[]
        {
            ("Manteau", "Vêtements"), ("Chaussures", "Vêtements"), ("Chaise", "Meubles"), ("Bureau", "Meubles"),
            ("Ordinateur", "Électronique"), ("Téléphone", "Électronique"), ("Roman", "Livres"), ("Manuel scolaire", "Livres"),
            ("Puzzle", "Jouets"), ("Peluche", "Jouets"), ("Vélo", "Sport"), ("Lampe", "Autres")
        };
        var logo = Path.Combine(AppContext.BaseDirectory, "Images", "logo.png");
        DateTime Date() => DateTime.Now.AddDays(-alea.Next(0, 180)).AddMinutes(-alea.Next(1, 1440));

        Objet Nouveau(Utilisateur u, int i, string statut)
        {
            var m = modeles[alea.Next(modeles.Length)];
            return new Objet
            {
                Titre = $"{m.Titre} {i}", Categorie = m.Cat, Description = "Objet de test",
                Etat = new[] { "Neuf", "Bon état", "Usé" }[alea.Next(3)],
                TypeOffre = new[] { "Don", "Échange", "Les deux" }[alea.Next(3)],
                Ville = u.Ville, Telephone = u.Telephone, Statut = statut, PhotoPath = logo,
                ProprietaireId = u.Id, DatePublication = Date()
            };
        }

        var miens = Enumerable.Range(1, 40)
            .Select(i => Nouveau(moi, i, i <= 18 ? "Donné" : i <= 25 ? "Réservé" : "Disponible")).ToList();
        var leurs = Enumerable.Range(41, 150)
            .Select(i => Nouveau(autres[i % autres.Count], i, i % 5 == 0 ? "Donné" : "Disponible")).ToList();
        db.Objets.AddRange(miens);
        db.Objets.AddRange(leurs);
        db.SaveChanges();

        void Demander(Objet o, int demandeur, string statut) => db.Demandes.Add(new Demande
        {
            ObjetId = o.Id, DemandeurId = demandeur, Statut = statut,
            DateDemande = o.DatePublication.AddDays(alea.NextDouble() * (DateTime.Now - o.DatePublication).TotalDays)
        });

        for (int i = 0; i < miens.Count; i++)
            Demander(miens[i], autres[alea.Next(autres.Count)].Id,
                miens[i].Statut == "Disponible" ? (i % 2 == 0 ? "En attente" : "Refusée") : "Acceptée");
        for (int i = 0; i < 20; i++)
            Demander(leurs[i], moi.Id, new[] { "En attente", "Acceptée", "Refusée" }[i % 3]);

        for (int i = 0; i < 15; i++)
        {
            string statut = i < 8 ? "Terminé" : i < 12 ? "En négociation" : "Annulé";
            var mien = miens[i < 8 ? i : i + 18];
            var sien = leurs[30 + i];
            if (statut == "Terminé") sien.Statut = "Donné";
            db.Echanges.Add(new Echange
            {
                ObjetProposeId = mien.Id, ObjetDemandeId = sien.Id, UtilisateurId = moi.Id,
                Statut = statut, DateCreation = Date()
            });
        }
        db.SaveChanges();
        return "Données de test ajoutées : 20 utilisateurs, 190 objets, 60 demandes, 15 échanges.\nVotre compte est maintenant Admin.";
    }
}
