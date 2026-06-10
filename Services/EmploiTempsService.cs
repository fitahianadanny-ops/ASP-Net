using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using GestionEmploiTemps.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Services;

public class EmploiTempsService
{
    private readonly SchoolContext _context;

    public EmploiTempsService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<EmploiTempsGridViewModel> ConstruireGrilleAsync(
        string vueType,
        string titre,
        Func<IQueryable<Seance>, IQueryable<Seance>>? filtre = null,
        string? filtreValeur = null,
        IReadOnlyList<SelectOption>? options = null,
        string? sousTitre = null)
    {
        IQueryable<Seance> query = _context.Seances
            .Include(s => s.Classe)
            .Include(s => s.Matiere)
            .Include(s => s.Prof)
            .Include(s => s.Salle);

        if (filtre is not null)
        {
            query = filtre(query);
        }

        var seances = await query
            .OrderBy(s => s.Jour)
            .ThenBy(s => s.HeureDebut)
            .ToListAsync();

        var cellules = new Dictionary<(DayOfWeek, TimeOnly), List<Seance>>();

        foreach (var jour in HorairesHelper.JoursOuvrables)
        {
            foreach (var (debut, _) in HorairesHelper.Creneaux)
            {
                cellules[(jour, debut)] = [];
            }
        }

        foreach (var seance in seances)
        {
            var creneau = TrouverCreneau(seance.HeureDebut);
            if (creneau is null) continue;

            var key = (seance.Jour, creneau.Value.Debut);
            if (cellules.TryGetValue(key, out var liste))
            {
                liste.Add(seance);
            }
        }

        return new EmploiTempsGridViewModel
        {
            Titre = titre,
            SousTitre = sousTitre,
            VueType = vueType,
            FiltreValeur = filtreValeur,
            Options = options ?? [],
            Jours = HorairesHelper.JoursOuvrables,
            Creneaux = HorairesHelper.Creneaux,
            Cellules = cellules
        };
    }

    public async Task<IReadOnlyList<SelectOption>> OptionsClassesAsync() =>
        await _context.Classes
            .OrderBy(c => c.Parcours)
            .Select(c => new SelectOption
            {
                Value = c.ClasseId.ToString(),
                Label = $"{c.Parcours} {c.Mention} {c.Niveau} ({c.Cycle})"
            })
            .ToListAsync();

    public async Task<IReadOnlyList<SelectOption>> OptionsProfsAsync() =>
        await _context.Profs
            .OrderBy(p => p.NomProf)
            .Select(p => new SelectOption { Value = p.ProfId.ToString(), Label = p.NomProf })
            .ToListAsync();

    public async Task<IReadOnlyList<SelectOption>> OptionsSallesAsync() =>
        await _context.Salles
            .OrderBy(s => s.NumSalle)
            .Select(s => new SelectOption
            {
                Value = s.NumSalle,
                Label = $"Salle {s.NumSalle} — Bât. {s.Batiment}, étage {s.NumEtage}"
            })
            .ToListAsync();

    private static (TimeOnly Debut, TimeOnly Fin)? TrouverCreneau(TimeOnly heureDebut)
    {
        foreach (var creneau in HorairesHelper.Creneaux)
        {
            if (heureDebut >= creneau.Debut && heureDebut < creneau.Fin)
            {
                return creneau;
            }
        }

        return HorairesHelper.Creneaux
            .FirstOrDefault(c => c.Debut == heureDebut);
    }
}
