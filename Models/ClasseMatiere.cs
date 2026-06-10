using System.ComponentModel.DataAnnotations.Schema;

namespace GestionEmploiTemps.Models;

public class ClasseMatiere
{
    public int ClasseId { get; set; }

    [ForeignKey(nameof(ClasseId))]
    public Classe? Classe { get; set; }

    public string CodeMatiere { get; set; } = string.Empty;

    [ForeignKey(nameof(CodeMatiere))]
    public Matiere? Matiere { get; set; }
}
