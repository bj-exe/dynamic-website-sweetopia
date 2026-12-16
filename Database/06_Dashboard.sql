CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_FirstActivity
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT MIN(CreatedAt) FROM dbo.ActivityLogs) AS FirstLog,
           (SELECT MIN(PurchasedAt) FROM dbo.Purchases) AS FirstSale;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_UserCounts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Status] AS Name, COUNT(*) AS Number
    FROM dbo.Users
    WHERE [Role] = 'User'
    GROUP BY [Status];
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_ItemCounts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT [Type] AS Name, COUNT(*) AS Number
    FROM dbo.Items
    GROUP BY [Type]
    UNION ALL
    SELECT 'Hidden', COUNT(*)
    FROM dbo.Items
    WHERE IsActive = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_EventCounts
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT EventType AS Name, COUNT(*) AS Number
    FROM dbo.ActivityLogs
    WHERE CreatedAt >= @From AND CreatedAt < @ToExclusive
    GROUP BY EventType;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_SalesTotals
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Entries,
           COALESCE(SUM(Quantity), 0) AS Units,
           COALESCE(SUM(Total), 0) AS Revenue
    FROM dbo.Purchases
    WHERE PurchasedAt >= @From AND PurchasedAt < @ToExclusive;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_DailyEvents
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(CreatedAt AS date) AS [Day], EventType, COUNT(*) AS Number
    FROM dbo.ActivityLogs
    WHERE CreatedAt >= @From AND CreatedAt < @ToExclusive
    GROUP BY CAST(CreatedAt AS date), EventType;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_SaleLines
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.PurchasedAt, CONCAT(u.FirstName, ' ', u.LastName) AS Buyer, p.ItemName, p.ItemType, p.Quantity, p.Total
    FROM dbo.Purchases p
    INNER JOIN dbo.Users u ON u.Id = p.UserId
    WHERE p.PurchasedAt >= @From AND p.PurchasedAt < @ToExclusive
    ORDER BY p.PurchasedAt;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_SalesByType
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ItemType AS Name, COALESCE(SUM(Total), 0) AS Revenue, COALESCE(SUM(Quantity), 0) AS Units, COUNT(*) AS Orders
    FROM dbo.Purchases
    WHERE PurchasedAt >= @From AND PurchasedAt < @ToExclusive
    GROUP BY ItemType
    ORDER BY SUM(Total) DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_TopItems
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5) ItemName, ItemType, ImageKey, SUM(Quantity) AS Units, SUM(Total) AS Revenue
    FROM dbo.Purchases
    WHERE PurchasedAt >= @From AND PurchasedAt < @ToExclusive
    GROUP BY ItemName, ItemType, ImageKey
    ORDER BY SUM(Quantity) DESC, SUM(Total) DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Dashboard_RecentPurchases
    @From datetime2,
    @ToExclusive datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5) p.PurchasedAt, CONCAT(u.FirstName, ' ', u.LastName) AS Buyer, p.ItemName, p.ImageKey, p.Quantity, p.Total
    FROM dbo.Purchases p
    INNER JOIN dbo.Users u ON u.Id = p.UserId
    WHERE p.PurchasedAt >= @From AND p.PurchasedAt < @ToExclusive
    ORDER BY p.PurchasedAt DESC;
END
GO
