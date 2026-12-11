
using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Asset tag is required.")]
    [StringLength(20)]
    [Display(Name = "Asset Tag")]
    public string AssetTag { get; set; } = string.Empty;

    [Required(ErrorMessage = "Item name is required.")]
    [StringLength(100)]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brand is required.")]
    [StringLength(60)]
    public string Brand { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Range(0, 500000, ErrorMessage = "Unit cost must be between 0 and 500,000.")]
    [Display(Name = "Unit Cost (PHP)")]
    public decimal UnitCost { get; set; }

    [Range(1, 500, ErrorMessage = "Total quantity must be between 1 and 500.")]
    [Display(Name = "Total Quantity")]
    public int TotalQuantity { get; set; }

    [Range(0, 500, ErrorMessage = "Available stock must be between 0 and 500.")]
    [Display(Name = "Available Stock")]
    public int AvailableStock { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date Acquired")]
    public DateTime DateAcquired { get; set; } = DateTime.Today;

    [Display(Name = "Operational?")]
    public bool IsOperational { get; set; } = true;

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
