// PlanningsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SP_Emp.Data;
using SP_Emp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq;


namespace SP_Emp.Controllers
{
    public class PlanningsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlanningsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Plannings with filtering
        public async Task<IActionResult> Index(string dept, DateTime? dateFrom, DateTime? dateTo)
        {
            var query = _context.Plannings
                .Include(p => p.Departement)
                .Include(p => p.Categorie1)
                .Include(p => p.PlanningType)
                .Include(p => p.PlanningEmps)
                    .ThenInclude(pe => pe.Employee)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(dept))
            {
                query = query.Where(p => p.Dept == dept);
            }
            if (dateFrom.HasValue)
            {
                query = query.Where(p => p.Date_Debut >= dateFrom.Value);
            }
            if (dateTo.HasValue)
            {
                query = query.Where(p => p.Date_Fin <= dateTo.Value);
            }

            ViewBag.Departements = await _context.Departements.ToListAsync();
            return View(await query.ToListAsync());
        }

        // GET: Plannings/Create
        public async Task<IActionResult> Create(string id)
        {
            Planning p = new Planning();
            p.Type = id;
            await PopulateDropdowns();
            await PopulateDualListbox(null);
            return View(p);
        }

        // POST: Plannings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Planning planning)
        {
            // ✅ REMOVE NAVIGATION PROPERTY ERRORS
            ModelState.Remove("Categorie1");
            ModelState.Remove("Departement");
            ModelState.Remove("PlanningType");

            if (planning.SelectedEmployees == null || !planning.SelectedEmployees.Any())
            {
                ModelState.AddModelError("SelectedEmployees", "Veuillez sélectionner au moins un employé");
            }

            Console.WriteLine("========== CREATE PLANNING DEBUG ==========");
            Console.WriteLine($"Date_Debut: {planning.Date_Debut}");
            Console.WriteLine($"Date_Fin: {planning.Date_Fin}");
            Console.WriteLine($"Type: {planning.Type}");
            Console.WriteLine($"Dept: {planning.Dept}");
            Console.WriteLine($"Categorie: {planning.Categorie}");
            Console.WriteLine($"Demandeur: {planning.Demandeur}");
            Console.WriteLine($"SelectedEmployees: {planning.SelectedEmployees?.Count ?? 0}");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState INVALID:");
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"Key: {error.Key}");
                    foreach (var err in error.Value.Errors)
                    {
                        Console.WriteLine($"  Error: {err.ErrorMessage}");
                    }
                }

                await PopulateDropdowns();
                await PopulateDualListbox(planning.SelectedEmployees);
                return View(planning);
            }

            try
            {
                // Calculate derived values
                planning.Nb_Emp = planning.SelectedEmployees.Count;
                planning.Total_Hr = planning.Nb_Heure * planning.Nb_Emp;
                planning.Status = "Pending";
                planning.Confirme = false;
                planning.NiveauApproval = 0;

                Console.WriteLine("✅ Saving planning...");
                _context.Add(planning);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Planning saved with ID: {planning.IdP}");

                // Add selected employees
                foreach (var mat in planning.SelectedEmployees)
                {
                    _context.PlanningEmps.Add(new PlanningEmp
                    {
                        IdP = planning.IdP,
                        Mat = mat
                    });
                }
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Added {planning.SelectedEmployees.Count} employees");
                Console.WriteLine("========== SUCCESS ==========");

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                Console.WriteLine($"❌ Stack: {ex.StackTrace}");
                ModelState.AddModelError("", $"Erreur: {ex.Message}");

                await PopulateDropdowns();
                await PopulateDualListbox(planning.SelectedEmployees);
                return View(planning);
            }
        }
        // GET: Plannings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var planning = await _context.Plannings
                .Include(p => p.PlanningEmps)
                .FirstOrDefaultAsync(p => p.IdP == id);

            if (planning == null) return NotFound();

            planning.SelectedEmployees = planning.PlanningEmps
                .Select(pe => pe.Mat.GetValueOrDefault())
                .ToList();

            await PopulateDropdowns();
            await PopulateDualListbox(planning.SelectedEmployees);
            return View(planning);
        }

        // POST: Plannings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Planning planning)
        {
            if (id != planning.IdP) return NotFound();

            if (planning.SelectedEmployees == null || !planning.SelectedEmployees.Any())
            {
                ModelState.AddModelError("SelectedEmployees", "Veuillez sélectionner au moins un employé");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Calculate derived values
                    planning.Nb_Emp = planning.SelectedEmployees.Count;
                    planning.Total_Hr = planning.Nb_Heure * planning.Nb_Emp;

                    // Update planning
                    _context.Update(planning);

                    // Update employees
                    var existingEmployees = await _context.PlanningEmps
                        .Where(pe => pe.IdP == id)
                        .ToListAsync();

                    _context.PlanningEmps.RemoveRange(existingEmployees);

                    foreach (var mat in planning.SelectedEmployees)
                    {
                        _context.PlanningEmps.Add(new PlanningEmp
                        {
                            IdP = planning.IdP,
                            Mat = mat
                        });
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!PlanningExists(planning.IdP))
                    {
                        return NotFound();
                    }
                    else
                    {
                        ModelState.AddModelError("", $"Concurrency error: {ex.Message}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating planning: {ex.Message}");
                }
            }

            await PopulateDropdowns();
            await PopulateDualListbox(planning.SelectedEmployees);
            return View(planning);
        }

        // GET: Plannings/Details/5 (No changes needed)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var planning = await _context.Plannings
                .Include(p => p.Categorie1)
                .Include(p => p.Departement)
                .Include(p => p.PlanningType)
                .Include(p => p.PlanningEmps)
                    .ThenInclude(pe => pe.Employee)
                .FirstOrDefaultAsync(m => m.IdP == id);

            if (planning == null) return NotFound();

            return View(planning);
        }

        // POST: Plannings/Delete/5 (No changes needed)
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var planning = await _context.Plannings.FindAsync(id);
            if (planning == null)
            {
                return NotFound();
            }

            // Remove related PlanningEmps
            var relatedEmployees = _context.PlanningEmps.Where(pe => pe.IdP == id);
            _context.PlanningEmps.RemoveRange(relatedEmployees);

            // Remove the planning
            _context.Plannings.Remove(planning);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // POST: Plannings/BulkDelete (No changes needed)
        [HttpPost]
        public async Task<IActionResult> BulkDelete(int[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                return BadRequest("No planning IDs provided.");
            }

            // Convert to nullable int list for comparison
            var nullableIds = ids.Select(id => (int?)id).ToList();

            var plannings = _context.Plannings
                .Where(p => nullableIds.Contains(p.IdP))
                .ToList();

            var relatedEmps = _context.PlanningEmps
                .Where(pe => nullableIds.Contains(pe.IdP))
                .ToList();

            _context.PlanningEmps.RemoveRange(relatedEmps);
            _context.Plannings.RemoveRange(plannings);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        private bool PlanningExists(int id)
        {
            return _context.Plannings.Any(e => e.IdP == id);
        }

        private async Task PopulateDropdowns()
        {
            ViewBag.Categorie = new SelectList(await _context.Categories.ToListAsync(), "Categorie", "Categorie");
            ViewBag.Dept = new SelectList(await _context.Departements.ToListAsync(), "Dept", "Dept");
            ViewBag.Type = new SelectList(await _context.PlanningTypes.ToListAsync(), "Type", "Type");
        }

        private async Task PopulateDualListbox(List<int> selectedEmployeeIds)
        {
            var allEmployees = await _context.Employees
                .Where(e => e.Actif == true)
                .ToListAsync();

            ViewBag.AvailableEmployees = allEmployees
                .Where(e => selectedEmployeeIds == null || !selectedEmployeeIds.Contains(e.Mat))
                .ToList();

            ViewBag.SelectedEmployees = allEmployees
                .Where(e => selectedEmployeeIds != null && selectedEmployeeIds.Contains(e.Mat))
                .ToList();
        }
    }
}
