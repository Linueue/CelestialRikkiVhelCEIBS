
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers;

public class EquipmentsController : Controller
{
    private readonly InventoryDbContext _context;
    public EquipmentsController(InventoryDbContext context) => _context = context;

    // Server-side Search/Filter by ItemName/AssetTag + Category
    public async Task<IActionResult> Index(string? searchString, int? categoryId)
    {
        var query = _context.Equipments.Include(e => e.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(e =>
                e.ItemName.Contains(searchString) ||
                e.AssetTag.Contains(searchString));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == categoryId.Value);
        }

        ViewBag.Categories = new SelectList(
            await _context.Categories.ToListAsync(), "Id", "Name", categoryId);
        ViewBag.CurrentSearch = searchString;

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
        return equipment == null ? NotFound() : View(equipment);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Equipment equipment)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategories(equipment.CategoryId);
            return View(equipment);
        }
        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null) return NotFound();
        await PopulateCategories(equipment.CategoryId);
        return View(equipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Equipment equipment)
    {
        if (id != equipment.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateCategories(equipment.CategoryId);
            return View(equipment);
        }
        _context.Equipments.Update(equipment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
        return equipment == null ? NotFound() : View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.BorrowRecords)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null) return NotFound();

        if (equipment.BorrowRecords.Any(r => !r.IsReturned))
        {
            ModelState.AddModelError(string.Empty,
                "Cannot delete equipment with active (unreturned) borrow records.");
            return View("Delete", equipment);
        }

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategories(int? selected = null)
    {
        ViewBag.CategoryId = new SelectList(
            await _context.Categories.ToListAsync(), "Id", "Name", selected);
    }
}
