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
    public class Utilisateur1Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public Utilisateur1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Utilisateur1
        public async Task<IActionResult> Index()
        {
            return View(await _context.Utilisateurs.ToListAsync());
        }

        // GET: Utilisateur1/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur1 = await _context.Utilisateurs
                .FirstOrDefaultAsync(m => m.Utilisateur == id);
            if (utilisateur1 == null)
            {
                return NotFound();
            }

            return View(utilisateur1);
        }

        // GET: Utilisateur1/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Utilisateur1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Utilisateur,MotdePasse")] Utilisateur1 utilisateur1)
        {
            if (ModelState.IsValid)
            {
                _context.Add(utilisateur1);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(utilisateur1);
        }

        // GET: Utilisateur1/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur1 = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur1 == null)
            {
                return NotFound();
            }
            return View(utilisateur1);
        }

        // POST: Utilisateur1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Utilisateur,MotdePasse")] Utilisateur1 utilisateur1)
        {
            if (id != utilisateur1.Utilisateur)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(utilisateur1);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Utilisateur1Exists(utilisateur1.Utilisateur))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(utilisateur1);
        }

        // GET: Utilisateur1/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateur1 = await _context.Utilisateurs
                .FirstOrDefaultAsync(m => m.Utilisateur == id);
            if (utilisateur1 == null)
            {
                return NotFound();
            }

            return View(utilisateur1);
        }

        // POST: Utilisateur1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var utilisateur1 = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur1 != null)
            {
                _context.Utilisateurs.Remove(utilisateur1);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Utilisateur1Exists(string id)
        {
            return _context.Utilisateurs.Any(e => e.Utilisateur == id);
        }
    }
}
