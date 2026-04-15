-- 1. Create Tables
CREATE TABLE Categories (CategoryID INT PRIMARY KEY IDENTITY(1,1), CategoryName NVARCHAR(50) NOT NULL);
CREATE TABLE MenuItems (ItemID INT PRIMARY KEY IDENTITY(1,1), ItemName NVARCHAR(100) NOT NULL, Price DECIMAL(10, 2) NOT NULL, CategoryID INT, FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID));
CREATE TABLE Customers (CustomerID INT PRIMARY KEY IDENTITY(1,1), FullName NVARCHAR(100) NOT NULL, Phone NVARCHAR(20));
CREATE TABLE Staff (StaffID INT PRIMARY KEY IDENTITY(1,1), Name NVARCHAR(100) NOT NULL, Role NVARCHAR(50) NOT NULL);
CREATE TABLE DiningTables (TableID INT PRIMARY KEY IDENTITY(1,1), TableNumber INT NOT NULL, Capacity INT, Status NVARCHAR(20) DEFAULT 'Available');
CREATE TABLE Orders (OrderID INT PRIMARY KEY IDENTITY(1,1), TableID INT, StaffID INT, CustomerID INT, OrderDate DATETIME DEFAULT GETDATE(), TotalAmount DECIMAL(10, 2), FOREIGN KEY (TableID) REFERENCES DiningTables(TableID), FOREIGN KEY (StaffID) REFERENCES Staff(StaffID), FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID));
CREATE TABLE OrderDetails (DetailID INT PRIMARY KEY IDENTITY(1,1), OrderID INT, ItemID INT, Quantity INT NOT NULL, FOREIGN KEY (OrderID) REFERENCES Orders(OrderID), FOREIGN KEY (ItemID) REFERENCES MenuItems(ItemID));

-- 2. Insert Sample Data (So it's not empty!)
INSERT INTO Categories (CategoryName) VALUES ('Appetizers'), ('Main Course'), ('Drinks');
INSERT INTO MenuItems (ItemName, Price, CategoryID) VALUES ('Burger', 12.50, 2), ('Soda', 2.00, 3), ('Wings', 8.00, 1);
INSERT INTO Customers (FullName, Phone) VALUES ('Atika Presenter', '555-0199'), ('John Doe', '555-0200');
INSERT INTO Staff (Name, Role) VALUES ('Ahmed', 'Manager'), ('Sara', 'Waitress');
INSERT INTO DiningTables (TableNumber, Capacity) VALUES (1, 4), (2, 2);