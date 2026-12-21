IF DB_ID(N'WarehouseDb_Test') IS NULL CREATE DATABASE WarehouseDb_Test;
GO
USE WarehouseDb_Test;
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
 CREATE TABLE Products (
  Id INT IDENTITY(1,1) PRIMARY KEY,
  Name NVARCHAR(100) NOT NULL,
  Category NVARCHAR(50) NOT NULL,
  Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
  Quantity INT NOT NULL CHECK (Quantity >= 0)
 );
END;
GO
