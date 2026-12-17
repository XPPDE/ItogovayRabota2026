/* Чудо Обувь — SQL Server 2022, схема 3НФ.
   Скрипт предназначен для создания новой БД. Если БД уже существует, сначала сделайте резервную копию.
*/
IF DB_ID(N'ChudoObuv') IS NULL CREATE DATABASE ChudoObuv;
GO
USE ChudoObuv;
GO
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Roles(RoleId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY, RoleName nvarchar(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE);
 CREATE TABLE dbo.Users(UserId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY, LastName nvarchar(100) NOT NULL, FirstName nvarchar(100) NOT NULL, MiddleName nvarchar(100) NULL, Login nvarchar(50) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE, RoleId int NOT NULL, IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT(1), CONSTRAINT FK_Users_Roles FOREIGN KEY(RoleId) REFERENCES dbo.Roles(RoleId));
 CREATE TABLE dbo.Categories(CategoryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY, CategoryName nvarchar(100) NOT NULL CONSTRAINT UQ_Categories_Name UNIQUE);
 CREATE TABLE dbo.Subcategories(SubcategoryId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Subcategories PRIMARY KEY, CategoryId int NOT NULL, SubcategoryName nvarchar(100) NOT NULL, CONSTRAINT FK_Subcategories_Categories FOREIGN KEY(CategoryId) REFERENCES dbo.Categories(CategoryId), CONSTRAINT UQ_Subcategories UNIQUE(CategoryId,SubcategoryName));
 CREATE TABLE dbo.Manufacturers(ManufacturerId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY, ManufacturerName nvarchar(150) NOT NULL CONSTRAINT UQ_Manufacturers_Name UNIQUE);
 CREATE TABLE dbo.Products(ProductId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY, SubcategoryId int NOT NULL, ManufacturerId int NOT NULL, ProductName nvarchar(200) NOT NULL, ImagePath nvarchar(500) NULL, Composition nvarchar(500) NOT NULL, Description nvarchar(1000) NOT NULL, Price decimal(10,2) NOT NULL, IsActive bit NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT(1), CONSTRAINT CK_Products_Price CHECK(Price>=0), CONSTRAINT FK_Products_Subcategories FOREIGN KEY(SubcategoryId) REFERENCES dbo.Subcategories(SubcategoryId), CONSTRAINT FK_Products_Manufacturers FOREIGN KEY(ManufacturerId) REFERENCES dbo.Manufacturers(ManufacturerId));
 CREATE TABLE dbo.Sizes(SizeId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Sizes PRIMARY KEY, SizeValue nvarchar(10) NOT NULL CONSTRAINT UQ_Sizes_Value UNIQUE);
 CREATE TABLE dbo.ProductSizes(ProductSizeId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductSizes PRIMARY KEY, ProductId int NOT NULL, SizeId int NOT NULL, AvailableQuantity int NOT NULL, CONSTRAINT CK_ProductSizes_Quantity CHECK(AvailableQuantity>=0), CONSTRAINT UQ_ProductSizes_Product_Size UNIQUE(ProductId,SizeId), CONSTRAINT FK_ProductSizes_Products FOREIGN KEY(ProductId) REFERENCES dbo.Products(ProductId), CONSTRAINT FK_ProductSizes_Sizes FOREIGN KEY(SizeId) REFERENCES dbo.Sizes(SizeId));
 CREATE TABLE dbo.Orders(OrderId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY, OrderDate datetime2 NOT NULL CONSTRAINT DF_Orders_Date DEFAULT(SYSDATETIME()), UserId int NOT NULL, CONSTRAINT FK_Orders_Users FOREIGN KEY(UserId) REFERENCES dbo.Users(UserId));
 CREATE TABLE dbo.OrderItems(OrderItemId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY, OrderId int NOT NULL, ProductSizeId int NOT NULL, Quantity int NOT NULL, UnitPrice decimal(10,2) NOT NULL, CONSTRAINT CK_OrderItems_Quantity CHECK(Quantity>0), CONSTRAINT CK_OrderItems_UnitPrice CHECK(UnitPrice>=0), CONSTRAINT FK_OrderItems_Orders FOREIGN KEY(OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE, CONSTRAINT FK_OrderItems_ProductSizes FOREIGN KEY(ProductSizeId) REFERENCES dbo.ProductSizes(ProductSizeId));
 INSERT dbo.Roles(RoleName) VALUES(N'Администратор'),(N'Менеджер'),(N'Клиент');
 INSERT dbo.Users(LastName,FirstName,MiddleName,Login,RoleId,IsActive) VALUES(N'Иванов',N'Иван',N'Иванович',N'admin',1,1),(N'Петрова',N'Анна',N'Сергеевна',N'manager',2,1),(N'Сидоров',N'Павел',N'Андреевич',N'client',3,1);
 INSERT dbo.Categories(CategoryName) VALUES(N'Обувь');
 INSERT dbo.Subcategories(CategoryId,SubcategoryName) VALUES(1,N'Кроссовки'),(1,N'Туфли');
 INSERT dbo.Manufacturers(ManufacturerName) VALUES(N'Демо производство');
 INSERT dbo.Sizes(SizeValue) VALUES(N'38'),(N'39'),(N'40'),(N'41'),(N'42');
 INSERT dbo.Products(SubcategoryId,ManufacturerId,ProductName,Composition,Description,Price,IsActive) VALUES(1,1,N'Кроссовки демо',N'Текстиль, резина',N'Демонстрационная модель для проверки каталога и оформления заказа.',3990,1),(2,1,N'Туфли демо',N'Натуральная кожа',N'Демонстрационная модель для проверки фильтрации и поиска.',5290,1);
 INSERT dbo.ProductSizes(ProductId,SizeId,AvailableQuantity) VALUES(1,1,2),(1,2,4),(1,3,5),(2,3,2),(2,4,3),(2,5,2);
END;
GO
