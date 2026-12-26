using System;
using System.ComponentModel.DataAnnotations;

namespace GestionDons.Models;

public class Objet
{
    [Key]
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string Etat { get; set; } = "Bon état";
    public string TypeOffre { get; set; } = "Don"; // Don, Échange, Les deux
    public string Ville { get; set; } = string.Empty;
    public string Statut { get; set; } = "Disponible"; // Disponible, Réservé, Donné
    public string PhotoPath { get; set; } = string.Empty;
    public DateTime DatePublication { get; set; } = DateTime.Now;

    public int ProprietaireId { get; set; }
    public Utilisateur? Proprietaire { get; set; }
    public string Telephone { get; set; } = string.Empty;
}