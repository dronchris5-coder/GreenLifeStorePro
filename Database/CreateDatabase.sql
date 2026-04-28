-- GreenLife Organic Store Database
-- SQL Server LocalDB

CREATE DATABASE GreenLifeDB;
GO

USE GreenLifeDB;
GO

-- Admin Table
CREATE TABLE Admins (
    AdminID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Customers Table
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    RegisteredDate DATETIME DEFAULT GETDATE()
);

-- Categories Table
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);

-- Suppliers Table
CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL,
    ContactInfo NVARCHAR(255)
);

-- Products Table
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    SupplierID INT FOREIGN KEY REFERENCES Suppliers(SupplierID),
    Description NVARCHAR(500),
    Discount DECIMAL(5,2) DEFAULT 0,
    IsActive BIT DEFAULT 1
);

-- Orders Table
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT FOREIGN KEY REFERENCES Customers(CustomerID),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(20) DEFAULT 'Pending', -- Pending, Shipped, Delivered
    Notes NVARCHAR(500)
);

-- OrderItems Table
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT FOREIGN KEY REFERENCES Orders(OrderID),
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Subtotal AS (Quantity * UnitPrice)
);

-- Product Ratings Table
CREATE TABLE ProductRatings (
    RatingID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT FOREIGN KEY REFERENCES Products(ProductID),
    CustomerID INT FOREIGN KEY REFERENCES Customers(CustomerID),
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Review NVARCHAR(500),
    RatingDate DATETIME DEFAULT GETDATE()
);

-- Seed Data
INSERT INTO Categories (CategoryName) VALUES 
('Fruits & Vegetables'), ('Dairy & Eggs'), ('Beverages'), 
('Snacks'), ('Grains & Cereals');

INSERT INTO Suppliers (SupplierName, ContactInfo) VALUES 
('Green Farm Co.', 'greenfarm@email.com'),
('Organic Valley', 'organicvalley@email.com'),
('Nature Best', 'naturebest@email.com');

INSERT INTO Admins (Username, Password, FullName, Email) VALUES 
('admin', 'admin123', 'Store Administrator', 'admin@greenlife.com');

INSERT INTO Products (ProductName, CategoryID, Price, Stock, SupplierID, Description, Discount) VALUES
('Organic Apples', 1, 3.99, 100, 1, 'Fresh organic apples from local farms', 5),
('Free Range Eggs', 2, 5.49, 60, 2, 'Cage-free eggs, dozen', 0),
('Green Tea', 3, 8.99, 80, 3, 'Premium organic green tea', 10),
('Granola Bar', 4, 2.49, 150, 1, 'Healthy organic granola bar', 0),
('Brown Rice', 5, 4.99, 90, 2, 'Organic long grain brown rice', 0),
('Spinach', 1, 2.99, 70, 1, 'Fresh baby spinach leaves', 0),
('Almond Milk', 3, 3.79, 50, 3, 'Unsweetened organic almond milk', 5),
('Cheddar Cheese', 2, 6.99, 40, 2, 'Aged organic cheddar cheese', 0);
GO
