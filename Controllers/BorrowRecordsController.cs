
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers;

public class BorrowRecordsController : Controller
{
    private readonly InventoryDbContext _context;
    public BorrowRecordsController(InventoryDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var records = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .OrderByDescending(r => r.BorrowDate)
            .ToListAsync();
        return View(records);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BorrowRecord record)
    {
        // Navigation properties are not bound — suppress their validation
        ModelState.Remove(nameof(record.Borrower));
        ModelState.Remove(nameof(record.Equipment));

        var equipment = await _context.Equipments.FindAsync(record.EquipmentId);

        if (equipment == null)
        {
            ModelState.AddModelError(string.Empty, "Selected equipment was not found.");
        }
        else if (!equipment.IsOperational)
        {
            ModelState.AddModelError(string.Empty,
                "Cannot borrow: selected equipment is under repair.");
        }
        else if (record.Quantity > equipment.AvailableStock)
        {
            ModelState.AddModelError(string.Empty,
                $"Insufficient stock. Only {equipment.AvailableStock} unit(s) available.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(record);
            return View(record);
        }

        // Business rule: deduct stock on borrow
        equipment!.AvailableStock -= record.Quantity;
        record.IsReturned = false;
        if (record.BorrowDate == default) record.BorrowDate = DateTime.Today;

        _context.BorrowRecords.Add(record);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();
        if (record.IsReturned) return RedirectToAction(nameof(Index));

        if (record.Equipment != null)
        {
            record.Equipment.AvailableStock += record.Quantity;
            if (record.Equipment.AvailableStock > record.Equipment.TotalQuantity)
                record.Equipment.AvailableStock = record.Equipment.TotalQuantity;
        }
        record.IsReturned = true;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Borrower)
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);
        return record == null ? NotFound() : View(record);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null) return NotFound();

        // If the record was still active, restore the stock so inventory stays accurate
        if (!record.IsReturned && record.Equipment != null)
        {
            record.Equipment.AvailableStock += record.Quantity;
            if (record.Equipment.AvailableStock > record.Equipment.TotalQuantity)
                record.Equipment.AvailableStock = record.Equipment.TotalQuantity;
        }

        _context.BorrowRecords.Remove(record);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdowns(BorrowRecord? record = null)
    {
        var equipmentList = await _context.Equipments
            .Select(e => new
            {
                e.Id,
                Display = e.IsOperational
                    ? e.ItemName + " - " + e.AssetTag + " (Stock: " + e.AvailableStock + ")"
                    : e.ItemName + " - " + e.AssetTag + " (UNDER REPAIR)"
            })
            .ToListAsync();

        ViewBag.EquipmentId = new SelectList(equipmentList, "Id", "Display", record?.EquipmentId);
        ViewBag.BorrowerId  = new SelectList(
            await _context.Borrowers.ToListAsync(), "Id", "FullName", record?.BorrowerId);
    }
}
