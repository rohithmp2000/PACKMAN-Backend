-- ============================================================================
-- Packman POS - Simple Product Ordering System
-- Database Initialization Script (Tables, Types, Stored Procedures, Seed Data)
-- Target: Microsoft SQL Server (RohithDB)
-- ============================================================================

IF DB_ID(N'RohithDB') IS NULL
BEGIN
    CREATE DATABASE [RohithDB];
END
GO

USE [RohithDB];
GO

-- ============================================================================
-- 1. TABLES
-- ============================================================================

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        FullName NVARCHAR(150) NOT NULL,
        Role NVARCHAR(50) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL,
        Description NVARCHAR(500) NULL,
        ImageUrl NVARCHAR(500) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_Categories_Name ON dbo.Categories (Name);
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(160) NOT NULL,
        Description NVARCHAR(500) NULL,
        Price DECIMAL(18,2) NOT NULL,
        CategoryId INT NOT NULL,
        ImageUrl NVARCHAR(500) NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId)
            REFERENCES dbo.Categories(Id) ON DELETE NO ACTION
    );
    CREATE INDEX IX_Products_CategoryId ON dbo.Products (CategoryId);
END
GO

IF OBJECT_ID(N'dbo.OrderHeaders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderHeaders (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderNumber NVARCHAR(40) NOT NULL UNIQUE,
        OrderDateTime DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        Subtotal DECIMAL(18,2) NOT NULL,
        GrandTotal DECIMAL(18,2) NOT NULL,
        CreatedByUserId INT NULL,
        CONSTRAINT FK_OrderHeaders_Users FOREIGN KEY (CreatedByUserId)
            REFERENCES dbo.Users(Id) ON DELETE SET NULL
    );
END
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        OrderHeaderId INT NOT NULL,
        ProductId INT NOT NULL,
        ProductName NVARCHAR(160) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Quantity INT NOT NULL,
        LineTotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_OrderItems_OrderHeaders FOREIGN KEY (OrderHeaderId)
            REFERENCES dbo.OrderHeaders(Id) ON DELETE CASCADE,
        CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId)
            REFERENCES dbo.Products(Id) ON DELETE NO ACTION
    );
    CREATE INDEX IX_OrderItems_OrderHeaderId ON dbo.OrderItems (OrderHeaderId);
END
GO

-- ============================================================================
-- 2. TABLE-VALUED PARAMETER TYPE FOR ORDER ITEMS
-- ============================================================================

IF TYPE_ID(N'dbo.OrderItemTableType') IS NULL
BEGIN
    CREATE TYPE dbo.OrderItemTableType AS TABLE (
        ProductId INT NOT NULL,
        Quantity INT NOT NULL
    );
END
GO

