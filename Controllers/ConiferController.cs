using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ConiferApp.Data;
using ConiferApp.Models;

namespace ConiferApp.Controllers
{
    public class ConiferController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ConiferController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string sortOrder, string searchString, string currentFilter, int? pageNumber)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = sortOrder == "name_desc" ? "" : "name_desc";
            ViewData["HeightSortParm"] = sortOrder == "Height" ? "height_desc" : "Height";
            ViewData["AgeSortParm"] = sortOrder == "Age" ? "age_desc" : "Age";
            ViewData["SpeciesSortParm"] = sortOrder == "Species" ? "species_desc" : "Species";
            ViewData["CurrentFilter"] = searchString ?? currentFilter;
            if (searchString != null) pageNumber = 1;

            var query = _context.Conifers.Include(c => c.Species).Include(c => c.SoilType).Include(c => c.HabitatRegion).AsQueryable();
            
            if (!string.IsNullOrEmpty(searchString))
                query = query.Where(c => c.Name.Contains(searchString) || c.Description!.Contains(searchString) || c.Species!.Name.Contains(searchString));

            query = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(c => c.Name),
                "Height" => query.OrderBy(c => c.Height),
                "height_desc" => query.OrderByDescending(c => c.Height),
                "Age" => query.OrderBy(c => c.Age),
                "age_desc" => query.OrderByDescending(c => c.Age),
                "Species" => query.OrderBy(c => c.Species!.Name),
                "species_desc" => query.OrderByDescending(c => c.Species!.Name),
                _ => query.OrderBy(c => c.Name)
            };

            return View(await PaginatedList<Conifer>.CreateAsync(query.AsNoTracking(), pageNumber ?? 1, 10));
        }

        public async Task<IActionResult> Details(int? id)
        {
            var conifer = await _context.Conifers.Include(c => c.Species).Include(c => c.SoilType).Include(c => c.HabitatRegion).FirstOrDefaultAsync(m => m.Id == id);
            return conifer == null ? NotFound() : View(conifer);
        }

        [Authorize]
        public IActionResult Create()
        {
            ViewData["SpeciesId"] = new SelectList(_context.Species, "Id", "Name");
            ViewData["SoilTypeId"] = new SelectList(_context.SoilTypes, "Id", "Name");
            ViewData["HabitatRegionId"] = new SelectList(_context.HabitatRegions, "Id", "Name");
            return View();
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Height,Age,SpeciesId,SoilTypeId,HabitatRegionId")] Conifer conifer)
        {
            if (!ModelState.IsValid)
            {
                ViewData["SpeciesId"] = new SelectList(_context.Species, "Id", "Name", conifer.SpeciesId);
                ViewData["SoilTypeId"] = new SelectList(_context.SoilTypes, "Id", "Name", conifer.SoilTypeId);
                ViewData["HabitatRegionId"] = new SelectList(_context.HabitatRegions, "Id", "Name", conifer.HabitatRegionId);
                return View(conifer);
            }
            _context.Add(conifer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            var conifer = await _context.Conifers.FindAsync(id);
            if (conifer == null) return NotFound();
            ViewData["SpeciesId"] = new SelectList(_context.Species, "Id", "Name", conifer.SpeciesId);
            ViewData["SoilTypeId"] = new SelectList(_context.SoilTypes, "Id", "Name", conifer.SoilTypeId);
            ViewData["HabitatRegionId"] = new SelectList(_context.HabitatRegions, "Id", "Name", conifer.HabitatRegionId);
            return View(conifer);
        }

        [Authorize]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Height,Age,SpeciesId,SoilTypeId,HabitatRegionId")] Conifer conifer)
        {
            if (id != conifer.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["SpeciesId"] = new SelectList(_context.Species, "Id", "Name", conifer.SpeciesId);
                ViewData["SoilTypeId"] = new SelectList(_context.SoilTypes, "Id", "Name", conifer.SoilTypeId);
                ViewData["HabitatRegionId"] = new SelectList(_context.HabitatRegions, "Id", "Name", conifer.HabitatRegionId);
                return View(conifer);
            }
            try
            {
                _context.Update(conifer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Conifers.Any(e => e.Id == conifer.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            var conifer = await _context.Conifers.Include(c => c.Species).Include(c => c.SoilType).Include(c => c.HabitatRegion).FirstOrDefaultAsync(m => m.Id == id);
            return conifer == null ? NotFound() : View(conifer);
        }

        [Authorize]
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var conifer = await _context.Conifers.FindAsync(id);
            if (conifer != null)
            {
                _context.Conifers.Remove(conifer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
