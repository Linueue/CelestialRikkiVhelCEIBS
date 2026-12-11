
using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    // One-to-Many: One Category has many Equipments
    public List<Equipment> Equipments { get; set; } = new();
}
