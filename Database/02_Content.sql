CREATE OR ALTER PROCEDURE dbo.usp_BusinessProfile_Get
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (1) Id, BusinessName, Tagline, HeroBadge, HeroTitle, HeroAccent, HeroText, AboutTitle, AboutIntro, AboutHeading, About, MissionTitle, Mission, VisionTitle, Vision, Quote, QuoteCaption, ContactTitle, ContactIntro, [Address], Phone, Email, OpeningHours, AboutUpdatedAt, ContactUpdatedAt
    FROM dbo.BusinessProfiles
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BusinessProfile_SaveAbout
    @BusinessName nvarchar(100),
    @About nvarchar(3000),
    @Tagline nvarchar(200) = NULL,
    @HeroBadge nvarchar(60) = NULL,
    @HeroTitle nvarchar(80) = NULL,
    @HeroAccent nvarchar(40) = NULL,
    @HeroText nvarchar(300) = NULL,
    @AboutTitle nvarchar(100) = NULL,
    @AboutIntro nvarchar(300) = NULL,
    @AboutHeading nvarchar(100) = NULL,
    @MissionTitle nvarchar(100) = NULL,
    @Mission nvarchar(500) = NULL,
    @VisionTitle nvarchar(100) = NULL,
    @Vision nvarchar(500) = NULL,
    @Quote nvarchar(200) = NULL,
    @QuoteCaption nvarchar(80) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.BusinessProfiles (BusinessName, About, AboutUpdatedAt, ContactUpdatedAt)
    SELECT @BusinessName, @About, GETDATE(), GETDATE()
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BusinessProfiles);

    UPDATE dbo.BusinessProfiles
    SET BusinessName = @BusinessName,
        Tagline = @Tagline,
        HeroBadge = @HeroBadge,
        HeroTitle = @HeroTitle,
        HeroAccent = @HeroAccent,
        HeroText = @HeroText,
        AboutTitle = @AboutTitle,
        AboutIntro = @AboutIntro,
        AboutHeading = @AboutHeading,
        About = @About,
        MissionTitle = @MissionTitle,
        Mission = @Mission,
        VisionTitle = @VisionTitle,
        Vision = @Vision,
        Quote = @Quote,
        QuoteCaption = @QuoteCaption,
        AboutUpdatedAt = GETDATE();
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_BusinessProfile_SaveContact
    @Address nvarchar(200),
    @Phone nvarchar(30),
    @Email nvarchar(120),
    @ContactTitle nvarchar(100) = NULL,
    @ContactIntro nvarchar(300) = NULL,
    @OpeningHours nvarchar(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.BusinessProfiles (BusinessName, About, ContactUpdatedAt, AboutUpdatedAt)
    SELECT '', '', GETDATE(), GETDATE()
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BusinessProfiles);

    UPDATE dbo.BusinessProfiles
    SET ContactTitle = @ContactTitle,
        ContactIntro = @ContactIntro,
        [Address] = @Address,
        Phone = @Phone,
        Email = @Email,
        OpeningHours = @OpeningHours,
        ContactUpdatedAt = GETDATE();
END
GO
