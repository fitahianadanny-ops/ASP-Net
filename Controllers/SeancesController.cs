using System.Text.Json;
using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using GestionEmploiTemps.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class SeancesController : Controller
{
    private readonly SchoolContext _context;
    private readonly SeanceConflictService _conflicts;

    public SeancesController(SchoolContext context, SeanceConflictService conflicts)
    {
        _context = context;
        _conflicts = conflicts;
    }

    public async Task<IActionResult> Index()
    {
        var seances = await _context.Seances
            .Include(s => s.Classe)
            .Include(s => s.Matiere)
            .Include(s => s.Prof)
            .Include(s => s.Salle)
            .OrderBy(s => s.Jour)
            .ThenBy(s => s.HeureDebut)
            .ToListAsync();

        return View(seances);
    }

    public async Task<IActionResult> Create()
    {
        await RemplirListesAsync();
        var debut = HorairesHelper.Creneaux[0].Debut;
        var fin = HorairesHelper.Creneaux[0].Fin;
        return View(new Seance { HeureDebut = debut, HeureFin = fin });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Jour,ClasseId,CodeMatiere,ProfId,NumSalle,TypeSeance,DescriptionConference,NomAssociation")] Seance seance,
        string creneauHoraire)
    {
        AppliquerCreneau(seance, creneauHoraire);
        seance.NumSalle = FieldFormatHelper.NormaliserNumSalle(seance.NumSalle);
        await ValiderEtCoordonnerAsync(seance);

        if (ModelState.IsValid)
        {
            _context.Add(seance);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await RemplirListesAsync(seance);
        ViewData["CreneauHoraire"] = creneauHoraire;
        return View(seance);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var seance = await _context.Seances.FindAsync(id);
        if (seance == null) return NotFound();

        await RemplirListesAsync(seance);
        ViewData["CreneauHoraire"] = FormatCreneauValue(seance.HeureDebut, seance.HeureFin);
        return View(seance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("SeanceId,Jour,ClasseId,CodeMatiere,ProfId,NumSalle,TypeSeance,DescriptionConference,NomAssociation")] Seance seance,
        string creneauHoraire)
    {
        if (id != seance.SeanceId) return NotFound();

        AppliquerCreneau(seance, creneauHoraire);
        seance.NumSalle = FieldFormatHelper.NormaliserNumSalle(seance.NumSalle);
        await ValiderEtCoordonnerAsync(seance, seance.SeanceId);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(seance);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SeanceExists(seance.SeanceId)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await RemplirListesAsync(seance);
        ViewData["CreneauHoraire"] = creneauHoraire;
        return View(seance);
    }

    [HttpGet]
    public async Task<IActionResult> MatieresParClasse(int classeId)
    {
        var codes = await _context.ClasseMatieres
            .Where(cm => cm.ClasseId == classeId)
            .Select(cm => cm.CodeMatiere)
            .OrderBy(c => c)
            .ToListAsync();

        if (codes.Count == 0)
        {
            codes = await _context.Matieres.Select(m => m.CodeMatiere).OrderBy(c => c).ToListAsync();
        }

        return Json(codes);
    }

    [HttpGet]
    public async Task<IActionResult> ProfsParMatiere(string codeMatiere)
    {
        var code = FieldFormatHelper.NormaliserCodeMatiere(codeMatiere);
        var profs = await _context.Profs
            .Where(p => p.Matiere == code)
            .OrderBy(p => p.NomProf)
            .Select(p => new { p.ProfId, p.NomProf })
            .ToListAsync();

        return Json(profs);
    }

    private async Task ValiderEtCoordonnerAsync(Seance seance, int? seanceIdExclue = null)
    {
        if (seance.HeureFin <= seance.HeureDebut)
        {
            ModelState.AddModelError(string.Empty, "Créneau horaire invalide.");
        }

        if (seance.TypeSeance == SeanceType.Conference &&
            string.IsNullOrWhiteSpace(seance.DescriptionConference))
        {
            ModelState.AddModelError(nameof(Seance.DescriptionConference),
                "La description est obligatoire pour une conférence.");
        }

        if (seance.TypeSeance == SeanceType.Club &&
            string.IsNullOrWhiteSpace(seance.NomAssociation))
        {
            ModelState.AddModelError(nameof(Seance.NomAssociation),
                "Le nom de l'association est obligatoire pour un club.");
        }

        // Validate required fields for non-Club types (Cours, Examen, Conference)
        if (seance.TypeSeance != SeanceType.Club)
        {
            if (seance.ClasseId == 0)
            {
                ModelState.AddModelError(nameof(Seance.ClasseId), "La classe est obligatoire.");
            }
            if (string.IsNullOrWhiteSpace(seance.CodeMatiere))
            {
                ModelState.AddModelError(nameof(Seance.CodeMatiere), "La matière est obligatoire.");
            }
            if (seance.ProfId == 0)
            {
                ModelState.AddModelError(nameof(Seance.ProfId), "Le professeur est obligatoire.");
            }
            if (string.IsNullOrWhiteSpace(seance.NumSalle))
            {
                ModelState.AddModelError(nameof(Seance.NumSalle), "La salle est obligatoire.");
            }

            var profOk = await _context.Profs.AnyAsync(p =>
                p.ProfId == seance.ProfId && p.Matiere == seance.CodeMatiere);
            if (!profOk)
            {
                ModelState.AddModelError(nameof(Seance.ProfId),
                    "Le professeur choisi n'enseigne pas cette matière.");
            }
        }
        else
        {
            // For Club type, only salle and jour are required
            if (string.IsNullOrWhiteSpace(seance.NumSalle))
            {
                ModelState.AddModelError(nameof(Seance.NumSalle), "La salle est obligatoire.");
            }
        }

        // Examen is treated like Cours (regular classes)
        // No additional specific validation needed

        if (ModelState.IsValid)
        {
            var existantes = await _context.Seances.AsNoTracking().ToListAsync();
            foreach (var message in _conflicts.ValiderSeance(seance, existantes, seanceIdExclue))
            {
                ModelState.AddModelError(string.Empty, message);
            }
        }
    }

    private static void AppliquerCreneau(Seance seance, string? creneauHoraire)
    {
        if (string.IsNullOrWhiteSpace(creneauHoraire)) return;

        var parts = creneauHoraire.Split('|');
        if (parts.Length != 2) return;

        if (TimeOnly.TryParse(parts[0], out var debut) && TimeOnly.TryParse(parts[1], out var fin))
        {
            seance.HeureDebut = debut;
            seance.HeureFin = fin;
        }
    }

    private static string FormatCreneauValue(TimeOnly debut, TimeOnly fin) =>
        $"{debut:HH\\:mm}|{fin:HH\\:mm}";

    private async Task RemplirListesAsync(Seance? seance = null)
    {
        ViewData["ClasseId"] = new SelectList(
            await _context.Classes
                .OrderBy(c => c.Parcours)
                .Select(c => new
                {
                    c.ClasseId,
                    Label = c.Parcours + " " + c.Mention + " " + c.Niveau + " (" + c.Cycle + ")"
                })
                .ToListAsync(),
            "ClasseId",
            "Label",
            seance?.ClasseId);

        var matieres = await _context.Matieres
            .OrderBy(m => m.CodeMatiere)
            .Select(m => new { m.CodeMatiere, Label = m.CodeMatiere + " — " + m.NomMatiere })
            .ToListAsync();

        ViewData["CodeMatiere"] = new SelectList(matieres, "CodeMatiere", "Label", seance?.CodeMatiere);

        ViewData["ProfId"] = new SelectList(
            await _context.Profs.OrderBy(p => p.NomProf).ToListAsync(),
            nameof(Prof.ProfId),
            nameof(Prof.NomProf),
            seance?.ProfId);

        ViewData["NumSalle"] = new SelectList(
            await _context.Salles
                .OrderBy(s => s.NumSalle)
                .Select(s => new
                {
                    s.NumSalle,
                    Label = "Salle " + s.NumSalle + " — Bât. " + s.Batiment + ", étage " + s.NumEtage
                })
                .ToListAsync(),
            "NumSalle",
            "Label",
            seance?.NumSalle);

        ViewData["TypeSeance"] = new SelectList(
            Enum.GetValues(typeof(SeanceType)).Cast<SeanceType>()
                .Select(t => new { Value = (int)t, Text = HorairesHelper.SeanceTypeLabel(t) }),
            "Value",
            "Text",
            seance is null ? (int)SeanceType.Cours : (int)seance.TypeSeance);

        ViewData["Jour"] = new SelectList(
            HorairesHelper.JoursOuvrables.Select(j => new { Value = (int)j, Text = HorairesHelper.JourLabel(j) }),
            "Value",
            "Text",
            seance is null ? (int)DayOfWeek.Monday : (int)seance.Jour);

        ViewData["Creneaux"] = HorairesHelper.Creneaux
            .Select(c => new SelectListItem
            {
                Value = FormatCreneauValue(c.Debut, c.Fin),
                Text = HorairesHelper.FormatPlage(c.Debut, c.Fin),
                Selected = seance is not null && seance.HeureDebut == c.Debut && seance.HeureFin == c.Fin
            })
            .ToList();

        var allProfs = await _context.Profs.AsNoTracking().ToListAsync();
        var profsParMatiere = allProfs
            .GroupBy(p => p.Matiere)
            .ToDictionary(g => g.Key, g => g.Select(p => new { p.ProfId, p.NomProf }).ToList());

        ViewData["ProfsParMatiereJson"] = JsonSerializer.Serialize(
            profsParMatiere,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    }

    private bool SeanceExists(int id) => _context.Seances.Any(e => e.SeanceId == id);
}
