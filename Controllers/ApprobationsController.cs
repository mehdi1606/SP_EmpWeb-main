// ApprobationsController.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SP_Emp.Data;
using SP_Emp.Models;

namespace SP_Emp.Controllers
{
    public class ApprobationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprobationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Approbations
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Approbations
                .Include(a => a.Departement)
                .Include(a => a.Utilisateur1);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Approbations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var approbation = await _context.Approbations
                .Include(a => a.Departement)
                .Include(a => a.Utilisateur1)
                .FirstOrDefaultAsync(m => m.IdA == id);

            if (approbation == null) return NotFound();
            return View(approbation);
        }

        // GET: Approbations/Create
        public IActionResult Create()
        {
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept");
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdA,Dept,Utilisateur,Niveau,Designation")] Approbation approbation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(approbation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", approbation.Dept);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", approbation.Utilisateur);
            return View(approbation);
        }

        // GET: Approbations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var approbation = await _context.Approbations.FindAsync(id);
            if (approbation == null) return NotFound();

            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", approbation.Dept);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", approbation.Utilisateur);
            return View(approbation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdA,Dept,Utilisateur,Niveau,Designation")] Approbation approbation)
        {
            if (id != approbation.IdA) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(approbation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApprobationExists(approbation.IdA))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", approbation.Dept);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", approbation.Utilisateur);
            return View(approbation);
        }

        // GET: Approbations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var approbation = await _context.Approbations
                .Include(a => a.Departement)
                .Include(a => a.Utilisateur1)
                .FirstOrDefaultAsync(m => m.IdA == id);

            if (approbation == null) return NotFound();
            return View(approbation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var approbation = await _context.Approbations.FindAsync(id);
            if (approbation != null)
            {
                _context.Approbations.Remove(approbation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApprobationExists(int id)
        {
            return _context.Approbations.Any(e => e.IdA == id);
        }
    }
}
