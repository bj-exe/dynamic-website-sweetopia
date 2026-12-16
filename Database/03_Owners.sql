CREATE OR ALTER PROCEDURE dbo.usp_Owners_ListPublic
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FullName, Position, Bio, Email, DisplayOrder, IsActive, UpdatedAt
    FROM dbo.Owners
    WHERE IsActive = 1
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_Count
    @Q nvarchar(100) = NULL,
    @Status nvarchar(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS Number
    FROM dbo.Owners
    WHERE (@Status IS NULL OR (@Status = 'Shown' AND IsActive = 1) OR (@Status = 'Hidden' AND IsActive = 0))
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER(FullName)) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(Position)) > 0);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_List
    @Q nvarchar(100) = NULL,
    @Status nvarchar(10) = NULL,
    @Offset int = 0,
    @Take int = 8
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FullName, Position, Bio, Email, DisplayOrder, IsActive, UpdatedAt
    FROM dbo.Owners
    WHERE (@Status IS NULL OR (@Status = 'Shown' AND IsActive = 1) OR (@Status = 'Hidden' AND IsActive = 0))
      AND (@Q IS NULL
           OR CHARINDEX(LOWER(@Q), LOWER(FullName)) > 0
           OR CHARINDEX(LOWER(@Q), LOWER(Position)) > 0)
    ORDER BY DisplayOrder, Id
    OFFSET @Offset ROWS FETCH NEXT @Take ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_Get
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FullName, Position, Bio, Email, DisplayOrder, IsActive, UpdatedAt
    FROM dbo.Owners
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_NextOrder
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) + 1 AS Number
    FROM dbo.Owners;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_Save
    @Id int,
    @FullName nvarchar(80),
    @Position nvarchar(80),
    @DisplayOrder int,
    @IsActive bit,
    @Bio nvarchar(1000) = NULL,
    @Email nvarchar(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Owners
    SET FullName = @FullName,
        Position = @Position,
        Bio = @Bio,
        Email = @Email,
        DisplayOrder = @DisplayOrder,
        IsActive = @IsActive,
        UpdatedAt = GETDATE()
    WHERE Id = @Id;

    INSERT INTO dbo.Owners (FullName, Position, Bio, Email, DisplayOrder, IsActive, UpdatedAt)
    SELECT @FullName, @Position, @Bio, @Email, @DisplayOrder, @IsActive, GETDATE()
    WHERE @Id = 0;

    SELECT CASE WHEN @Id = 0 THEN CAST(SCOPE_IDENTITY() AS int) ELSE @Id END AS Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Owners_Delete
    @Id int
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Owners
    WHERE Id = @Id;
END
GO
