CREATE OR ALTER PROCEDURE dbo.usp_Setup_Counts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT (SELECT COUNT(*) FROM dbo.Users WHERE [Role] = 'Admin') AS Admins,
           (SELECT COUNT(*) FROM dbo.Users WHERE [Role] = 'User') AS Customers,
           (SELECT COUNT(*) FROM dbo.BusinessProfiles) AS Profiles,
           (SELECT COUNT(*) FROM dbo.Owners) AS Owners,
           (SELECT COUNT(*) FROM dbo.Items) AS Items;
END
GO
