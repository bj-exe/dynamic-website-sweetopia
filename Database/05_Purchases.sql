CREATE OR ALTER PROCEDURE dbo.usp_Purchases_Add
    @UserId int,
    @ItemId int,
    @Quantity int,
    @PurchasedAt datetime2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Purchases (UserId, ItemId, ItemName, ItemType, ImageKey, UnitPrice, Quantity, Total, PurchasedAt)
    SELECT @UserId, Id, [Name], [Type], ImageKey, Price, @Quantity, Price * @Quantity, COALESCE(@PurchasedAt, GETDATE())
    FROM dbo.Items
    WHERE Id = @ItemId AND IsActive = 1 AND [Type] <> 'Equipment';

    SELECT @@ROWCOUNT AS Number;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Purchases_ListByUser
    @UserId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, UserId, ItemId, ItemName, ItemType, ImageKey, UnitPrice, Quantity, Total, PurchasedAt
    FROM dbo.Purchases
    WHERE UserId = @UserId
    ORDER BY PurchasedAt DESC, Id DESC;
END
GO
