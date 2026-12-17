namespace ChudoObuv.Models;

public sealed class OrderSummary { public int OrderId { get; set; } public DateTime OrderDate { get; set; } public string CustomerName { get; set; } = ""; public decimal TotalAmount { get; set; } }
