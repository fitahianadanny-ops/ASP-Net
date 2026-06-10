using System.ComponentModel.DataAnnotations;

namespace GestionEmploiTemps.Models;

public class Salle
{
    [Key]
    [Required]
    [RegularExpression(@"^\d{3}$", ErrorMessage = "Le numéro de salle doit comporter exactement 3 chiffres (ex. 001).")]
    [Display(Name = "N° salle")]
    public string NumSalle { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[A-Z]$", ErrorMessage = "Le bâtiment doit être une lettre de A à Z.")]
    [Display(Name = "Bâtiment")]
    public string Batiment { get; set; } = string.Empty;

    [Required]
    [Range(0, 99, ErrorMessage = "L'étage doit être entre 0 et 99.")]
    [Display(Name = "Étage")]
    public int NumEtage { get; set; }
}
