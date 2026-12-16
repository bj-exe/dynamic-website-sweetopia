CREATE OR ALTER PROCEDURE dbo.usp_PatchBusinessProfile
AS
BEGIN
    SET NOCOUNT ON;
    IF COL_LENGTH('dbo.BusinessProfiles', 'HeroBadge') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [HeroBadge] nvarchar(60) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'HeroTitle') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [HeroTitle] nvarchar(80) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'HeroAccent') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [HeroAccent] nvarchar(40) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'HeroText') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [HeroText] nvarchar(300) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'AboutTitle') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [AboutTitle] nvarchar(100) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'AboutIntro') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [AboutIntro] nvarchar(300) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'AboutHeading') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [AboutHeading] nvarchar(100) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'MissionTitle') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [MissionTitle] nvarchar(100) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'VisionTitle') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [VisionTitle] nvarchar(100) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'Quote') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [Quote] nvarchar(200) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'QuoteCaption') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [QuoteCaption] nvarchar(80) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'ContactTitle') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [ContactTitle] nvarchar(100) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'ContactIntro') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [ContactIntro] nvarchar(300) NULL;
    IF COL_LENGTH('dbo.BusinessProfiles', 'AboutUpdatedAt') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [AboutUpdatedAt] datetime2 NOT NULL DEFAULT GETDATE();
    IF COL_LENGTH('dbo.BusinessProfiles', 'ContactUpdatedAt') IS NULL ALTER TABLE dbo.BusinessProfiles ADD [ContactUpdatedAt] datetime2 NOT NULL DEFAULT GETDATE();
END
