using System.ComponentModel.DataAnnotations.Schema;

namespace ChudoObuv.Models;

public sealed class Product
{
 public int ProductId { get; set; } public int SubcategoryId { get; set; } public int ManufacturerId { get; set; }
 public string ProductName { get; set; } = ""; public string? ImagePath { get; set; } public string Composition { get; set; } = ""; public string Description { get; set; } = ""; public decimal Price { get; set; } public bool IsActive { get; set; } = true;
 public Subcategory Subcategory { get; set; } = null!; public Manufacturer Manufacturer { get; set; } = null!; public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
 [NotMapped] public string CategoryName { get; set; } = ""; [NotMapped] public string SubcategoryName { get; set; } = ""; [NotMapped] public string ManufacturerName { get; set; } = ""; [NotMapped] public decimal FinalPrice { get; set; } [NotMapped] public int TotalAvailable { get; set; }
 [NotMapped] public string Availability => TotalAvailable > 5 ? "Много" : "Мало"; [NotMapped] public bool IsLowStock => TotalAvailable <= 3; [NotMapped] public string PriceText => $"{FinalPrice:N2} ₽";
 [NotMapped] public string DisplayName => $"{ManufacturerName} — {ProductName}";
}
