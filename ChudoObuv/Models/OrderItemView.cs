namespace ChudoObuv.Models;

public sealed class OrderItemView { public int OrderItemId { get; set; } public string ProductName { get; set; } = ""; public string ManufacturerName { get; set; } = ""; public string SizeName { get; set; } = ""; public int Quantity { get; set; } public decimal UnitPrice { get; set; } public decimal LineTotal => Quantity * UnitPrice; }