-- ============================================================================
-- 3. SEED DEFAULT DATA (Users, Categories, Products)
-- ============================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    -- Password for admin: admin123 | Password for cashier: cashier123
    -- Stored as SHA256 hex or ASP.NET Identity hash (verified in AuthRepository)
    INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, CreatedAt)
    VALUES
        (N'admin',   LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', N'admin123'), 2)),   N'Store Administrator', N'Admin',   SYSUTCDATETIME()),
        (N'cashier', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', N'cashier123'), 2)), N'Front Desk Cashier',  N'Cashier', SYSUTCDATETIME());
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    DECLARE @Now DATETIME2 = SYSUTCDATETIME();

    INSERT INTO dbo.Categories (Name, Description, ImageUrl, IsActive, CreatedAt, UpdatedAt)
    VALUES
        (N'Beverages', N'Hot & cold refreshing drinks',       N'/uploads/categories/beverages.svg', 1, @Now, @Now),
        (N'Bakery',    N'Freshly baked breads and pastries',   N'/uploads/categories/bakery.svg',    1, @Now, @Now),
        (N'Snacks',    N'Savory bites and quick munchies',     N'/uploads/categories/snacks.svg',    1, @Now, @Now),
        (N'Dairy',     N'Fresh milk, cheese, and yogurt',      N'/uploads/categories/dairy.svg',     1, @Now, @Now);

    DECLARE @BevId INT = (SELECT Id FROM dbo.Categories WHERE Name = N'Beverages');
    DECLARE @BakId INT = (SELECT Id FROM dbo.Categories WHERE Name = N'Bakery');
    DECLARE @SnkId INT = (SELECT Id FROM dbo.Categories WHERE Name = N'Snacks');
    DECLARE @DryId INT = (SELECT Id FROM dbo.Categories WHERE Name = N'Dairy');

    INSERT INTO dbo.Products (Name, Description, Price, CategoryId, ImageUrl, IsActive, CreatedAt, UpdatedAt)
    VALUES
        (N'Iced Latte',            N'Double espresso over chilled milk and ice', 4.50, @BevId, N'/uploads/products/iced-latte.svg',   1, @Now, @Now),
        (N'Fresh Orange Juice',    N'100% cold-pressed Valencia oranges',        3.75, @BevId, N'/uploads/products/orange-juice.svg', 1, @Now, @Now),
        (N'Butter Croissant',      N'Flaky French-style laminated pastry',       3.25, @BakId, N'/uploads/products/croissant.svg',    1, @Now, @Now),
        (N'Sourdough Loaf',        N'24-hour fermented artisan sourdough',       6.00, @BakId, N'/uploads/products/sourdough.svg',    1, @Now, @Now),
        (N'Sea Salt Kettle Chips', N'Crispy kettle-cooked potato chips',         2.50, @SnkId, N'/uploads/products/kettle-chips.svg', 1, @Now, @Now),
        (N'Roasted Almond Mix',    N'Lightly salted roasted almonds & cashews',  4.25, @SnkId, N'/uploads/products/almond-mix.svg',   1, @Now, @Now),
        (N'Greek Yogurt Cup',      N'Creamy strained plain Greek yogurt',        2.95, @DryId, N'/uploads/products/greek-yogurt.svg', 1, @Now, @Now),
        (N'Aged Cheddar Block',    N'Sharp 12-month aged cheddar cheese',        5.50, @DryId, N'/uploads/products/cheddar.svg',      1, @Now, @Now);
END
GO

-- ============================================================================
-- 4. STORED PROCEDURES - AUTH
-- ============================================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_Auth_GetUserByUsername]
(
    @Username NVARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, 
           Username, 
           PasswordHash, 
           FullName, 
           Role, 
           CreatedAt
    FROM dbo.Users
    WHERE Username = @Username;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Auth_GetUserById]
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, 
           Username, 
           FullName, 
           Role
    FROM dbo.Users
    WHERE Id = @Id;
END
GO

-- ============================================================================
-- 5. STORED PROCEDURES - CATEGORIES
-- ============================================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_Category_Select]
(
    @Id INT = NULL,
    @ActiveOnly BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Id, 
           c.Name, 
           c.Description, 
           c.ImageUrl, 
           c.IsActive,
           COUNT(p.Id) AS ProductCount, 
           c.CreatedAt, 
           c.UpdatedAt
    FROM dbo.Categories c
    LEFT JOIN dbo.Products p ON p.CategoryId = c.Id
    WHERE (@Id IS NULL OR c.Id = @Id)
    AND (@ActiveOnly = 0 OR c.IsActive = 1)
    GROUP BY c.Id, 
             c.Name, 
             c.Description, 
             c.ImageUrl, 
             c.IsActive, 
             c.CreatedAt, 
             c.UpdatedAt
    ORDER BY c.Name;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Category_Create]
(
    @Name NVARCHAR(120),
    @Description NVARCHAR(500) = NULL,
    @ImageUrl NVARCHAR(500) = NULL,
    @IsActive BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Categories WHERE LOWER(Name) = LOWER(@Name))
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode, 
               N'A category with this name already exists.' AS ErrorMessage;
        RETURN;
    END

    DECLARE @Now DATETIME2 = SYSUTCDATETIME();
    DECLARE @NewId INT;

    INSERT INTO dbo.Categories (Name, 
                                Description, 
                                ImageUrl, 
                                IsActive, 
                                CreatedAt, 
                                UpdatedAt)
    VALUES (@Name, 
            @Description, 
            @ImageUrl, 
            @IsActive, 
            @Now, 
            @Now);

    SET @NewId = SCOPE_IDENTITY();

    SELECT CAST(0 AS INT) AS ErrorCode, 
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           c.Id, 
           c.Name, 
           c.Description, 
           c.ImageUrl, 
           c.IsActive,
           0 AS ProductCount, 
           c.CreatedAt, 
           c.UpdatedAt
    FROM dbo.Categories c
    WHERE c.Id = @NewId;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Category_Update]
