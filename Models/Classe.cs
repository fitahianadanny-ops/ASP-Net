using System.ComponentModel.DataAnnotations;

namespace GestionEmploiTemps.Models;

public class Classe
{
    [Key]
    public int ClasseId { get; set; }

    [Required]
    public string Parcours { get; set; } = string.Empty;

    [Required]
    public string Mention { get; set; } = string.Empty;

    [Required]
    public string Niveau { get; set; } = string.Empty;

    [Required]
    public string Cycle { get; set; } = string.Empty;
}
