using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using GestionEmploiTemps.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class EmploiTempsController : Controller
{
    private readonly SchoolContext _context;
    private readonly EmploiTempsService _emploiTemps;
    private readonly SeanceConflictService _conflicts;

    public EmploiTempsController(
        SchoolContext context,
        EmploiTempsService emploiTemps,
        SeanceConflictService conflicts)
    {
        _context = context;
        _emploiTemps = emploiTemps;
        _conflicts = conflicts;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> ParClasse(int? classeId, bool? imprimer)
    {
        var options = await _emploiTemps.OptionsClassesAsync();
        var filtre = classeId?.ToString();
        var model = await _emploiTemps.ConstruireGrilleAsync(
            "classe",
            "Emploi du temps par classe",
            q => classeId.HasValue ? q.Where(s => s.ClasseId == classeId.Value) : q,
            filtre,
            options,
            classeId.HasValue
                ? options.FirstOrDefault(o => o.Value == filtre)?.Label
                : "Sélectionnez une classe pour afficher son planning.");

        if (imprimer == true && classeId.HasValue)
        {
            ViewData["Imprimer"] = true;
        }

        return View("Grille", model);
    }

    public async Task<IActionResult> ParProf(int? profId)
    {
        var options = await _emploiTemps.OptionsProfsAsync();
        var filtre = profId?.ToString();
        var model = await _emploiTemps.ConstruireGrilleAsync(
            "prof",
            "Emploi du temps par professeur",
            q => profId.HasValue ? q.Where(s => s.ProfId == profId.Value) : q,
            filtre,
            options,
            profId.HasValue
                ? options.FirstOrDefault(o => o.Value == filtre)?.Label
                : "Sélectionnez un professeur pour afficher son planning.");

        return View("Grille", model);
    }

    public async Task<IActionResult> ParSalle(string? salleId)
    {
        var options = await _emploiTemps.OptionsSallesAsync();
        var filtre = string.IsNullOrWhiteSpace(salleId)
            ? null
            : FieldFormatHelper.NormaliserNumSalle(salleId);

        var model = await _emploiTemps.ConstruireGrilleAsync(
            "salle",
            "Emploi du temps par salle",
            q => !string.IsNullOrWhiteSpace(filtre) ? q.Where(s => s.NumSalle == filtre) : q,
            filtre,
            options,
            !string.IsNullOrWhiteSpace(filtre)
                ? options.FirstOrDefault(o => o.Value == filtre)?.Label
                : "Sélectionnez une salle pour afficher son occupation.");

        return View("Grille", model);
    }

    public async Task<IActionResult> VueGlobale()
    {
        var model = await _emploiTemps.ConstruireGrilleAsync(
            "global",
            "Vue globale de l'emploi du temps",
            sousTitre: "Toutes les séances planifiées.");

        return View("Grille", model);
    }

    public async Task<IActionResult> ParExamen()
    {
        var model = await _emploiTemps.ConstruireGrilleAsync(
            "examen",
            "Emploi du temps des examens",
            q => q.Where(s => s.TypeSeance == SeanceType.Examen),
            null,
            null,
            "Vue d'ensemble de tous les examens planifiés.");

        return View("Grille", model);
    }

    public async Task<IActionResult> ParExamenClasse(int? classeId)
    {
        var options = await _emploiTemps.OptionsClassesAsync();
        var filtre = classeId?.ToString();
        var model = await _emploiTemps.ConstruireGrilleAsync(
            "examen-classe",
            "Examens par classe",
            q => q.Where(s => s.TypeSeance == SeanceType.Examen)
                  .Where(s => classeId.HasValue ? s.ClasseId == classeId.Value : true),
            filtre,
            options,
            classeId.HasValue
                ? $"Examens pour {options.FirstOrDefault(o => o.Value == filtre)?.Label}"
                : "Sélectionnez une classe pour voir ses examens.");

        return View("Grille", model);
    }

    public async Task<IActionResult> Conflits()
    {
        var seances = await _context.Seances
            .Include(s => s.Classe)
            .Include(s => s.Matiere)
            .Include(s => s.Prof)
            .Include(s => s.Salle)
            .ToListAsync();

        return View(_conflicts.DetecterConflits(seances));
    }
}