(
    @Id INT,
    @Name NVARCHAR(120),
    @Description NVARCHAR(500) = NULL,
    @ImageUrl NVARCHAR(500) = NULL,
    @IsActive BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @Id)
    BEGIN
        SELECT CAST(-2 AS INT) AS ErrorCode,
               N'Category not found.' AS ErrorMessage;
        RETURN;
    END

    IF EXISTS (SELECT 1
               FROM dbo.Categories
               WHERE Id <> @Id
                 AND LOWER(Name) = LOWER(@Name))
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'Another category with this name already exists.' AS ErrorMessage;
        RETURN;
    END

    UPDATE dbo.Categories
    SET Name        = @Name,
        Description = @Description,
        ImageUrl    = @ImageUrl,
        IsActive    = @IsActive,
        UpdatedAt   = SYSUTCDATETIME()
    WHERE Id = @Id;

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           c.Id,
           c.Name,
           c.Description,
           c.ImageUrl,
           c.IsActive,
           (SELECT COUNT(1)
            FROM dbo.Products p
            WHERE p.CategoryId = c.Id) AS ProductCount,
           c.CreatedAt,
           c.UpdatedAt
    FROM dbo.Categories c
    WHERE c.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Category_Delete]
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ImageUrl NVARCHAR(500);
    SELECT @ImageUrl = ImageUrl
    FROM dbo.Categories
    WHERE Id = @Id;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @Id)
    BEGIN
        SELECT CAST(-2 AS INT) AS ErrorCode,
               N'Category not found.' AS ErrorMessage,
               CAST(NULL AS NVARCHAR(500)) AS DeletedImageUrl;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Products WHERE CategoryId = @Id)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'Cannot delete a category that has linked products. Reassign or delete its products first.' AS ErrorMessage,
               CAST(NULL AS NVARCHAR(500)) AS DeletedImageUrl;
        RETURN;
    END

    DELETE FROM dbo.Categories
    WHERE Id = @Id;

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           @ImageUrl AS DeletedImageUrl;
END
GO

-- ============================================================================
-- 6. STORED PROCEDURES - PRODUCTS
-- ============================================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_Product_Select]
(
    @Id INT = NULL,
    @CategoryId INT = NULL,
    @Search NVARCHAR(160) = NULL,
    @ActiveOnly BIT = 0
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.Id,
           p.Name,
           p.Description,
           p.Price,
           p.CategoryId,
           c.Name AS CategoryName,
           p.ImageUrl,
           p.IsActive,
           p.CreatedAt,
           p.UpdatedAt
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE (@Id IS NULL OR p.Id = @Id)
      AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
      AND (@ActiveOnly = 0 OR (p.IsActive = 1 AND c.IsActive = 1))
      AND (@Search IS NULL
           OR LOWER(p.Name) LIKE N'%' + LOWER(@Search) + N'%'
           OR LOWER(ISNULL(p.Description, N'')) LIKE N'%' + LOWER(@Search) + N'%')
    ORDER BY p.Name;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Product_Create]
(
    @Name NVARCHAR(160),
    @Description NVARCHAR(500) = NULL,
    @Price DECIMAL(18,2),
    @CategoryId INT,
    @ImageUrl NVARCHAR(500) = NULL,
    @IsActive BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @CategoryId)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'Selected category does not exist.' AS ErrorMessage;
        RETURN;
    END

    DECLARE @Now DATETIME2 = SYSUTCDATETIME();
    DECLARE @NewId INT;

    INSERT INTO dbo.Products (Name,
                              Description,
                              Price,
                              CategoryId,
                              ImageUrl,
                              IsActive,
                              CreatedAt,
                              UpdatedAt)
    VALUES (@Name,
            @Description,
            ROUND(@Price, 2),
            @CategoryId,
            @ImageUrl,
            @IsActive,
            @Now,
            @Now);

    SET @NewId = SCOPE_IDENTITY();

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           p.Id,
           p.Name,
           p.Description,
           p.Price,
           p.CategoryId,
           c.Name AS CategoryName,
           p.ImageUrl,
           p.IsActive,
           p.CreatedAt,
           p.UpdatedAt
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE p.Id = @NewId;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Product_Update]
(
    @Id INT,
    @Name NVARCHAR(160),
    @Description NVARCHAR(500) = NULL,
    @Price DECIMAL(18,2),
    @CategoryId INT,
    @ImageUrl NVARCHAR(500) = NULL,
    @IsActive BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Id = @Id)
    BEGIN
        SELECT CAST(-2 AS INT) AS ErrorCode,
               N'Product not found.' AS ErrorMessage;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @CategoryId)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'Selected category does not exist.' AS ErrorMessage;
        RETURN;
    END

    UPDATE dbo.Products
    SET Name        = @Name,
        Description = @Description,
        Price       = ROUND(@Price, 2),
        CategoryId  = @CategoryId,
        ImageUrl    = @ImageUrl,
        IsActive    = @IsActive,
        UpdatedAt   = SYSUTCDATETIME()
    WHERE Id = @Id;

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           p.Id,
           p.Name,
           p.Description,
           p.Price,
           p.CategoryId,
           c.Name AS CategoryName,
           p.ImageUrl,
           p.IsActive,
           p.CreatedAt,
           p.UpdatedAt
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE p.Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Product_Delete]
(
    @Id INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ImageUrl NVARCHAR(500);
    SELECT @ImageUrl = ImageUrl
    FROM dbo.Products
    WHERE Id = @Id;

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Id = @Id)
    BEGIN
        SELECT CAST(-2 AS INT) AS ErrorCode,
               N'Product not found.' AS ErrorMessage,
               CAST(NULL AS NVARCHAR(500)) AS DeletedImageUrl;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.OrderItems WHERE ProductId = @Id)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'Cannot delete a product that appears in existing orders. Mark it inactive instead.' AS ErrorMessage,
               CAST(NULL AS NVARCHAR(500)) AS DeletedImageUrl;
        RETURN;
    END

    DELETE FROM dbo.Products
    WHERE Id = @Id;

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           @ImageUrl AS DeletedImageUrl;
END
GO

