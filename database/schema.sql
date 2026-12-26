CREATE DATABASE ShopEaseDB;
GO
USE ShopEaseDB;
GO

CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL UNIQUE,
    Phone        NVARCHAR(20)  NULL,
    Role         NVARCHAR(20)  NOT NULL CHECK (Role IN ('SuperAdmin','ShopOwner','Customer')),
    Status       NVARCHAR(20)  NOT NULL DEFAULT 'Active'
                 CHECK (Status IN ('Active','Pending','Suspended'))
);

CREATE TABLE Shops (
    ShopId   INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId  INT NOT NULL UNIQUE REFERENCES Users(UserId),
    ShopName NVARCHAR(100) NOT NULL,
    Location NVARCHAR(100) NOT NULL
);

-- Sample users. Password for all: 1234 (stored as SHA-256 hash)
DECLARE @h NVARCHAR(64) = '03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';
INSERT INTO Users (FullName, Username, PasswordHash, Email, Role) VALUES
('Platform Owner','admin',@h,'admin@shopease.com','SuperAdmin'),
('Karim Uddin','karim',@h,'karim@techzone.com','ShopOwner'),
('Rafi Ahmed','rafi',@h,'rafi@gmail.com','Customer');

INSERT INTO Shops (OwnerId, ShopName, Location)
SELECT UserId, 'TechZone', 'Dhaka' FROM Users WHERE Username = 'karim';