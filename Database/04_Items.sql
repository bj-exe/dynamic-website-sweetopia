CREATE OR ALTER PROCEDURE dbo.usp_Items_ListPublic
    @Type nvarchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, [Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Items
    WHERE IsActive = 1 AND (@Type IS NULL OR [Type] = @Type)
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_Latest
    @Take int = 4
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Take) Id, [Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Items
    WHERE IsActive = 1 AND [Type] = 'Product'
    ORDER BY Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_GetAvailable
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, [Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Items
    WHERE Id = @Id AND IsActive = 1 AND [Type] <> 'Equipment';
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_Count
    @Q nvarchar(100) = NULL,
    @Status nvarchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Items
    WHERE (@Status IS NULL OR (@Status = 'Shown' AND IsActive = 1) OR (@Status = 'Hidden' AND IsActive = 0))
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER([Name])) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(COALESCE(Category, ''))) > 0);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_List
    @Q nvarchar(100) = NULL,
    @Status nvarchar(10) = NULL,
    @Offset int = 0,
    @Take int = 8
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, [Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Items
    WHERE (@Status IS NULL OR (@Status = 'Shown' AND IsActive = 1) OR (@Status = 'Hidden' AND IsActive = 0))
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER([Name])) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(COALESCE(Category, ''))) > 0)
    ORDER BY Id
    OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_Get
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, [Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Items
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_NameExists
    @Name nvarchar(100),
    @ExceptId int = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Items
    WHERE [Name] = @Name AND Id <> @ExceptId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_Save
    @Id int,
    @Name nvarchar(100),
    @Type nvarchar(20),
    @Price decimal(18,2),
    @ImageKey nvarchar(60),
    @IsActive bit,
    @Category nvarchar(60) = NULL,
    @Description nvarchar(1000) = NULL,
    @Unit nvarchar(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Items
    SET [Name] = @Name,
        [Type] = @Type,
        Category = @Category,
        [Description] = @Description,
        Price = @Price,
        Unit = @Unit,
        ImageKey = @ImageKey,
        IsActive = @IsActive,
        UpdatedAt = GETDATE()
    WHERE Id = @Id;

    INSERT INTO dbo.Items ([Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt)
    SELECT @Name, @Type, @Category, @Description, @Price, @Unit, @ImageKey, @IsActive, GETDATE(), GETDATE()
    WHERE @Id = 0;

    SELECT CASE WHEN @Id = 0 THEN CAST(SCOPE_IDENTITY() AS int) ELSE @Id END AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Items_Delete
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Items
    WHERE Id = @Id;
END
GO
