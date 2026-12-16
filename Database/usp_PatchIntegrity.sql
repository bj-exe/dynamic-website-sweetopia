CREATE OR ALTER PROCEDURE dbo.usp_PatchIntegrity
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @skipped int = 0;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''FirstName'') IS NULL ALTER TABLE dbo.Users ADD FirstName nvarchar(50) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''LastName'') IS NULL ALTER TABLE dbo.Users ADD LastName nvarchar(50) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''Street'') IS NULL ALTER TABLE dbo.Users ADD Street nvarchar(120) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''City'') IS NULL ALTER TABLE dbo.Users ADD City nvarchar(60) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''Province'') IS NULL ALTER TABLE dbo.Users ADD Province nvarchar(60) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''PostalCode'') IS NULL ALTER TABLE dbo.Users ADD PostalCode nvarchar(4) NOT NULL DEFAULT '''';');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''FullName'') IS NOT NULL EXEC(''UPDATE dbo.Users SET
                FirstName = CASE WHEN CHARINDEX('''' '''', FullName) > 0 THEN LEFT(FullName, CHARINDEX('''' '''', FullName) - 1) ELSE FullName END,
                LastName  = CASE WHEN CHARINDEX('''' '''', FullName) > 0 THEN LTRIM(SUBSTRING(FullName, CHARINDEX('''' '''', FullName) + 1, 100)) ELSE '''''''' END
              WHERE FirstName = '''''''''');');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''Address'') IS NOT NULL EXEC(''UPDATE dbo.Users SET Street = COALESCE(Address, '''''''') WHERE Street = '''''''''');');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'UPDATE dbo.Users SET Phone = REPLACE(REPLACE(REPLACE(REPLACE(COALESCE(Phone, ''''), '' '', ''''), ''-'', ''''), ''+63'', ''0''), ''+'', '''');');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'ALTER TABLE dbo.Users ALTER COLUMN Phone nvarchar(11) NOT NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''FullName'') IS NOT NULL ALTER TABLE dbo.Users DROP COLUMN FullName;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF COL_LENGTH(''dbo.Users'', ''Address'') IS NOT NULL ALTER TABLE dbo.Users DROP COLUMN Address;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'ALTER TABLE dbo.Items ALTER COLUMN ImageKey nvarchar(60) NOT NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'ALTER TABLE dbo.Purchases ALTER COLUMN ImageKey nvarchar(60) NOT NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'ALTER TABLE dbo.Purchases ALTER COLUMN ItemId int NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'DELETE FROM dbo.Purchases WHERE UserId NOT IN (SELECT Id FROM dbo.Users);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'UPDATE dbo.Purchases SET ItemId = NULL WHERE ItemId IS NOT NULL AND ItemId NOT IN (SELECT Id FROM dbo.Items);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'UPDATE dbo.ActivityLogs SET UserId = NULL WHERE UserId IS NOT NULL AND UserId NOT IN (SELECT Id FROM dbo.Users);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.FK_Purchases_Users_UserId'', ''F'') IS NULL ALTER TABLE dbo.Purchases ADD CONSTRAINT FK_Purchases_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.FK_Purchases_Items_ItemId'', ''F'') IS NULL ALTER TABLE dbo.Purchases ADD CONSTRAINT FK_Purchases_Items_ItemId FOREIGN KEY (ItemId) REFERENCES dbo.Items(Id) ON DELETE SET NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.FK_ActivityLogs_Users_UserId'', ''F'') IS NULL ALTER TABLE dbo.ActivityLogs ADD CONSTRAINT FK_ActivityLogs_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE SET NULL;');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Users_Role'', ''C'') IS NULL ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Role CHECK ([Role] IN (''Admin'',''User''));');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Users_Status'', ''C'') IS NULL ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Status CHECK ([Status] IN (''Active'',''Inactive''));');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Users_Phone'', ''C'') IS NULL ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_Phone CHECK (LEN([Phone]) = 11 AND [Phone] LIKE ''09%'' AND [Phone] NOT LIKE ''%[^0-9]%'');');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Users_PostalCode'', ''C'') IS NULL ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_PostalCode CHECK (LEN([PostalCode]) = 4 AND [PostalCode] NOT LIKE ''%[^0-9]%'');');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Owners_DisplayOrder'', ''C'') IS NULL ALTER TABLE dbo.Owners ADD CONSTRAINT CK_Owners_DisplayOrder CHECK ([DisplayOrder] >= 0);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Items_Type'', ''C'') IS NULL ALTER TABLE dbo.Items ADD CONSTRAINT CK_Items_Type CHECK ([Type] IN (''Product'',''Service'',''Equipment''));');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Items_Price'', ''C'') IS NULL ALTER TABLE dbo.Items ADD CONSTRAINT CK_Items_Price CHECK ([Price] >= 0);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Purchases_Quantity'', ''C'') IS NULL ALTER TABLE dbo.Purchases ADD CONSTRAINT CK_Purchases_Quantity CHECK ([Quantity] > 0);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Purchases_UnitPrice'', ''C'') IS NULL ALTER TABLE dbo.Purchases ADD CONSTRAINT CK_Purchases_UnitPrice CHECK ([UnitPrice] >= 0);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_Purchases_Total'', ''C'') IS NULL ALTER TABLE dbo.Purchases ADD CONSTRAINT CK_Purchases_Total CHECK ([Total] = [UnitPrice] * [Quantity]);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF OBJECT_ID(''dbo.CK_ActivityLogs_EventType'', ''C'') IS NULL ALTER TABLE dbo.ActivityLogs ADD CONSTRAINT CK_ActivityLogs_EventType CHECK ([EventType] IN (''SignIn'',''SignUp'',''FailedSignIn''));');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Items_Name'' AND object_id = OBJECT_ID(''dbo.Items'')) CREATE UNIQUE INDEX IX_Items_Name ON dbo.Items(Name);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Items_Type_IsActive'' AND object_id = OBJECT_ID(''dbo.Items'')) CREATE INDEX IX_Items_Type_IsActive ON dbo.Items(Type, IsActive);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Purchases_UserId'' AND object_id = OBJECT_ID(''dbo.Purchases'')) CREATE INDEX IX_Purchases_UserId ON dbo.Purchases(UserId);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Purchases_ItemId'' AND object_id = OBJECT_ID(''dbo.Purchases'')) CREATE INDEX IX_Purchases_ItemId ON dbo.Purchases(ItemId);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_Purchases_PurchasedAt'' AND object_id = OBJECT_ID(''dbo.Purchases'')) CREATE INDEX IX_Purchases_PurchasedAt ON dbo.Purchases(PurchasedAt);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_ActivityLogs_UserId'' AND object_id = OBJECT_ID(''dbo.ActivityLogs'')) CREATE INDEX IX_ActivityLogs_UserId ON dbo.ActivityLogs(UserId);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;

    BEGIN TRY
        EXEC(N'IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = ''IX_ActivityLogs_EventType_CreatedAt'' AND object_id = OBJECT_ID(''dbo.ActivityLogs'')) CREATE INDEX IX_ActivityLogs_EventType_CreatedAt ON dbo.ActivityLogs(EventType, CreatedAt);');
    END TRY
    BEGIN CATCH
        SET @skipped = @skipped + 1;
    END CATCH;
END
