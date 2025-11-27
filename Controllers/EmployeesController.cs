// EmployeesController.cs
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
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Employees
                .Include(e => e.Categorie1)
                .Include(e => e.Departement);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Categorie1)
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(m => m.Mat == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["Categorie"] = new SelectList(_context.Categories, "Categorie", "Categorie");
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Mat,Nom,Prenom,DateEmb,Dept,Sh,Actif,TotalHs,TotalChomage,Categorie")] Employee employee)
        {
            if (ModelState.IsValid) // UNCOMMENT THIS
            {
                try
                {
                    _context.Add(employee);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!EmployeeExists(employee.Mat))
                        return NotFound();
                    ModelState.AddModelError("", "Concurrency error: " + ex.Message);
                }
            }

        ViewData["Categorie"] = new SelectList(_context.Categories, "Categorie", "Categorie", employee.Categorie);
        ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", employee.Dept);
        return View(employee);
        }




        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            ViewData["Categorie"] = new SelectList(_context.Categories, "Categorie", "Categorie", employee.Categorie);
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", employee.Dept);
            return View(employee);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Mat,Nom,Prenom,DateEmb,Dept,Sh,Actif,TotalHs,TotalChomage,Categorie")] Employee employee)
        {

            if (id != employee.Mat) return NotFound();

            if (ModelState.IsValid) // UNCOMMENT THIS
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!EmployeeExists(employee.Mat))
                        return NotFound();
                    ModelState.AddModelError("", "Concurrency error: " + ex.Message);
                }
            }
            // Reload dropdowns on error
            ViewData["Categorie"] = new SelectList(_context.Categories, "Categorie", "Categorie", employee.Categorie);
            ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", employee.Dept);
            return View(employee);

            //if (ModelState.IsValid)
            //{
            //    try
            //    {
            //        // Attach and update directly
            //_context.Update(employee);
            //await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
            //    }
            //    catch (DbUpdateConcurrencyException)
            //    {
            //        if (!EmployeeExists(employee.Mat))
            //            return NotFound();
            //        throw;
            //    }
            //}

            //ViewData["Categorie"] = new SelectList(_context.Categories, "Categorie", "Categorie", employee.Categorie);
            //ViewData["Dept"] = new SelectList(_context.Departements, "Dept", "Dept", employee.Dept);
            //return View(employee);
        }



        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Categorie1)
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(m => m.Mat == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.Mat == id);
        }
    }
}
