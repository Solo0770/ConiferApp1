using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConiferApp.Data;
using ConiferApp.Models;

namespace ConiferApp.Controllers
{
    public class SpeciesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SpeciesController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string sortOrder, string searchString, string currentFilter, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = sortOrder == "name_desc" ? "" : "name_desc";
            ViewData["ScientificNameSortParm"] = sortOrder == "ScientificName" ? "scientificname_desc" : "ScientificName";
            ViewData["CurrentFilter"] = searchString ?? currentFilter;
            if (searchString != null) pageNumber = 1;

            var query = _context.Species.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(s => s.Name.Contains(searchString) || s.ScientificName!.Contains(searchString) || s.Description!.Contains(searchString));

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(s => s.Name),
                "ScientificName" => query.OrderBy(s => s.ScientificName),
                "scientificname_desc" => query.OrderByDescending(s => s.ScientificName),
                _ => query.OrderBy(s => s.Name)
            };

            return View(await PaginatedList<Species>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, 10));
        }

        public async Task<IActionResult> Details(int? id)
        {
            var species = await _context.Species.Include(s => s.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return species == null ? NotFound() : View(species);
        }

        [Authorize]
        public IActionResult Create() => View();

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,ScientificName,Description")] Species species)
        {
            if (!ModelState.IsValid) return View(species);
            _context.Add(species);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            var species = await _context.Species.FindAsync(id);
            return species == null ? NotFound() : View(species);
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ScientificName,Description")] Species species)
        {
            if (id != species.Id) return NotFound();
            if (!ModelState.IsValid) return View(species);
            try
            {
                _context.Update(species);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Species.Any(e => e.Id == species.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            var species = await _context.Species.Include(s => s.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return species == null ? NotFound() : View(species);
        }

        [Authorize]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var species = await _context.Species.FindAsync(id);
            if (species != null)
            {
                _context.Species.Remove(species);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
