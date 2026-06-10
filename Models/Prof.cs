using System.ComponentModel.DataAnnotations;

namespace GestionEmploiTemps.Models;

public class Prof
{
    [Key]
    public int ProfId { get; set; }

    [Required]
    [Display(Name = "Nom du professeur")]
    public string NomProf { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Matière enseignée")]
    public string Matiere { get; set; } = string.Empty;

    [Required]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "Le numéro de téléphone doit contenir exactement 10 chiffres.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "Le numéro de téléphone doit contenir 10 chiffres.")]
    [Display(Name = "Téléphone")]
    public string Tel { get; set; } = string.Empty;
}
