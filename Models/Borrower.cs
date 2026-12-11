
using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class Borrower
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ID number is required.")]
    [StringLength(30)]
    [Display(Name = "ID Number")]
    public string IdNumber { get; set; } = string.Empty;

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
