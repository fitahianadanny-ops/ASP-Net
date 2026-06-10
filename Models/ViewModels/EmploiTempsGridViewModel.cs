namespace GestionEmploiTemps.Models.ViewModels;

public class EmploiTempsGridViewModel
{
    public string Titre { get; set; } = string.Empty;
    public string? SousTitre { get; set; }
    public string VueType { get; set; } = string.Empty;
    public string? FiltreValeur { get; set; }
    public IReadOnlyList<SelectOption> Options { get; set; } = [];
    public IReadOnlyList<DayOfWeek> Jours { get; set; } = [];
    public IReadOnlyList<(TimeOnly Debut, TimeOnly Fin)> Creneaux { get; set; } = [];
    public Dictionary<(DayOfWeek Jour, TimeOnly Debut), List<Seance>> Cellules { get; set; } = new();
}

public class SelectOption
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class ConflitViewModel
{
    public Seance SeanceA { get; set; } = null!;
    public Seance SeanceB { get; set; } = null!;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
