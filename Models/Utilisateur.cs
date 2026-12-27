using System.ComponentModel.DataAnnotations;

namespace GestionDons.Models;

public class Utilisateur
{
    [Key]
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Ville { get; set; } = string.Empty;
    public string Role { get; set; } = "Utilisateur"; // "Utilisateur" ou "Admin"
    public string StatutCompte { get; set; } = "Actif"; // Actif, Suspendu, Banni
    public bool AfficherCoordonnees { get; set; } = true;
}