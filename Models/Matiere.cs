using System.ComponentModel.DataAnnotations;

namespace GestionEmploiTemps.Models;

public class Matiere
{
    [Key]
    [Required]
    [StringLength(6, MinimumLength = 2)]
    [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "Le libellé doit contenir uniquement des lettres/chiffres majuscules (ex. ANG).")]
    [Display(Name = "Libellé")]
    public string CodeMatiere { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Nom complet")]
    public string NomMatiere { get; set; } = string.Empty;

    [Required]
    [Range(0.5, 40, ErrorMessage = "La durée doit être entre 0,5 et 40 heures par semaine.")]
    [Display(Name = "Durée (heures/semaine)")]
    public decimal DureeHeuresSemaine { get; set; }
}
