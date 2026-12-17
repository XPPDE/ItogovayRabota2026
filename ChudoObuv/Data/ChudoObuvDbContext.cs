using ChudoObuv.Models;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv.Data;

public sealed class ChudoObuvDbContext : DbContext
{
    public DbSet<Role> Roles => Set<Role>(); public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>(); public DbSet<Subcategory> Subcategories => Set<Subcategory>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>(); public DbSet<Product> Products => Set<Product>();
    public DbSet<Size> Sizes => Set<Size>(); public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<Order> Orders => Set<Order>(); public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer("Server=localhost;Database=Project;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Role>(e => { e.ToTable("Roles"); e.HasKey(x => x.RoleId); e.Property(x => x.RoleName).HasMaxLength(50).IsRequired(); e.HasIndex(x => x.RoleName).IsUnique(); });
        b.Entity<User>(e => { e.ToTable("Users"); e.HasKey(x => x.UserId); e.Property(x => x.Login).HasMaxLength(50).IsRequired(); e.HasIndex(x => x.Login).IsUnique(); e.Property(x => x.LastName).HasMaxLength(100).IsRequired(); e.Property(x => x.FirstName).HasMaxLength(100).IsRequired(); e.Property(x => x.MiddleName).HasMaxLength(100); e.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict); });
        b.Entity<Category>(e => { e.ToTable("Categories"); e.HasKey(x => x.CategoryId); e.Property(x => x.CategoryName).HasMaxLength(100).IsRequired(); e.HasIndex(x => x.CategoryName).IsUnique(); });
        b.Entity<Subcategory>(e => { e.ToTable("Subcategories"); e.HasKey(x => x.SubcategoryId); e.Property(x => x.SubcategoryName).HasMaxLength(100).IsRequired(); e.HasOne(x => x.Category).WithMany(x => x.Subcategories).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x => new { x.CategoryId, x.SubcategoryName }).IsUnique(); });
        b.Entity<Manufacturer>(e => { e.ToTable("Manufacturers"); e.HasKey(x => x.ManufacturerId); e.Property(x => x.ManufacturerName).HasMaxLength(150).IsRequired(); e.HasIndex(x => x.ManufacturerName).IsUnique(); });
        b.Entity<Product>(e => { e.ToTable("Products", t => t.HasCheckConstraint("CK_Products_Price", "Price >= 0")); e.HasKey(x => x.ProductId); e.Property(x => x.ProductName).HasMaxLength(200).IsRequired(); e.Property(x => x.ImagePath).HasMaxLength(500); e.Property(x => x.Price).HasPrecision(10, 2); e.Property(x => x.Composition).HasMaxLength(500); e.Property(x => x.Description).HasMaxLength(1000); e.Ignore(x => x.CategoryName); e.Ignore(x => x.SubcategoryName); e.Ignore(x => x.ManufacturerName); e.Ignore(x => x.FinalPrice); e.Ignore(x => x.TotalAvailable); e.HasOne(x => x.Subcategory).WithMany(x => x.Products).HasForeignKey(x => x.SubcategoryId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.Manufacturer).WithMany(x => x.Products).HasForeignKey(x => x.ManufacturerId).OnDelete(DeleteBehavior.Restrict); });
        b.Entity<Size>(e => { e.ToTable("Sizes"); e.HasKey(x => x.SizeId); e.Property(x => x.SizeValue).HasMaxLength(10).IsRequired(); e.HasIndex(x => x.SizeValue).IsUnique(); });
        b.Entity<ProductSize>(e => { e.ToTable("ProductSizes", t => t.HasCheckConstraint("CK_ProductSizes_AvailableQuantity", "AvailableQuantity >= 0")); e.HasKey(x => x.ProductSizeId); e.HasIndex(x => new { x.ProductId, x.SizeId }).IsUnique(); e.HasOne(x => x.Product).WithMany(x => x.ProductSizes).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict); e.HasOne(x => x.Size).WithMany(x => x.ProductSizes).HasForeignKey(x => x.SizeId).OnDelete(DeleteBehavior.Restrict); });
        b.Entity<Order>(e => { e.ToTable("Orders"); e.HasKey(x => x.OrderId); e.Property(x => x.OrderDate).HasDefaultValueSql("SYSDATETIME()"); e.HasOne(x => x.User).WithMany(x => x.Orders).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict); });
        b.Entity<OrderItem>(e => { e.ToTable("OrderItems", t => { t.HasCheckConstraint("CK_OrderItems_Quantity", "Quantity > 0"); t.HasCheckConstraint("CK_OrderItems_UnitPrice", "UnitPrice >= 0"); }); e.HasKey(x => x.OrderItemId); e.Property(x => x.UnitPrice).HasPrecision(10, 2); e.HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade); e.HasOne(x => x.ProductSize).WithMany(x => x.OrderItems).HasForeignKey(x => x.ProductSizeId).OnDelete(DeleteBehavior.Restrict); });
        b.Entity<Role>().HasData(new Role { RoleId = 1, RoleName = "Администратор" }, new Role { RoleId = 2, RoleName = "Менеджер" }, new Role { RoleId = 3, RoleName = "Клиент" });
        b.Entity<User>().HasData(
            new User { UserId = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Login = "admin", RoleId = 1, IsActive = true },
            new User { UserId = 2, LastName = "Петрова", FirstName = "Анна", MiddleName = "Сергеевна", Login = "manager", RoleId = 2, IsActive = true },
            new User { UserId = 3, LastName = "Сидоров", FirstName = "Павел", MiddleName = "Андреевич", Login = "client", RoleId = 3, IsActive = true });
        // Демонстрационные справочники и каталог. Импорт исходных данных заказчика выполняется отдельно при наличии файлов Приложения 2.
        b.Entity<Category>().HasData(new Category { CategoryId = 1, CategoryName = "Обувь" });
        b.Entity<Subcategory>().HasData(new Subcategory { SubcategoryId = 1, CategoryId = 1, SubcategoryName = "Кроссовки" }, new Subcategory { SubcategoryId = 2, CategoryId = 1, SubcategoryName = "Туфли" });
        b.Entity<Manufacturer>().HasData(new Manufacturer { ManufacturerId = 1, ManufacturerName = "Демо производство" });
        b.Entity<Size>().HasData(new Size { SizeId = 1, SizeValue = "38" }, new Size { SizeId = 2, SizeValue = "39" }, new Size { SizeId = 3, SizeValue = "40" }, new Size { SizeId = 4, SizeValue = "41" }, new Size { SizeId = 5, SizeValue = "42" });
        b.Entity<Product>().HasData(
            new Product { ProductId = 1, SubcategoryId = 1, ManufacturerId = 1, ProductName = "Кроссовки демо", Composition = "Текстиль, резина", Description = "Демонстрационная модель для проверки каталога и оформления заказа.", Price = 3990m, IsActive = true },
            new Product { ProductId = 2, SubcategoryId = 2, ManufacturerId = 1, ProductName = "Туфли демо", Composition = "Натуральная кожа", Description = "Демонстрационная модель для проверки фильтрации и поиска.", Price = 5290m, IsActive = true });
        b.Entity<ProductSize>().HasData(
            new ProductSize { ProductSizeId = 1, ProductId = 1, SizeId = 1, AvailableQuantity = 2 },
            new ProductSize { ProductSizeId = 2, ProductId = 1, SizeId = 2, AvailableQuantity = 4 },
            new ProductSize { ProductSizeId = 3, ProductId = 1, SizeId = 3, AvailableQuantity = 5 },
            new ProductSize { ProductSizeId = 4, ProductId = 2, SizeId = 3, AvailableQuantity = 2 },
            new ProductSize { ProductSizeId = 5, ProductId = 2, SizeId = 4, AvailableQuantity = 3 },
            new ProductSize { ProductSizeId = 6, ProductId = 2, SizeId = 5, AvailableQuantity = 2 });
    }
}
