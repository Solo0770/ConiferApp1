using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConiferApp.Data;
using ConiferApp.Models;

namespace ConiferApp.Controllers
{
    public class HabitatRegionController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HabitatRegionController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string sortOrder, string searchString, string currentFilter, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = sortOrder == "name_desc" ? "" : "name_desc";
            ViewData["CountrySortParm"] = sortOrder == "Country" ? "country_desc" : "Country";
            ViewData["CurrentFilter"] = searchString ?? currentFilter;
            if (searchString != null) pageNumber = 1;

            var query = _context.HabitatRegions.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(hr => hr.Name.Contains(searchString) || hr.Country!.Contains(searchString) || hr.Description!.Contains(searchString));

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(hr => hr.Name),
                "Country" => query.OrderBy(hr => hr.Country),
                "country_desc" => query.OrderByDescending(hr => hr.Country),
                _ => query.OrderBy(hr => hr.Name)
            };

            return View(await PaginatedList<HabitatRegion>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, 10));
        }

        public async Task<IActionResult> Details(int? id)
        {
            var habitatRegion = await _context.HabitatRegions.Include(hr => hr.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return habitatRegion == null ? NotFound() : View(habitatRegion);
        }

        [Authorize]
        public IActionResult Create() => View();

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Country,Description")] HabitatRegion habitatRegion)
        {
            if (!ModelState.IsValid) return View(habitatRegion);
            _context.Add(habitatRegion);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            var habitatRegion = await _context.HabitatRegions.FindAsync(id);
            return habitatRegion == null ? NotFound() : View(habitatRegion);
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Country,Description")] HabitatRegion habitatRegion)
        {
            if (id != habitatRegion.Id) return NotFound();
            if (!ModelState.IsValid) return View(habitatRegion);
            try
            {
                _context.Update(habitatRegion);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.HabitatRegions.Any(e => e.Id == habitatRegion.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            var habitatRegion = await _context.HabitatRegions.Include(hr => hr.Conifers).FirstOrDefaultAsync(m => m.Id == id);
            return habitatRegion == null ? NotFound() : View(habitatRegion);
        }

        [Authorize]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habitatRegion = await _context.HabitatRegions.FindAsync(id);
            if (habitatRegion != null)
            {
                _context.HabitatRegions.Remove(habitatRegion);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
