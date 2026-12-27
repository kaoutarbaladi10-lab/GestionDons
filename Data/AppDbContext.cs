using Microsoft.EntityFrameworkCore;
using GestionDons.Models;
using System.IO;

namespace GestionDons.Data;

public class AppDbContext : DbContext
{
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Objet> Objets { get; set; }
    public DbSet<Demande> Demandes { get; set; }
    public DbSet<Echange> Echanges { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var chemin = Path.Combine(AppContext.BaseDirectory, "GestionDons.db");
        optionsBuilder.UseSqlite($"Data Source={chemin}");
    }
}