namespace GestionEmploiTemps.Models;

public static class HorairesHelper
{
    public static readonly DayOfWeek[] JoursOuvrables =
    [
        DayOfWeek.Monday,
        DayOfWeek.Tuesday,
        DayOfWeek.Wednesday,
        DayOfWeek.Thursday,
        DayOfWeek.Friday
    ];

    public static readonly (TimeOnly Debut, TimeOnly Fin)[] Creneaux =
    [
        (new TimeOnly(8, 0), new TimeOnly(10, 0)),
        (new TimeOnly(10, 0), new TimeOnly(12, 0)),
        (new TimeOnly(14, 0), new TimeOnly(16, 0)),
        (new TimeOnly(16, 0), new TimeOnly(18, 0))
    ];

    public static string JourLabel(DayOfWeek jour) => jour switch
    {
        DayOfWeek.Monday => "Lundi",
        DayOfWeek.Tuesday => "Mardi",
        DayOfWeek.Wednesday => "Mercredi",
        DayOfWeek.Thursday => "Jeudi",
        DayOfWeek.Friday => "Vendredi",
        DayOfWeek.Saturday => "Samedi",
        DayOfWeek.Sunday => "Dimanche",
        _ => jour.ToString()
    };

    public static string FormatPlage(TimeOnly debut, TimeOnly fin) =>
        $"{debut:HH\\:mm} – {fin:HH\\:mm}";

    public static string ClasseLabel(Classe? classe)
    {
        if (classe is null) return "—";
        return $"{classe.Parcours} {classe.Mention} {classe.Niveau} ({classe.Cycle})";
    }

    public static string SalleLabel(Salle? salle)
    {
        if (salle is null) return "—";
        return $"Bât. {salle.Batiment}, étage {salle.NumEtage} (n°{salle.NumSalle})";
    }

    public static string SeanceTypeLabel(SeanceType type) => type switch
    {
        SeanceType.Cours => "Cours",
        SeanceType.Examen => "Examen",
        SeanceType.Conference => "Conférence",
        SeanceType.Club => "Club",
        _ => type.ToString()
    };

    public static TimeOnly? FinCreneau(TimeOnly heureDebut)
    {
        foreach (var creneau in Creneaux)
        {
            if (heureDebut >= creneau.Debut && heureDebut < creneau.Fin)
            {
                return creneau.Fin;
            }
        }

        var exact = Creneaux.FirstOrDefault(c => c.Debut == heureDebut);
        return exact == default ? null : exact.Fin;
    }
}
