using System;
using System.ComponentModel.DataAnnotations;

namespace GestionDons.Models;

public class Echange
{
    [Key]
    public int Id { get; set; }
    public int ObjetProposeId { get; set; }
    public int ObjetDemandeId { get; set; }
    public int UtilisateurId { get; set; }
    public string Statut { get; set; } = "En négociation"; // En négociation, Terminé, Annulé
    public DateTime DateCreation { get; set; } = DateTime.Now;
}