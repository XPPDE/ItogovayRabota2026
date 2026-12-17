namespace ChudoObuv.Models;

public sealed class CartLine { public int ProductSizeId { get; set; } public string ProductName { get; set; } = ""; public string SizeName { get; set; } = ""; public int Quantity { get; set; } public int AvailableQuantity { get; set; } public decimal UnitPrice { get; set; } public decimal LineTotal => Quantity * UnitPrice; }
