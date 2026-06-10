using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class ProfsController : Controller
{
    private readonly SchoolContext _context;

    public ProfsController(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Profs.OrderBy(p => p.NomProf).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var prof = await _context.Profs.FirstOrDefaultAsync(m => m.ProfId == id);
        if (prof == null) return NotFound();

        return View(prof);
    }

    public async Task<IActionResult> Create()
    {
        await RemplirMatieresAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NomProf,Matiere,Tel")] Prof prof)
    {
        if (ModelState.IsValid)
        {
            _context.Add(prof);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await RemplirMatieresAsync(prof.Matiere);
        return View(prof);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var prof = await _context.Profs.FindAsync(id);
        if (prof == null) return NotFound();

        await RemplirMatieresAsync(prof.Matiere);
        return View(prof);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ProfId,NomProf,Matiere,Tel")] Prof prof)
    {
        if (id != prof.ProfId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(prof);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProfExists(prof.ProfId)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await RemplirMatieresAsync(prof.Matiere);
        return View(prof);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var prof = await _context.Profs.FirstOrDefaultAsync(m => m.ProfId == id);
        if (prof == null) return NotFound();

        return View(prof);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var prof = await _context.Profs.FindAsync(id);
        if (prof != null)
        {
            _context.Profs.Remove(prof);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task RemplirMatieresAsync(string? selection = null)
    {
        var matieres = await _context.Matieres
            .OrderBy(m => m.CodeMatiere)
            .Select(m => new { m.CodeMatiere, Label = m.CodeMatiere + " — " + m.NomMatiere })
            .ToListAsync();

        ViewData["Matiere"] = new SelectList(matieres, "CodeMatiere", "Label", selection);
    }

    private bool ProfExists(int id) => _context.Profs.Any(e => e.ProfId == id);
}
