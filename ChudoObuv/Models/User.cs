using System.ComponentModel.DataAnnotations.Schema;

namespace ChudoObuv.Models;

public sealed class User { public int UserId { get; set; } public string Login { get; set; } = ""; public string LastName { get; set; } = ""; public string FirstName { get; set; } = ""; public string? MiddleName { get; set; } public int RoleId { get; set; } public bool IsActive { get; set; } = true; public Role Role { get; set; } = null!; public ICollection<Order> Orders { get; set; } = new List<Order>(); [NotMapped] public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim(); }
