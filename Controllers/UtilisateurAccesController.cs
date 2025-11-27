// UtilisateurAccesController.cs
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
    public class UtilisateurAccesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UtilisateurAccesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: UtilisateurAcces
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.UtilisateurAcces
                .Include(u => u.Acce)
                .Include(u => u.Utilisateur1);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: UtilisateurAcces/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var utilisateurAcce = await _context.UtilisateurAcces
                .Include(u => u.Acce)
                .Include(u => u.Utilisateur1)
                .FirstOrDefaultAsync(m => m.IdAu == id);

            if (utilisateurAcce == null) return NotFound();
            return View(utilisateurAcce);
        }

        // GET: UtilisateurAcces/Create
        public IActionResult Create()
        {
            ViewData["Acces"] = new SelectList(_context.Acces, "Acces", "Acces");
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAu,Utilisateur,Acces")] UtilisateurAcce utilisateurAcce)
        {
            if (ModelState.IsValid)
            {
                _context.Add(utilisateurAcce);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Acces"] = new SelectList(_context.Acces, "Acces", "Acces", utilisateurAcce.Acces);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", utilisateurAcce.Utilisateur);
            return View(utilisateurAcce);
        }

        // GET: UtilisateurAcces/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var utilisateurAcce = await _context.UtilisateurAcces.FindAsync(id);
            if (utilisateurAcce == null) return NotFound();

            ViewData["Acces"] = new SelectList(_context.Acces, "Acces", "Acces", utilisateurAcce.Acces);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", utilisateurAcce.Utilisateur);
            return View(utilisateurAcce);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAu,Utilisateur,Acces")] UtilisateurAcce utilisateurAcce)
        {
            if (id != utilisateurAcce.IdAu) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(utilisateurAcce);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UtilisateurAcceExists(utilisateurAcce.IdAu))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["Acces"] = new SelectList(_context.Acces, "Acces", "Acces", utilisateurAcce.Acces);
            ViewData["Utilisateur"] = new SelectList(_context.Utilisateurs, "Utilisateur", "Utilisateur", utilisateurAcce.Utilisateur);
            return View(utilisateurAcce);
        }

        // GET: UtilisateurAcces/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var utilisateurAcce = await _context.UtilisateurAcces
                .Include(u => u.Acce)
                .Include(u => u.Utilisateur1)
                .FirstOrDefaultAsync(m => m.IdAu == id);

            if (utilisateurAcce == null) return NotFound();
            return View(utilisateurAcce);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var utilisateurAcce = await _context.UtilisateurAcces.FindAsync(id);
            if (utilisateurAcce != null)
            {
                _context.UtilisateurAcces.Remove(utilisateurAcce);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UtilisateurAcceExists(int id)
        {
            return _context.UtilisateurAcces.Any(e => e.IdAu == id);
        }
    }
}