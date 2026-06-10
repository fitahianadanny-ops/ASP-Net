using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class SallesController : Controller
{
    private readonly SchoolContext _context;

    public SallesController(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Salles.OrderBy(s => s.NumSalle).ToListAsync());
    }

    public async Task<IActionResult> Details(string? id)
    {
        if (id == null) return NotFound();

        var salle = await _context.Salles.FirstOrDefaultAsync(m => m.NumSalle == id);
        if (salle == null) return NotFound();

        return View(salle);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("NumSalle,Batiment,NumEtage")] Salle salle)
    {
        NormaliserSalle(salle);

        if (ModelState.IsValid)
        {
            _context.Add(salle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(salle);
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (id == null) return NotFound();

        var salle = await _context.Salles.FindAsync(id);
        if (salle == null) return NotFound();
        return View(salle);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("NumSalle,Batiment,NumEtage")] Salle salle)
    {
        if (id != salle.NumSalle) return NotFound();

        salle.Batiment = FieldFormatHelper.NormaliserBatiment(salle.Batiment);

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(salle);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalleExists(salle.NumSalle)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(salle);
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (id == null) return NotFound();

        var salle = await _context.Salles.FirstOrDefaultAsync(m => m.NumSalle == id);
        if (salle == null) return NotFound();

        return View(salle);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var salle = await _context.Salles.FindAsync(id);
        if (salle != null)
        {
            _context.Salles.Remove(salle);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private static void NormaliserSalle(Salle salle)
    {
        salle.NumSalle = FieldFormatHelper.NormaliserNumSalle(salle.NumSalle);
        salle.Batiment = FieldFormatHelper.NormaliserBatiment(salle.Batiment);
    }

    private bool SalleExists(string id) => _context.Salles.Any(e => e.NumSalle == id);
}
