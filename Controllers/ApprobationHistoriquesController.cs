// ApprobationHistoriquesController.cs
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
    public class ApprobationHistoriquesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprobationHistoriquesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ApprobationHistoriques
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.ApprobationHistoriques.Include(a => a.Planning);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: ApprobationHistoriques/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var approbationHistorique = await _context.ApprobationHistoriques
                .Include(a => a.Planning)
                .FirstOrDefaultAsync(m => m.IdAh == id);

            if (approbationHistorique == null) return NotFound();
            return View(approbationHistorique);
        }

        // GET: ApprobationHistoriques/Create
        public IActionResult Create()
        {
            ViewData["IdP"] = new SelectList(_context.Plannings, "IdP", "IdP");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAh,IdP,Niveau,Approbateur,Date,Approuve")] ApprobationHistorique approbationHistorique)
        {
            if (ModelState.IsValid)
            {
                _context.Add(approbationHistorique);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdP"] = new SelectList(_context.Plannings, "IdP", "IdP", approbationHistorique.IdP);
            return View(approbationHistorique);
        }

        // GET: ApprobationHistoriques/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var approbationHistorique = await _context.ApprobationHistoriques.FindAsync(id);
            if (approbationHistorique == null) return NotFound();

            ViewData["IdP"] = new SelectList(_context.Plannings, "IdP", "IdP", approbationHistorique.IdP);
            return View(approbationHistorique);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAh,IdP,Niveau,Approbateur,Date,Approuve")] ApprobationHistorique approbationHistorique)
        {
            if (id != approbationHistorique.IdAh) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(approbationHistorique);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApprobationHistoriqueExists(approbationHistorique.IdAh))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdP"] = new SelectList(_context.Plannings, "IdP", "IdP", approbationHistorique.IdP);
            return View(approbationHistorique);
        }

        // GET: ApprobationHistoriques/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var approbationHistorique = await _context.ApprobationHistoriques
                .Include(a => a.Planning)
                .FirstOrDefaultAsync(m => m.IdAh == id);

            if (approbationHistorique == null) return NotFound();
            return View(approbationHistorique);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var approbationHistorique = await _context.ApprobationHistoriques.FindAsync(id);
            if (approbationHistorique != null)
            {
                _context.ApprobationHistoriques.Remove(approbationHistorique);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApprobationHistoriqueExists(int id)
        {
            return _context.ApprobationHistoriques.Any(e => e.IdAh == id);
        }
    }
}