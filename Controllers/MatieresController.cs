using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class MatieresController : Controller
{
    private readonly SchoolContext _context;

    public MatieresController(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Matieres.OrderBy(m => m.CodeMatiere).ToListAsync());
    }

    public async Task<IActionResult> Details(string? id)
    {
        if (id == null) return NotFound();

        var matiere = await _context.Matieres.FirstOrDefaultAsync(m => m.CodeMatiere == id);
        if (matiere == null) return NotFound();

        return View(matiere);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CodeMatiere,NomMatiere,DureeHeuresSemaine")] Matiere matiere)
    {
        matiere.CodeMatiere = FieldFormatHelper.NormaliserCodeMatiere(matiere.CodeMatiere);

        if (ModelState.IsValid)
        {
            _context.Add(matiere);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(matiere);
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (id == null) return NotFound();

        var matiere = await _context.Matieres.FindAsync(id);
        if (matiere == null) return NotFound();
        return View(matiere);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [Bind("CodeMatiere,NomMatiere,DureeHeuresSemaine")] Matiere matiere)
    {
        if (id != matiere.CodeMatiere) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(matiere);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatiereExists(matiere.CodeMatiere)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(matiere);
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (id == null) return NotFound();

        var matiere = await _context.Matieres.FirstOrDefaultAsync(m => m.CodeMatiere == id);
        if (matiere == null) return NotFound();

        return View(matiere);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var matiere = await _context.Matieres.FindAsync(id);
        if (matiere != null)
        {
            _context.Matieres.Remove(matiere);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool MatiereExists(string id) => _context.Matieres.Any(e => e.CodeMatiere == id);
}
