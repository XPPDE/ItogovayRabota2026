namespace ChudoObuv.Models;

public sealed class Category { public int CategoryId { get; set; } public string CategoryName { get; set; } = ""; public ICollection<Subcategory> Subcategories { get; set; } = new List<Subcategory>(); }