-- ============================================================================
-- 7. STORED PROCEDURES - ORDERS
-- ============================================================================

CREATE OR ALTER PROCEDURE [dbo].[sp_Order_Select]
(
    @Id INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.Id,
           h.OrderNumber,
           h.OrderDateTime,
           h.Subtotal,
           h.GrandTotal,
           u.Username AS CreatedByUsername,
           i.Id AS ItemId,
           i.ProductId,
           i.ProductName,
           i.UnitPrice,
           i.Quantity,
           i.LineTotal
    FROM dbo.OrderHeaders h
    LEFT JOIN dbo.Users u ON u.Id = h.CreatedByUserId
    LEFT JOIN dbo.OrderItems i ON i.OrderHeaderId = h.Id
    WHERE (@Id IS NULL OR h.Id = @Id)
    ORDER BY h.OrderDateTime DESC,
             i.Id ASC;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Order_Create]
(
    @CreatedByUserId INT = NULL,
    @Items dbo.OrderItemTableType READONLY
)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM @Items)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'At least one product is required to save an order.' AS ErrorMessage;
        RETURN;
    END

    -- Consolidate quantities by ProductId
    DECLARE @Grouped TABLE (
        ProductId INT PRIMARY KEY,
        Quantity  INT NOT NULL
    );

    INSERT INTO @Grouped (ProductId,
                          Quantity)
    SELECT ProductId,
           SUM(Quantity)
    FROM @Items
    GROUP BY ProductId;

    IF EXISTS (SELECT 1 FROM @Grouped WHERE Quantity <= 0)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'All item quantities must be at least 1.' AS ErrorMessage;
        RETURN;
    END

    IF EXISTS (SELECT 1
               FROM @Grouped g
               LEFT JOIN dbo.Products p ON p.Id = g.ProductId
               WHERE p.Id IS NULL)
    BEGIN
        SELECT CAST(-1 AS INT) AS ErrorCode,
               N'One or more selected products no longer exist.' AS ErrorMessage;
        RETURN;
    END

    BEGIN TRAN;

    DECLARE @Now         DATETIME2    = SYSUTCDATETIME();
    DECLARE @Prefix      NVARCHAR(20) = N'ORD-' + FORMAT(@Now, 'yyyyMMdd') + N'-';
    DECLARE @TodayCount  INT          = (SELECT COUNT(1)
                                         FROM dbo.OrderHeaders
                                         WHERE OrderNumber LIKE @Prefix + N'%');
    DECLARE @OrderNumber NVARCHAR(40) = @Prefix + RIGHT(N'0000' + CAST(@TodayCount + 1 AS NVARCHAR(10)), 4);

    DECLARE @Subtotal DECIMAL(18,2) = (
        SELECT SUM(ROUND(p.Price * g.Quantity, 2))
        FROM @Grouped g
        INNER JOIN dbo.Products p ON p.Id = g.ProductId
    );

    INSERT INTO dbo.OrderHeaders (OrderNumber,
                                  OrderDateTime,
                                  Subtotal,
                                  GrandTotal,
                                  CreatedByUserId)
    VALUES (@OrderNumber,
            @Now,
            @Subtotal,
            @Subtotal,
            @CreatedByUserId);

    DECLARE @HeaderId INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderHeaderId,
                                ProductId,
                                ProductName,
                                UnitPrice,
                                Quantity,
                                LineTotal)
    SELECT @HeaderId,
           p.Id,
           p.Name,
           p.Price,
           g.Quantity,
           ROUND(p.Price * g.Quantity, 2)
    FROM @Grouped g
    INNER JOIN dbo.Products p ON p.Id = g.ProductId;

    COMMIT TRAN;

    SELECT CAST(0 AS INT) AS ErrorCode,
           CAST(NULL AS NVARCHAR(200)) AS ErrorMessage,
           h.Id,
           h.OrderNumber,
           h.OrderDateTime,
           h.Subtotal,
           h.GrandTotal,
           u.Username AS CreatedByUsername,
           i.Id AS ItemId,
           i.ProductId,
           i.ProductName,
           i.UnitPrice,
           i.Quantity,
           i.LineTotal
    FROM dbo.OrderHeaders h
    LEFT JOIN dbo.Users u ON u.Id = h.CreatedByUserId
    INNER JOIN dbo.OrderItems i ON i.OrderHeaderId = h.Id
    WHERE h.Id = @HeaderId
    ORDER BY i.Id ASC;
END
GO
