namespace ChudoObuv.Models;

public sealed class ProductSize { public int ProductSizeId { get; set; } public int ProductId { get; set; } public int SizeId { get; set; } public int AvailableQuantity { get; set; } public Product Product { get; set; } = null!; public Size Size { get; set; } = null!; public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); }
