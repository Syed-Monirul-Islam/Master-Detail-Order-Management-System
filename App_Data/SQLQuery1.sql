USE master
GO
CREATE DATABASE SmartWatchMvcDB
GO

USE SmartWatchMvcDB
GO

-- =========================
-- Product Category Table
-- =========================
CREATE TABLE ProductCategory (
    ProductCategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL,
    CategoryDescription NVARCHAR(500) NULL
)
GO

-- =========================
-- Product Table
-- =========================
CREATE TABLE Product (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    ProductName NVARCHAR(200) NOT NULL,
    Unit NVARCHAR(50) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    AvailableQuantity INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    ProductImage NVARCHAR(500) NULL,
    ProductCategoryId INT FOREIGN KEY REFERENCES ProductCategory(ProductCategoryId)
)
GO

UPDATE Product SET IsActive = 1
GO

-- =========================
-- Customer Table
-- =========================
CREATE TABLE Customer (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    CustomerName NVARCHAR(200) NOT NULL,
    ContactNumber NVARCHAR(20) NOT NULL,
    ContactAddress NVARCHAR(500) NOT NULL
)
GO

-- =========================
-- Orders Table
-- =========================
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    CustomerId INT FOREIGN KEY REFERENCES Customer(CustomerId),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL
)
GO

-- =========================
-- Order Details Table
-- =========================
CREATE TABLE OrderDetails (
    OrderDetailsId INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId) ON DELETE CASCADE,
    ProductCategoryId INT FOREIGN KEY REFERENCES ProductCategory(ProductCategoryId),
    ProductId INT FOREIGN KEY REFERENCES Product(ProductId),
    OrderQuantity INT NOT NULL,
    OrderUnit NVARCHAR(50) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL
)
GO

-- =========================
-- Insert Product Categories
-- =========================
INSERT INTO ProductCategory (CategoryName, CategoryDescription) VALUES 
('Sports Smartwatch', 'Fitness and sports tracking smartwatches'),
('Luxury Smartwatch', 'Premium design luxury smartwatches'),
('Kids Smartwatch', 'Smartwatches specially designed for kids'),
('Health Monitoring', 'Health monitoring smartwatches'),
('Accessories', 'Smartwatch straps and accessories')
GO

-- =========================
-- Insert Products
-- =========================
INSERT INTO Product (ProductName, Unit, UnitPrice, AvailableQuantity, ProductImage, ProductCategoryId) VALUES 
-- Sports Smartwatch
('FitPro X1', 'Pcs', 5500.00, 50, NULL, 1),
('Runner Watch Pro', 'Pcs', 7200.00, 40, NULL, 1),

-- Luxury Smartwatch
('Elite Gold Watch', 'Pcs', 25000.00, 15, NULL, 2),
('Classic Steel Watch', 'Pcs', 18000.00, 20, NULL, 2),

-- Kids Smartwatch
('Kids Tracker Watch', 'Pcs', 4500.00, 60, NULL, 3),
('Junior Smart Watch', 'Pcs', 3800.00, 70, NULL, 3),

-- Health Monitoring
('Health Plus Watch', 'Pcs', 8500.00, 45, NULL, 4),
('HeartCare Smartwatch', 'Pcs', 9200.00, 35, NULL, 4),

-- Accessories
('Silicone Strap', 'Pcs', 600.00, 200, NULL, 5),
('Leather Strap', 'Pcs', 1200.00, 150, NULL, 5)
GO

-- =========================
-- Insert Customers
-- =========================
INSERT INTO Customer (CustomerName, ContactNumber, ContactAddress) VALUES 
('Rahim Uddin', '01710000001', 'Dhaka, Bangladesh'),
('Karima Sultana', '01710000002', 'Chittagong, Bangladesh'),
('Hasan Mahmud', '01710000003', 'Sylhet, Bangladesh')
GO

-- =========================
-- Insert Orders
-- =========================
DECLARE @Cust1 INT = (SELECT CustomerId FROM Customer WHERE ContactNumber = '01710000001')
DECLARE @Cust2 INT = (SELECT CustomerId FROM Customer WHERE ContactNumber = '01710000002')

INSERT INTO Orders (CustomerId, OrderDate, TotalAmount)
VALUES (@Cust1, GETDATE() - 2, 9100.00)
DECLARE @Order1 INT = SCOPE_IDENTITY()

INSERT INTO OrderDetails (OrderId, ProductCategoryId, ProductId, OrderQuantity, OrderUnit, UnitPrice, Amount) VALUES
(@Order1, 1, 1, 1, 'Pcs', 5500.00, 5500.00),
(@Order1, 5, 9, 6, 'Pcs', 600.00, 3600.00)

INSERT INTO Orders (CustomerId, OrderDate, TotalAmount)
VALUES (@Cust2, GETDATE() - 1, 25000.00)
DECLARE @Order2 INT = SCOPE_IDENTITY()

INSERT INTO OrderDetails (OrderId, ProductCategoryId, ProductId, OrderQuantity, OrderUnit, UnitPrice, Amount) VALUES
(@Order2, 2, 3, 1, 'Pcs', 25000.00, 25000.00)
GO

-- =========================
-- View Data
-- =========================
SELECT * FROM Customer
SELECT * FROM ProductCategory
SELECT * FROM Product
SELECT * FROM Orders

SELECT * FROM OrderDetails