using GestionEmploiTemps.Data;
using GestionEmploiTemps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEmploiTemps.Controllers;

public class ClassesController : Controller
{
    private readonly SchoolContext _context;

    public ClassesController(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Classes.OrderBy(c => c.Parcours).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var classe = await _context.Classes.FirstOrDefaultAsync(m => m.ClasseId == id);
        if (classe == null) return NotFound();

        return View(classe);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Parcours,Mention,Niveau,Cycle")] Classe classe)
    {
        if (ModelState.IsValid)
        {
            _context.Add(classe);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(classe);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var classe = await _context.Classes.FindAsync(id);
        if (classe == null) return NotFound();
        return View(classe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ClasseId,Parcours,Mention,Niveau,Cycle")] Classe classe)
    {
        if (id != classe.ClasseId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(classe);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClasseExists(classe.ClasseId)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(classe);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var classe = await _context.Classes.FirstOrDefaultAsync(m => m.ClasseId == id);
        if (classe == null) return NotFound();

        return View(classe);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var classe = await _context.Classes.FindAsync(id);
        if (classe != null)
        {
            _context.Classes.Remove(classe);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Matieres(int? id)
    {
        if (id == null) return NotFound();

        var classe = await _context.Classes.FindAsync(id);
        if (classe == null) return NotFound();

        var toutesMatieres = await _context.Matieres.OrderBy(m => m.CodeMatiere).ToListAsync();
        var selection = await _context.ClasseMatieres
            .Where(cm => cm.ClasseId == id)
            .Select(cm => cm.CodeMatiere)
            .ToListAsync();

        ViewBag.Classe = classe;
        ViewBag.Selection = selection;
        return View(toutesMatieres);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Matieres(int id, string[]? codeMatieres)
    {
        var classe = await _context.Classes.FindAsync(id);
        if (classe == null) return NotFound();

        var existantes = await _context.ClasseMatieres.Where(cm => cm.ClasseId == id).ToListAsync();
        _context.ClasseMatieres.RemoveRange(existantes);

        if (codeMatieres is not null)
        {
            foreach (var code in codeMatieres.Distinct())
            {
                var normalise = FieldFormatHelper.NormaliserCodeMatiere(code);
                if (await _context.Matieres.AnyAsync(m => m.CodeMatiere == normalise))
                {
                    _context.ClasseMatieres.Add(new ClasseMatiere
                    {
                        ClasseId = id,
                        CodeMatiere = normalise
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClasseExists(int id)
    {
        return _context.Classes.Any(e => e.ClasseId == id);
    }
}
