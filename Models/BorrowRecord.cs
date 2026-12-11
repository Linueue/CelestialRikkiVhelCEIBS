
using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    [Display(Name = "Borrower")]
    public int BorrowerId { get; set; }
    public Borrower? Borrower { get; set; }

    [Display(Name = "Equipment")]
    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    [Range(1, 500, ErrorMessage = "Quantity must be between 1 and 500.")]
    public int Quantity { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Borrow Date")]
    public DateTime BorrowDate { get; set; } = DateTime.Today;

    [Display(Name = "Returned?")]
    public bool IsReturned { get; set; }
}
