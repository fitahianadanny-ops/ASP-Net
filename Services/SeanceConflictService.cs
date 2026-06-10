using GestionEmploiTemps.Models;
using GestionEmploiTemps.Models.ViewModels;

namespace GestionEmploiTemps.Services;

public class SeanceConflictService
{
    public bool SeChevauchent(TimeOnly debutA, TimeOnly finA, TimeOnly debutB, TimeOnly finB) =>
        debutA < finB && debutB < finA;

    public IReadOnlyList<ConflitViewModel> DetecterConflits(IEnumerable<Seance> seances)
    {
        var liste = seances.ToList();
        var conflits = new List<ConflitViewModel>();

        for (var i = 0; i < liste.Count; i++)
        {
            for (var j = i + 1; j < liste.Count; j++)
            {
                var a = liste[i];
                var b = liste[j];

                if (a.Jour != b.Jour) continue;
                if (!SeChevauchent(a.HeureDebut, a.HeureFin, b.HeureDebut, b.HeureFin)) continue;

                if (a.ClasseId == b.ClasseId)
                {
                    conflits.Add(CreerConflit(a, b, "Classe",
                        $"La classe {HorairesHelper.ClasseLabel(a.Classe)} a deux séances en même temps."));
                }

                if (a.ProfId == b.ProfId)
                {
                    conflits.Add(CreerConflit(a, b, "Professeur",
                        $"Le professeur {a.Prof?.NomProf ?? a.ProfId.ToString()} est doublement affecté."));
                }

                if (a.NumSalle == b.NumSalle)
                {
                    conflits.Add(CreerConflit(a, b, "Salle",
                        $"La salle n°{a.NumSalle} est réservée deux fois au même créneau."));
                }
            }
        }

        return conflits;
    }

    public IReadOnlyList<string> ValiderSeance(Seance seance, IEnumerable<Seance> existantes, int? seanceIdExclue = null)
    {
        var messages = new List<string>();
        var autres = existantes.Where(s => s.SeanceId != seanceIdExclue);

        foreach (var autre in autres)
        {
            if (seance.Jour != autre.Jour) continue;
            if (!SeChevauchent(seance.HeureDebut, seance.HeureFin, autre.HeureDebut, autre.HeureFin)) continue;

            if (seance.ClasseId == autre.ClasseId)
            {
                messages.Add($"Conflit de classe avec la séance #{autre.SeanceId} ({HorairesHelper.JourLabel(autre.Jour)} {HorairesHelper.FormatPlage(autre.HeureDebut, autre.HeureFin)}).");
            }

            if (seance.ProfId == autre.ProfId)
            {
                messages.Add($"Conflit de professeur avec la séance #{autre.SeanceId}.");
            }

            if (seance.NumSalle == autre.NumSalle)
            {
                messages.Add($"Conflit de salle avec la séance #{autre.SeanceId}.");
            }
        }

        return messages;
    }

    private static ConflitViewModel CreerConflit(Seance a, Seance b, string type, string description) =>
        new()
        {
            SeanceA = a,
            SeanceB = b,
            Type = type,
            Description = description
        };
}
