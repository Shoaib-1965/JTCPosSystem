-- ============================================
-- JTC POS SYSTEM - Complete Database Schema
-- Database: JTCPosDB
-- Server: SHOAIB-OA7DTJD\SQLEXPRESS
-- ============================================

-- Create Database
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'JTCPosDB')
BEGIN
    ALTER DATABASE JTCPosDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE JTCPosDB;
END
GO

CREATE DATABASE JTCPosDB;
GO

USE JTCPosDB;
GO

-- ============================================
-- 1. JTC_Roles - Role definitions
-- ============================================
CREATE TABLE JTC_Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL,
    Permissions NVARCHAR(MAX) NULL,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- 2. JTC_Users - User accounts
-- ============================================
CREATE TABLE JTC_Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    FullName NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NULL,
    Phone NVARCHAR(50) NULL,
    RoleId INT NULL,
    IsActive BIT DEFAULT 1,
    IsLocked BIT DEFAULT 0,
    FailedLoginAttempts INT DEFAULT 0,
    LastLoginAt DATETIME NULL,
    LockoutEndTime DATETIME NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Users_Role FOREIGN KEY (RoleId) REFERENCES JTC_Roles(RoleId)
);
GO

-- ============================================
-- 3. JTC_Settings - Application settings
-- ============================================
CREATE TABLE JTC_Settings (
    SettingId INT PRIMARY KEY IDENTITY(1,1),
    SettingKey NVARCHAR(100) NOT NULL UNIQUE,
    SettingValue NVARCHAR(MAX) NULL,
    SettingType NVARCHAR(50) DEFAULT 'String',
    Description NVARCHAR(300) NULL,
    IsEditable BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- 4. JTC_Categories - Product categories
-- ============================================
CREATE TABLE JTC_Categories (
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL,
    ParentCategoryId INT NULL,
    Description NVARCHAR(300) NULL,
    DisplayOrder INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Categories_Parent FOREIGN KEY (ParentCategoryId) REFERENCES JTC_Categories(CategoryId)
);
GO

-- ============================================
-- 5. JTC_Suppliers - Vendor management
-- ============================================
CREATE TABLE JTC_Suppliers (
    SupplierId INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(200) NOT NULL,
    ContactPerson NVARCHAR(100) NULL,
    Phone NVARCHAR(50) NULL,
    Email NVARCHAR(200) NULL,
    Address NVARCHAR(500) NULL,
    City NVARCHAR(100) NULL,
    Balance DECIMAL(18,2) DEFAULT 0,
    Notes NVARCHAR(MAX) NULL,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- 6. JTC_PriceTiers - Customer pricing tiers
-- ============================================
CREATE TABLE JTC_PriceTiers (
    PriceTierId INT PRIMARY KEY IDENTITY(1,1),
    TierName NVARCHAR(50) NOT NULL UNIQUE,
    DisplayName NVARCHAR(100) NOT NULL,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    Description NVARCHAR(200) NULL,
    IsDefault BIT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- 7. JTC_Customers - Customer records
-- ============================================
CREATE TABLE JTC_Customers (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    CustomerName NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(50) NULL,
    Email NVARCHAR(200) NULL,
    Address NVARCHAR(500) NULL,
    City NVARCHAR(100) NULL,
    PriceTierId INT NULL,
    CreditLimit DECIMAL(18,2) DEFAULT 0,
    CurrentBalance DECIMAL(18,2) DEFAULT 0,
    Notes NVARCHAR(MAX) NULL,
    IsActive BIT DEFAULT 1,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    CONSTRAINT FK_Customers_PriceTier FOREIGN KEY (PriceTierId) REFERENCES JTC_PriceTiers(PriceTierId)
);
GO

-- ============================================
-- 8. JTC_Products - Product catalog
-- ============================================
CREATE TABLE JTC_Products (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    SKU NVARCHAR(100) NOT NULL UNIQUE,
    Barcode NVARCHAR(100) NULL,
    DisplayName NVARCHAR(300) NOT NULL,
    SaleName NVARCHAR(300) NULL,
    CategoryId INT NULL,
    SupplierId INT NULL,
    
    -- Multi-tier Pricing
    PurchasePrice DECIMAL(18,2) DEFAULT 0,
    RetailPrice DECIMAL(18,2) NOT NULL,
    WholesalerPrice DECIMAL(18,2) NULL,
    SalesmanPrice DECIMAL(18,2) NULL,
    
    -- Inventory
    StockQuantity INT DEFAULT 0,
    ReorderLevel INT DEFAULT 0,
    MaxStockLevel INT NULL,
    
    -- Details
    Description NVARCHAR(MAX) NULL,
    Specifications NVARCHAR(MAX) NULL,
    ImagePath NVARCHAR(500) NULL,
    
    -- Status
    IsActive BIT DEFAULT 1,
    IsFeatured BIT DEFAULT 0,
    IsDiscontinued BIT DEFAULT 0,
    
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Products_Category FOREIGN KEY (CategoryId) REFERENCES JTC_Categories(CategoryId) ON DELETE SET NULL,
    CONSTRAINT FK_Products_Supplier FOREIGN KEY (SupplierId) REFERENCES JTC_Suppliers(SupplierId) ON DELETE SET NULL
);
GO

CREATE UNIQUE NONCLUSTERED INDEX IX_Products_SKU ON JTC_Products(SKU);
CREATE NONCLUSTERED INDEX IX_Products_DisplayName ON JTC_Products(DisplayName);
CREATE NONCLUSTERED INDEX IX_Products_Barcode ON JTC_Products(Barcode) WHERE Barcode IS NOT NULL;
CREATE NONCLUSTERED INDEX IX_Products_StockQuantity ON JTC_Products(StockQuantity);
GO

-- ============================================
-- 9. JTC_Sales - Sales headers
-- ============================================
CREATE TABLE JTC_Sales (
    SaleId BIGINT PRIMARY KEY IDENTITY(1,1),
    SaleCode NVARCHAR(50) NOT NULL UNIQUE,
    SaleDate DATETIME NOT NULL DEFAULT GETDATE(),
    CustomerId INT NULL,
    CustomerName NVARCHAR(200) NULL,
    CustomerType NVARCHAR(50) DEFAULT 'WalkingCustomer',
    
    -- Amounts
    SubTotal DECIMAL(18,2) DEFAULT 0,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    TaxPercent DECIMAL(5,2) DEFAULT 0,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    NetAmount DECIMAL(18,2) DEFAULT 0,
    
    -- Payment
    PaidAmount DECIMAL(18,2) DEFAULT 0,
    ChangeAmount DECIMAL(18,2) DEFAULT 0,
    PaymentMethod NVARCHAR(50) DEFAULT 'Cash',
    PaymentStatus NVARCHAR(50) DEFAULT 'Paid',
    
    -- Status
    Status NVARCHAR(50) DEFAULT 'Completed',
    Notes NVARCHAR(MAX) NULL,
    
    -- User info
    CashierId INT NULL,
    CashierName NVARCHAR(100) NULL,
    
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Sales_Customer FOREIGN KEY (CustomerId) REFERENCES JTC_Customers(CustomerId),
    CONSTRAINT FK_Sales_Cashier FOREIGN KEY (CashierId) REFERENCES JTC_Users(UserId)
);
GO

CREATE NONCLUSTERED INDEX IX_Sales_SaleCode ON JTC_Sales(SaleCode);
CREATE NONCLUSTERED INDEX IX_Sales_SaleDate ON JTC_Sales(SaleDate);
CREATE NONCLUSTERED INDEX IX_Sales_CustomerId ON JTC_Sales(CustomerId) WHERE CustomerId IS NOT NULL;
GO

-- ============================================
-- 10. JTC_SaleItems - Sale line items
-- ============================================
CREATE TABLE JTC_SaleItems (
    SaleItemId BIGINT PRIMARY KEY IDENTITY(1,1),
    SaleId BIGINT NOT NULL,
    ProductId INT NULL,
    SKU NVARCHAR(100) NULL,
    ProductName NVARCHAR(300) NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitPrice DECIMAL(18,2) NOT NULL,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    LineTotal DECIMAL(18,2) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_SaleItems_Sale FOREIGN KEY (SaleId) REFERENCES JTC_Sales(SaleId) ON DELETE CASCADE,
    CONSTRAINT FK_SaleItems_Product FOREIGN KEY (ProductId) REFERENCES JTC_Products(ProductId)
);
GO

CREATE NONCLUSTERED INDEX IX_SaleItems_SaleId ON JTC_SaleItems(SaleId);
GO

-- ============================================
-- 11. JTC_Payments - Payment records
-- ============================================
CREATE TABLE JTC_Payments (
    PaymentId BIGINT PRIMARY KEY IDENTITY(1,1),
    SaleId BIGINT NULL,
    CustomerId INT NULL,
    PaymentDate DATETIME NOT NULL DEFAULT GETDATE(),
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    ReferenceNumber NVARCHAR(100) NULL,
    Notes NVARCHAR(500) NULL,
    ReceivedBy INT NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_Payments_Sale FOREIGN KEY (SaleId) REFERENCES JTC_Sales(SaleId),
    CONSTRAINT FK_Payments_Customer FOREIGN KEY (CustomerId) REFERENCES JTC_Customers(CustomerId)
);
GO

-- ============================================
-- 12. JTC_CreditLedger - Credit transactions
-- ============================================
CREATE TABLE JTC_CreditLedger (
    LedgerId BIGINT PRIMARY KEY IDENTITY(1,1),
    CustomerId INT NOT NULL,
    TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
    TransactionType NVARCHAR(50) NOT NULL,
    ReferenceType NVARCHAR(50) NULL,
    ReferenceId BIGINT NULL,
    Description NVARCHAR(300) NULL,
    DebitAmount DECIMAL(18,2) DEFAULT 0,
    CreditAmount DECIMAL(18,2) DEFAULT 0,
    RunningBalance DECIMAL(18,2) DEFAULT 0,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_CreditLedger_Customer FOREIGN KEY (CustomerId) REFERENCES JTC_Customers(CustomerId)
);
GO

CREATE NONCLUSTERED INDEX IX_CreditLedger_CustomerId ON JTC_CreditLedger(CustomerId);
GO

-- ============================================
-- 13. JTC_Purchases - Purchase orders
-- ============================================
CREATE TABLE JTC_Purchases (
    PurchaseId INT PRIMARY KEY IDENTITY(1,1),
    PurchaseCode NVARCHAR(50) NOT NULL UNIQUE,
    PurchaseDate DATETIME NOT NULL DEFAULT GETDATE(),
    SupplierId INT NULL,
    SupplierName NVARCHAR(200) NULL,
    
    SubTotal DECIMAL(18,2) DEFAULT 0,
    DiscountAmount DECIMAL(18,2) DEFAULT 0,
    TaxAmount DECIMAL(18,2) DEFAULT 0,
    NetAmount DECIMAL(18,2) DEFAULT 0,
    PaidAmount DECIMAL(18,2) DEFAULT 0,
    
    Status NVARCHAR(50) DEFAULT 'Pending',
    Notes NVARCHAR(MAX) NULL,
    
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Purchases_Supplier FOREIGN KEY (SupplierId) REFERENCES JTC_Suppliers(SupplierId)
);
GO

-- ============================================
-- 14. JTC_PurchaseItems - Purchase line items
-- ============================================
CREATE TABLE JTC_PurchaseItems (
    PurchaseItemId INT PRIMARY KEY IDENTITY(1,1),
    PurchaseId INT NOT NULL,
    ProductId INT NULL,
    SKU NVARCHAR(100) NULL,
    ProductName NVARCHAR(300) NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    UnitCost DECIMAL(18,2) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    ReceivedQuantity INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_PurchaseItems_Purchase FOREIGN KEY (PurchaseId) REFERENCES JTC_Purchases(PurchaseId) ON DELETE CASCADE,
    CONSTRAINT FK_PurchaseItems_Product FOREIGN KEY (ProductId) REFERENCES JTC_Products(ProductId)
);
GO

-- ============================================
-- 15. JTC_StockMovements - Inventory movements
-- ============================================
CREATE TABLE JTC_StockMovements (
    MovementId BIGINT PRIMARY KEY IDENTITY(1,1),
    ProductId INT NOT NULL,
    MovementDate DATETIME NOT NULL DEFAULT GETDATE(),
    MovementType NVARCHAR(50) NOT NULL,
    ReferenceType NVARCHAR(50) NULL,
    ReferenceId BIGINT NULL,
    QuantityBefore INT NOT NULL,
    QuantityChange INT NOT NULL,
    QuantityAfter INT NOT NULL,
    Notes NVARCHAR(500) NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    CONSTRAINT FK_StockMovements_Product FOREIGN KEY (ProductId) REFERENCES JTC_Products(ProductId)
);
GO

CREATE NONCLUSTERED INDEX IX_StockMovements_ProductId ON JTC_StockMovements(ProductId);
CREATE NONCLUSTERED INDEX IX_StockMovements_Date ON JTC_StockMovements(MovementDate);
GO

-- ============================================
-- 16. JTC_Repairs - Repair jobs
-- ============================================
CREATE TABLE JTC_Repairs (
    RepairId INT PRIMARY KEY IDENTITY(1,1),
    RepairCode NVARCHAR(50) NOT NULL UNIQUE,
    CustomerId INT NULL,
    CustomerName NVARCHAR(200) NOT NULL,
    CustomerPhone NVARCHAR(50) NULL,
    
    DeviceType NVARCHAR(100) NOT NULL,
    DeviceModel NVARCHAR(100) NULL,
    DeviceIMEI NVARCHAR(50) NULL,
    ProblemDescription NVARCHAR(MAX) NULL,
    
    ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
    EstimatedCompletionDate DATETIME NULL,
    CompletedDate DATETIME NULL,
    DeliveredDate DATETIME NULL,
    
    DiagnosisNotes NVARCHAR(MAX) NULL,
    RepairNotes NVARCHAR(MAX) NULL,
    
    EstimatedCost DECIMAL(18,2) DEFAULT 0,
    PartsCost DECIMAL(18,2) DEFAULT 0,
    LaborCost DECIMAL(18,2) DEFAULT 0,
    TotalCost DECIMAL(18,2) DEFAULT 0,
    PaidAmount DECIMAL(18,2) DEFAULT 0,
    
    Status NVARCHAR(50) DEFAULT 'Received',
    Priority NVARCHAR(20) DEFAULT 'Normal',
    
    AssignedTo INT NULL,
    
    CreatedBy INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedBy INT NULL,
    UpdatedAt DATETIME NULL,
    
    CONSTRAINT FK_Repairs_Customer FOREIGN KEY (CustomerId) REFERENCES JTC_Customers(CustomerId),
    CONSTRAINT FK_Repairs_AssignedTo FOREIGN KEY (AssignedTo) REFERENCES JTC_Users(UserId)
);
GO

-- ============================================
-- 17. JTC_Notifications - System notifications
-- ============================================
CREATE TABLE JTC_Notifications (
    NotificationId INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(MAX) NULL,
    NotificationType NVARCHAR(50) NOT NULL,
    Priority NVARCHAR(20) DEFAULT 'Normal',
    IsRead BIT DEFAULT 0,
    IsDismissed BIT DEFAULT 0,
    UserId INT NULL,
    ReferenceType NVARCHAR(50) NULL,
    ReferenceId INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    ReadAt DATETIME NULL,
    
    CONSTRAINT FK_Notifications_User FOREIGN KEY (UserId) REFERENCES JTC_Users(UserId)
);
GO

-- ============================================
-- 18. JTC_AuditLogs - Audit trail
-- ============================================
CREATE TABLE JTC_AuditLogs (
    AuditId BIGINT PRIMARY KEY IDENTITY(1,1),
    UserId INT NULL,
    Username NVARCHAR(100) NULL,
    Action NVARCHAR(100) NOT NULL,
    TableName NVARCHAR(100) NULL,
    RecordId NVARCHAR(50) NULL,
    OldValues NVARCHAR(MAX) NULL,
    NewValues NVARCHAR(MAX) NULL,
    IpAddress NVARCHAR(50) NULL,
    MachineName NVARCHAR(100) NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE NONCLUSTERED INDEX IX_AuditLogs_UserId ON JTC_AuditLogs(UserId);
CREATE NONCLUSTERED INDEX IX_AuditLogs_CreatedAt ON JTC_AuditLogs(CreatedAt);
GO

-- ============================================
-- 19. JTC_DailySummary - Pre-calculated summaries
-- ============================================
CREATE TABLE JTC_DailySummary (
    SummaryId INT PRIMARY KEY IDENTITY(1,1),
    SummaryDate DATE NOT NULL UNIQUE,
    TotalSales DECIMAL(18,2) DEFAULT 0,
    TotalSalesCount INT DEFAULT 0,
    TotalCashSales DECIMAL(18,2) DEFAULT 0,
    TotalCreditSales DECIMAL(18,2) DEFAULT 0,
    TotalDiscounts DECIMAL(18,2) DEFAULT 0,
    TotalPurchases DECIMAL(18,2) DEFAULT 0,
    TotalExpenses DECIMAL(18,2) DEFAULT 0,
    TotalCreditCollected DECIMAL(18,2) DEFAULT 0,
    OpeningCash DECIMAL(18,2) DEFAULT 0,
    ClosingCash DECIMAL(18,2) DEFAULT 0,
    Notes NVARCHAR(MAX) NULL,
    IsFinalized BIT DEFAULT 0,
    FinalizedBy INT NULL,
    FinalizedAt DATETIME NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

-- ============================================
-- 20. JTC_BillSequence - For thread-safe bill generation
-- ============================================
CREATE TABLE JTC_BillSequence (
    SequenceId INT PRIMARY KEY IDENTITY(1,1),
    SequenceDate DATE NOT NULL UNIQUE,
    LastSequence INT DEFAULT 0,
    UpdatedAt DATETIME DEFAULT GETDATE()
);
GO

-- ============================================
-- SEED DATA
-- ============================================

-- Insert Roles
INSERT INTO JTC_Roles (RoleName, Description, Permissions) VALUES
('Admin', 'Full system access', '{"all": true}'),
('Manager', 'Management access without system settings', '{"sales": true, "inventory": true, "reports": true, "customers": true}'),
('Cashier', 'POS and basic sales access', '{"sales": true, "inventory_view": true}');
GO

-- Insert Default Admin User (Password: admin123)
INSERT INTO JTC_Users (Username, PasswordHash, FullName, RoleId, IsActive) VALUES
('admin', '$2a$11$rBFR8K8n2PqkEQIZc8kz7.vDwlVUz8wd3KPzJzYqL2KG5V5P5Y5me', 'System Administrator', 1, 1),
('cashier1', '$2a$11$rBFR8K8n2PqkEQIZc8kz7.vDwlVUz8wd3KPzJzYqL2KG5V5P5Y5me', 'Ahmad Ali', 3, 1);
GO

-- Insert Price Tiers
INSERT INTO JTC_PriceTiers (TierName, DisplayName, DiscountPercent, IsDefault) VALUES
('WalkingCustomer', 'Walking Customer', 0.00, 1),
('Shopkeeper', 'Shopkeeper/Wholesale', 0.00, 0),
('Salesman', 'Salesman/Agent', 0.00, 0);
GO

-- Insert Categories
INSERT INTO JTC_Categories (CategoryName, Description, DisplayOrder) VALUES
('Mobile Phones', 'Smartphones and feature phones', 1),
('Accessories', 'Mobile accessories', 2),
('Chargers & Cables', 'Charging accessories', 3),
('Cases & Covers', 'Protective cases', 4),
('Headphones & Earphones', 'Audio accessories', 5),
('Power Banks', 'Portable chargers', 6),
('Screen Protectors', 'Tempered glass and films', 7),
('Spare Parts', 'Repair parts', 8);
GO

-- Insert Sample Products
INSERT INTO JTC_Products (SKU, DisplayName, CategoryId, PurchasePrice, RetailPrice, WholesalerPrice, SalesmanPrice, StockQuantity, ReorderLevel) VALUES
('SAM-A14-BLK', 'Samsung Galaxy A14 Black', 1, 24000.00, 26500.00, 25500.00, 25800.00, 15, 5),
('SAM-A34-BLU', 'Samsung Galaxy A34 Blue', 1, 42000.00, 45000.00, 43500.00, 44000.00, 10, 3),
('CHG-TYPEC-25W', 'Type-C Fast Charger 25W', 3, 350.00, 500.00, 450.00, 470.00, 50, 20),
('CHG-TYPEC-65W', 'Type-C Super Fast Charger 65W', 3, 800.00, 1200.00, 1050.00, 1100.00, 30, 10),
('CBL-TYPEC-1M', 'USB Type-C Cable 1M', 3, 80.00, 150.00, 120.00, 130.00, 100, 30),
('CBL-TYPEC-2M', 'USB Type-C Cable 2M', 3, 120.00, 200.00, 170.00, 180.00, 80, 25),
('CASE-A14-CLR', 'Samsung A14 Clear Case', 4, 50.00, 150.00, 100.00, 120.00, 40, 15),
('TG-A14', 'Samsung A14 Tempered Glass', 7, 30.00, 100.00, 70.00, 80.00, 60, 20),
('EP-BUDS-BLK', 'Wireless Earbuds Black', 5, 400.00, 700.00, 600.00, 650.00, 25, 10),
('PB-10000', 'Power Bank 10000mAh', 6, 600.00, 1000.00, 850.00, 900.00, 20, 8);
GO

-- Insert Settings
INSERT INTO JTC_Settings (SettingKey, SettingValue, SettingType, Description) VALUES
('ShopName', 'JUNAID TELECOM', 'String', 'Shop name for receipts'),
('ShopNameUrdu', 'جوناید ٹیلی کام', 'String', 'Shop name in Urdu'),
('Phone1', '03457701965', 'String', 'Primary phone (Altaf Hussain)'),
('Phone2', '03488651965', 'String', 'Secondary phone (Mansoor Ul Haq)'),
('Address', 'Main Bazaar, Mobile Market', 'String', 'Shop address'),
('TaxPercent', '0', 'Decimal', 'Default tax percentage'),
('LowStockWarning', '1', 'Boolean', 'Show low stock warnings'),
('PrintReceiptOnSale', '1', 'Boolean', 'Auto print receipt after sale'),
('AllowNegativeStock', '0', 'Boolean', 'Allow selling with negative stock'),
('SessionTimeoutMinutes', '30', 'Integer', 'Session timeout in minutes');
GO

PRINT 'JTC POS Database created successfully!';
GO
