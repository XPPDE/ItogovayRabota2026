using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ChudoObuv.Data;

public static class Db
{
    public static void Initialize()
    {
        using var db = new ChudoObuvDbContext();
        db.Database.EnsureCreated();
    }

    public static UserSession? Authenticate(string login)
    {
        using var db = new ChudoObuvDbContext();
        return db.Users.AsNoTracking().Where(u => u.Login == login.Trim() && u.IsActive)
            .Select(u => new UserSession
            {
                UserId = u.UserId,
                Login = u.Login,
                FullName = u.LastName + " " + u.FirstName + (u.MiddleName == null || u.MiddleName == "" ? "" : " " + u.MiddleName),
                RoleName = u.Role.RoleName
            }).FirstOrDefault();
    }

    public static List<string> GetCategories()
    {
        using var db = new ChudoObuvDbContext();
        return db.Categories.AsNoTracking().OrderBy(c => c.CategoryName).Select(c => c.CategoryName).ToList();
    }

    public static List<Product> GetProducts(string search, string? category, string sort)
    {
        using var db = new ChudoObuvDbContext();
        DateTime previousMonthStart = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        previousMonthStart = previousMonthStart.AddMonths(-1);
        DateTime currentMonthStart = new(DateTime.Today.Year, DateTime.Today.Month, 1);
        string term = search.Trim();
        var entities = db.Products.AsNoTracking().Where(p => p.IsActive &&
            (term == "" || p.ProductName.Contains(term) || p.Description.Contains(term)) &&
            (category == null || p.Subcategory.Category.CategoryName == category))
            .Include(p => p.Subcategory).ThenInclude(sc => sc.Category).Include(p => p.Manufacturer).Include(p => p.ProductSizes).ToList();
        var result = entities.Select(p => new Product
        {
            ProductId = p.ProductId,
            SubcategoryId = p.SubcategoryId,
            ManufacturerId = p.ManufacturerId,
            ProductName = p.ProductName,
            ImagePath = UiAssets.ProductImagePath(p.ImagePath),
            Composition = p.Composition,
            Description = p.Description,
            Price = p.Price,
            CategoryName = p.Subcategory.Category.CategoryName,
            SubcategoryName = p.Subcategory.SubcategoryName,
            ManufacturerName = p.Manufacturer.ManufacturerName,
            TotalAvailable = p.ProductSizes.Sum(ps => ps.AvailableQuantity)
        }).ToList();
        var productIds = result.Select(p => p.ProductId).ToList();
        var orderedIds = db.OrderItems.AsNoTracking().Where(oi => productIds.Contains(oi.ProductSize.ProductId) &&
            oi.Order.OrderDate >= previousMonthStart && oi.Order.OrderDate < currentMonthStart)
            .Select(oi => oi.ProductSize.ProductId).Distinct().ToHashSet();
        foreach (var item in result)
            item.FinalPrice = orderedIds.Contains(item.ProductId) ? item.Price : Math.Round(item.Price * 0.75m, 2);
        return sort switch
        {
            "Цена по возрастанию" => result.OrderBy(p => p.FinalPrice).ToList(),
            "Цена по убыванию" => result.OrderByDescending(p => p.FinalPrice).ToList(),
            _ => result.OrderBy(p => p.ProductName).ToList()
        };
    }

    public static List<SizeStock> GetSizes(int productId)
    {
        using var db = new ChudoObuvDbContext();
        return db.ProductSizes.AsNoTracking().Where(ps => ps.ProductId == productId && ps.AvailableQuantity > 0)
            .OrderBy(ps => ps.Size.SizeValue).Select(ps => new SizeStock { ProductSizeId = ps.ProductSizeId, ProductId = ps.ProductId, SizeId = ps.SizeId, SizeName = ps.Size.SizeValue, AvailableQuantity = ps.AvailableQuantity }).ToList();
    }

    public static List<Product> GetProductsForOrder(string search)
    {
        using var db = new ChudoObuvDbContext(); string term = search.Trim();
        return db.Products.AsNoTracking().Where(p => p.IsActive && (term == "" || p.ProductName.Contains(term) || p.Manufacturer.ManufacturerName.Contains(term)))
            .Include(p => p.Manufacturer).Select(p => new Product { ProductId = p.ProductId, ProductName = p.ProductName, ManufacturerName = p.Manufacturer.ManufacturerName, Price = p.Price }).OrderBy(p => p.ProductName).ToList();
    }

