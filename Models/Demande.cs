using System;
using System.ComponentModel.DataAnnotations;

namespace GestionDons.Models;

public class Demande
{
    [Key]
    public int Id { get; set; }
    public int ObjetId { get; set; }
    public Objet? Objet { get; set; }

    public int DemandeurId { get; set; }
    public Utilisateur? Demandeur { get; set; }

    public DateTime DateDemande { get; set; } = DateTime.Now;
    public string Statut { get; set; } = "En attente"; // En attente, Acceptée, Refusée
}