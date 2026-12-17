namespace ChudoObuv.Models;

public sealed class Order { public int OrderId { get; set; } public DateTime OrderDate { get; set; } public int UserId { get; set; } public User User { get; set; } = null!; public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>(); }