    public static void CreateOrder(UserSession user, int productSizeId, int quantity, decimal price)
    {
        if (user.UserId <= 0) throw new UnauthorizedAccessException("Для оформления заказа необходимо войти в систему.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть положительным.");
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var stock = db.ProductSizes.SingleOrDefault(ps => ps.ProductSizeId == productSizeId);
        if (stock == null || stock.AvailableQuantity < quantity) throw new InvalidOperationException("Недостаточно товара выбранного размера. Обновите каталог.");
        var order = new Order { UserId = user.UserId, OrderDate = DateTime.Now };
        db.Orders.Add(order); db.SaveChanges();
        db.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductSizeId = productSizeId, Quantity = quantity, UnitPrice = price });
        stock.AvailableQuantity -= quantity; db.SaveChanges(); tx.Commit();
    }

    public static void CreateOrder(UserSession user, IReadOnlyCollection<CartLine> lines)
    {
        if (user.UserId <= 0) throw new UnauthorizedAccessException("Для оформления заказа необходимо войти в систему.");
        if (lines.Count == 0) throw new InvalidOperationException("Корзина пуста.");
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var order = new Order { UserId = user.UserId, OrderDate = DateTime.Now }; db.Orders.Add(order); db.SaveChanges();
        foreach (var line in lines)
        {
            if (line.Quantity <= 0) throw new InvalidOperationException("Количество должно быть положительным.");
            var stock = db.ProductSizes.SingleOrDefault(ps => ps.ProductSizeId == line.ProductSizeId);
            if (stock == null || stock.AvailableQuantity < line.Quantity) throw new InvalidOperationException($"Недостаточно остатка для {line.ProductName}, размер {line.SizeName}.");
            stock.AvailableQuantity -= line.Quantity;
            db.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductSizeId = line.ProductSizeId, Quantity = line.Quantity, UnitPrice = line.UnitPrice });
        }
        db.SaveChanges(); tx.Commit();
    }

    public static List<OrderSummary> GetOrders(UserSession user)
    {
        using var db = new ChudoObuvDbContext();
        var q = db.Orders.AsNoTracking().AsQueryable();
        if (!user.CanManageOrders) q = q.Where(o => o.UserId == user.UserId);
        return q.Select(o => new OrderSummary
        {
            OrderId = o.OrderId,
            OrderDate = o.OrderDate,
            CustomerName = o.User.LastName + " " + o.User.FirstName + (o.User.MiddleName == null || o.User.MiddleName == "" ? "" : " " + o.User.MiddleName),
            TotalAmount = o.Items.Sum(i => (decimal?)(i.Quantity * i.UnitPrice)) ?? 0m
        }).OrderByDescending(o => o.OrderDate).ToList();
    }

    public static List<OrderItemView> GetOrderItems(int orderId, UserSession user)
    {
        using var db = new ChudoObuvDbContext();
        if (!user.CanManageOrders && !db.Orders.Any(o => o.OrderId == orderId && o.UserId == user.UserId)) throw new UnauthorizedAccessException("Нет доступа к этому заказу.");
        return db.OrderItems.AsNoTracking().Where(i => i.OrderId == orderId).Select(i => new OrderItemView
        {
            OrderItemId = i.OrderItemId,
            ProductName = i.ProductSize.Product.ProductName,
            ManufacturerName = i.ProductSize.Product.Manufacturer.ManufacturerName,
            SizeName = i.ProductSize.Size.SizeValue,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList();
    }

    public static List<User> GetCustomers()
    {
        using var db = new ChudoObuvDbContext();
        return db.Users.AsNoTracking().Where(u => u.IsActive && u.Role.RoleName == "Клиент").OrderBy(u => u.LastName).ToList();
    }

    public static int CreateManagedOrder(UserSession actor, int userId, DateTime date, int productSizeId, int quantity, decimal unitPrice)
    {
        if (!actor.CanManageOrders) throw new UnauthorizedAccessException("Создавать заказы для клиентов могут только менеджер и администратор.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        if (!db.Users.Any(u => u.UserId == userId && u.IsActive)) throw new InvalidOperationException("Выбранный клиент не найден.");
        var stock = db.ProductSizes.SingleOrDefault(s => s.ProductSizeId == productSizeId);
        if (stock == null || stock.AvailableQuantity < quantity) throw new InvalidOperationException("Недостаточно товара выбранного размера.");
        var order = new Order { UserId = userId, OrderDate = date }; db.Orders.Add(order); db.SaveChanges();
        db.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductSizeId = productSizeId, Quantity = quantity, UnitPrice = unitPrice });
        stock.AvailableQuantity -= quantity; db.SaveChanges(); tx.Commit(); return order.OrderId;
    }

    public static void AddOrderItem(int orderId, int productSizeId, int quantity, decimal unitPrice, UserSession user)
    {
        if (!user.CanManageOrders) throw new UnauthorizedAccessException("Недостаточно прав.");
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var order = db.Orders.SingleOrDefault(o => o.OrderId == orderId) ?? throw new InvalidOperationException("Заказ не найден.");
        var stock = db.ProductSizes.SingleOrDefault(s => s.ProductSizeId == productSizeId);
        if (stock == null || stock.AvailableQuantity < quantity) throw new InvalidOperationException("Недостаточно товара выбранного размера.");
        db.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductSizeId = productSizeId, Quantity = quantity, UnitPrice = unitPrice });
        stock.AvailableQuantity -= quantity; db.SaveChanges(); tx.Commit();
    }

    public static void DeleteOrder(int orderId, UserSession user)
    {
        if (!user.CanManageOrders) throw new UnauthorizedAccessException("Недостаточно прав.");
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var order = db.Orders.Include(o => o.Items).ThenInclude(i => i.ProductSize).SingleOrDefault(o => o.OrderId == orderId);
        if (order == null) return;
        foreach (var item in order.Items) item.ProductSize.AvailableQuantity += item.Quantity;
        db.Orders.Remove(order); db.SaveChanges(); tx.Commit();
    }

    public static void UpdateOrderDate(int orderId, DateTime date, UserSession user)
    {
        if (!user.IsAdmin) throw new UnauthorizedAccessException("Изменять дату заказа может только администратор.");
        using var db = new ChudoObuvDbContext(); var order = db.Orders.SingleOrDefault(o => o.OrderId == orderId) ?? throw new InvalidOperationException("Заказ не найден.");
        order.OrderDate = date; db.SaveChanges();
    }

    public static void RemoveOrderItem(int orderItemId, UserSession user)
    {
        if (!user.IsAdmin) throw new UnauthorizedAccessException("Удалять позиции из заказа может только администратор.");
        using var db = new ChudoObuvDbContext(); using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var item = db.OrderItems.Include(i => i.ProductSize).SingleOrDefault(i => i.OrderItemId == orderItemId) ?? throw new InvalidOperationException("Позиция не найдена.");
        item.ProductSize.AvailableQuantity += item.Quantity; db.OrderItems.Remove(item); db.SaveChanges(); tx.Commit();
    }
}
