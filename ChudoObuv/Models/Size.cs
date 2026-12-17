namespace ChudoObuv.Models;

public sealed class Size { public int SizeId { get; set; } public string SizeValue { get; set; } = ""; public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>(); }
