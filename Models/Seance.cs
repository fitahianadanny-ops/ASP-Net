using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEmploiTemps.Models;

public class Seance
{
    [Key]
    public int SeanceId { get; set; }

    [Required]
    [Display(Name = "Jour")]
    public DayOfWeek Jour { get; set; }

    [Required]
    [Display(Name = "Heure de début")]
    public TimeOnly HeureDebut { get; set; }

    [Required]
    [Display(Name = "Heure de fin")]
    public TimeOnly HeureFin { get; set; }

    [Required]
    [Display(Name = "Classe")]
    public int ClasseId { get; set; }

    [ForeignKey(nameof(ClasseId))]
    public Classe? Classe { get; set; }

    [Required]
    [Display(Name = "Matière")]
    public string CodeMatiere { get; set; } = string.Empty;

    [ForeignKey(nameof(CodeMatiere))]
    public Matiere? Matiere { get; set; }

    [Required]
    [Display(Name = "Professeur")]
    public int ProfId { get; set; }

    [ForeignKey(nameof(ProfId))]
    public Prof? Prof { get; set; }

    [Required]
    [Display(Name = "Salle")]
    public string NumSalle { get; set; } = string.Empty;

    [ForeignKey(nameof(NumSalle))]
    public Salle? Salle { get; set; }

    [Required]
    [Display(Name = "Type")]
    public SeanceType TypeSeance { get; set; } = SeanceType.Cours;

    [Display(Name = "Description (conférence)")]
    public string? DescriptionConference { get; set; }

    [Display(Name = "Nom association (club)")]
    public string? NomAssociation { get; set; }

    [NotMapped]
    [Display(Name = "Libellé")]
    public string Libelle =>
        $"{Matiere?.CodeMatiere ?? "?"} — {Prof?.NomProf ?? "?"} (salle {NumSalle})";
}
