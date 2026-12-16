CREATE OR ALTER PROCEDURE dbo.usp_Users_GetLoginByEmail
    @Email nvarchar(120)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FirstName, LastName, Email, PasswordHash, [Role], [Status]
    FROM dbo.Users
    WHERE Email = @Email;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_EmailExists
    @Email nvarchar(120),
    @ExceptUserId int = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Users
    WHERE Email = @Email AND Id <> @ExceptUserId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_Create
    @FirstName nvarchar(50),
    @LastName nvarchar(50),
    @Email nvarchar(120),
    @PasswordHash nvarchar(200),
    @Phone nvarchar(11),
    @Street nvarchar(120),
    @City nvarchar(60),
    @Province nvarchar(60),
    @PostalCode nvarchar(4),
    @Role nvarchar(20) = 'User',
    @Status nvarchar(20) = 'Active',
    @CreatedAt datetime2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Users (FirstName, LastName, Email, PasswordHash, Phone, Street, City, Province, PostalCode, [Role], [Status], CreatedAt)
    VALUES (@FirstName, @LastName, @Email, @PasswordHash, @Phone, @Street, @City, @Province, @PostalCode, @Role, @Status, COALESCE(@CreatedAt, GETDATE()));

    SELECT CAST(SCOPE_IDENTITY() AS int) AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_GetById
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FirstName, LastName, Email, Phone, Street, City, Province, PostalCode, [Role], [Status], CreatedAt, LastLoginAt
    FROM dbo.Users
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_GetPasswordHash
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PasswordHash AS Text
    FROM dbo.Users
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_UpdateProfile
    @Id int,
    @FirstName nvarchar(50),
    @LastName nvarchar(50),
    @Email nvarchar(120),
    @Phone nvarchar(11),
    @Street nvarchar(120),
    @City nvarchar(60),
    @Province nvarchar(60),
    @PostalCode nvarchar(4),
    @PasswordHash nvarchar(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Users
    SET FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        Street = @Street,
        City = @City,
        Province = @Province,
        PostalCode = @PostalCode,
        PasswordHash = COALESCE(@PasswordHash, PasswordHash)
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_RecordSignIn
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Users
    SET LastLoginAt = GETDATE()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_IsActive
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Users
    WHERE Id = @Id AND [Status] = 'Active';
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_CountActive
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Users
    WHERE [Role] = 'User' AND [Status] = 'Active';
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActivityLog_Add
    @Email nvarchar(120),
    @EventType nvarchar(20),
    @UserId int = NULL,
    @CreatedAt datetime2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.ActivityLogs (UserId, Email, EventType, CreatedAt)
    VALUES (@UserId, @Email, @EventType, COALESCE(@CreatedAt, GETDATE()));
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_Count
    @Q nvarchar(120) = NULL,
    @Status nvarchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Users
    WHERE [Role] = 'User'
      AND (@Status IS NULL OR [Status] = @Status)
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER(CONCAT(FirstName, ' ', LastName))) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(Email)) > 0
       OR CHARINDEX(LOWER(@Q), Phone) > 0);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_List
    @Q nvarchar(120) = NULL,
    @Status nvarchar(20) = NULL,
    @Offset int = 0,
    @Take int = 8
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FirstName, LastName, Email, Phone, Street, City, Province, PostalCode, [Role], [Status], CreatedAt, LastLoginAt
    FROM dbo.Users
    WHERE [Role] = 'User'
      AND (@Status IS NULL OR [Status] = @Status)
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER(CONCAT(FirstName, ' ', LastName))) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(Email)) > 0
       OR CHARINDEX(LOWER(@Q), Phone) > 0)
    ORDER BY LastName, FirstName, Id
    OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_GetDetails
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FirstName, LastName, Email, Phone, Street, City, Province, PostalCode, [Role], [Status], CreatedAt, LastLoginAt
    FROM dbo.Users
    WHERE Id = @Id AND [Role] = 'User';
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_Summary
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT COUNT(*) FROM dbo.Purchases WHERE UserId = @Id) AS PurchaseCount,
           (SELECT COALESCE(SUM(Total), 0) FROM dbo.Purchases WHERE UserId = @Id) AS TotalSpent,
           (SELECT COUNT(*) FROM dbo.ActivityLogs WHERE UserId = @Id AND EventType = 'SignIn') AS SignInCount;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_SetStatus
    @Id int,
    @Status nvarchar(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Users
    SET [Status] = @Status
    WHERE Id = @Id AND [Role] = 'User';
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Users_Remove
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    DELETE FROM dbo.Purchases
    WHERE UserId IN (SELECT Id FROM dbo.Users WHERE Id = @Id AND [Role] = 'User');

    DELETE FROM dbo.Users
    WHERE Id = @Id AND [Role] = 'User';

    COMMIT TRANSACTION;
END
GO
