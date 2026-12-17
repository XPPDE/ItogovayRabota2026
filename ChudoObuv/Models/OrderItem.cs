namespace ChudoObuv.Models;

public sealed class OrderItem { public int OrderItemId { get; set; } public int OrderId { get; set; } public int ProductSizeId { get; set; } public int Quantity { get; set; } public decimal UnitPrice { get; set; } public Order Order { get; set; } = null!; public ProductSize ProductSize { get; set; } = null!; }
