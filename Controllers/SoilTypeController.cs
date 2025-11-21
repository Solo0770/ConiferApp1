using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConiferApp.Data;
using ConiferApp.Models;

namespace ConiferApp.Controllers
{
    public class SoilTypeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SoilTypeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string sortOrder, string searchString, string currentFilter, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = sortOrder == "name_desc" ? "" : "name_desc";
            ViewData["PhLevelSortParm"] = sortOrder == "PhLevel" ? "phlevel_desc" : "PhLevel";
            ViewData["CurrentFilter"] = searchString ?? currentFilter;
            if (searchString != null) pageNumber = 1;

            var query = _context.SoilTypes.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(st => st.Name.Contains(searchString) || st.Description!.Contains(searchString) || st.PhLevel!.Contains(searchString));

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(st => st.Name),
                "PhLevel" => query.OrderBy(st => st.PhLevel),
                "phlevel_desc" => query.OrderByDescending(st => st.PhLevel),
                _ => query.OrderBy(st => st.Name)
            };

            return View(await PaginatedList<SoilType>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, 10));
        }

        public async Task<IActionResult> Details(int? id)
        {
            var soilType = await _context.SoilTypes.Include(st => st.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return soilType == null ? NotFound() : View(soilType);
        }

        [Authorize]
        public IActionResult Create() => View();

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,PhLevel")] SoilType soilType)
        {
            if (!ModelState.IsValid) return View(soilType);
            _context.Add(soilType);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            var soilType = await _context.SoilTypes.FindAsync(id);
            return soilType == null ? NotFound() : View(soilType);
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,PhLevel")] SoilType soilType)
        {
            if (id != soilType.Id) return NotFound();
            if (!ModelState.IsValid) return View(soilType);
            try
            {
                _context.Update(soilType);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.SoilTypes.Any(e => e.Id == soilType.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            var soilType = await _context.SoilTypes.Include(st => st.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return soilType == null ? NotFound() : View(soilType);
        }

        [Authorize]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var soilType = await _context.SoilTypes.FindAsync(id);
            if (soilType != null)
            {
                _context.SoilTypes.Remove(soilType);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
