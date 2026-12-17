namespace ChudoObuv.Models;

public sealed class UserSession { public int UserId { get; set; } public string Login { get; set; } = ""; public string FullName { get; set; } = ""; public string RoleName { get; set; } = ""; public bool IsAdmin => RoleName == "Администратор"; public bool IsManager => RoleName == "Менеджер"; public bool CanManageOrders => IsAdmin || IsManager; }
