namespace ChudoObuv.Models;

public sealed class Subcategory { public int SubcategoryId { get; set; } public int CategoryId { get; set; } public string SubcategoryName { get; set; } = ""; public Category Category { get; set; } = null!; public ICollection<Product> Products { get; set; } = new List<Product>(); }
