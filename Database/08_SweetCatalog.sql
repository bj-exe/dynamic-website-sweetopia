CREATE OR ALTER PROCEDURE dbo.usp_SeedSweetCatalog
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @LockResult int;
    EXEC @LockResult = sys.sp_getapplock
        @Resource = N'Sweetopia.SweetCatalog', @LockMode = 'Exclusive', @LockTimeout = 10000;
    IF @LockResult < 0
        THROW 50001, 'Could not acquire the sweet catalog seed lock.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 1 AND major_id = OBJECT_ID(N'dbo.Items') AND minor_id = 0
          AND [name] = N'SweetCatalogSeeded'
    )
    BEGIN
        UPDATE item
        SET Category = seed.NewCategory, UpdatedAt = GETDATE()
        FROM dbo.Items item
        INNER JOIN (VALUES
            (N'Rainbow Lollipops', N'Lollipops', N'Hard & Slow-Dissolving'),
            (N'Chocolate Truffles', N'Chocolate', N'Chocolate-Based'),
            (N'Gummy Bears Jar', N'Gummies', N'Chewy & Gummy'),
            (N'Cotton Candy', N'Classics', N'Crunchy, Aerated & Powdery')
        ) seed ([Name], OriginalCategory, NewCategory)
            ON item.[Name] = seed.[Name] AND item.Category = seed.OriginalCategory
        WHERE item.[Type] = N'Product';

        INSERT INTO dbo.Items ([Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt)
        SELECT seed.[Name], N'Product', seed.Category, seed.[Description], seed.Price, seed.Unit, seed.ImageKey,
               1, GETDATE(), GETDATE()
        FROM (VALUES
            (N'Strawberry Sour Belts', N'Chewy & Gummy', N'Tangy strawberry strips with a crunchy coating of sour sugar.', 135, N'100 g bag', N'strawberry-sour-belts'),
            (N'Vanilla Saltwater Taffy', N'Chewy & Gummy', N'Soft pulled candy with a creamy vanilla flavor and a touch of salt.', 145, N'100 g bag', N'vanilla-saltwater-taffy'),
            (N'Butterscotch Drops', N'Hard & Slow-Dissolving', N'Golden boiled drops with a slow-melting buttery caramel flavor.', 110, N'100 g bag', N'butterscotch-drops'),
            (N'Blue Rock Candy', N'Hard & Slow-Dissolving', N'Crunchy blue raspberry sugar crystals grown on a wooden stick.', 95, N'stick', N'blue-rock-candy'),
            (N'Almond Milk Chocolate Bar', N'Chocolate-Based', N'Solid milk chocolate with a crisp snap and roasted almond pieces.', 185, N'75 g bar', N'almond-chocolate-bar'),
            (N'Honeycomb Toffee', N'Crunchy, Aerated & Powdery', N'Golden caramelized sugar with airy pockets and a light crunch.', 155, N'80 g bag', N'honeycomb-toffee'),
            (N'Freeze-Dried Marshmallow Bites', N'Crunchy, Aerated & Powdery', N'Pastel vanilla marshmallows with a crisp, airy bite.', 160, N'40 g bag', N'freeze-dried-marshmallows'),
            (N'Chili-Lime Tamarind Bites', N'Licorice, Nut & Spice', N'Tangy tamarind candy with bright lime and a dusting of chili sugar.', 125, N'85 g bag', N'chili-lime-tamarind')
        ) seed ([Name], Category, [Description], Price, Unit, ImageKey)
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.Items item WITH (UPDLOCK, HOLDLOCK) WHERE item.[Name] = seed.[Name]
        );

        EXEC sys.sp_addextendedproperty @name = N'SweetCatalogSeeded', @value = 1,
            @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Items';
    END

    IF NOT EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 1 AND major_id = OBJECT_ID(N'dbo.Items') AND minor_id = 0
          AND [name] = N'SweetMenuExpansionSeeded'
    )
    BEGIN
        INSERT INTO dbo.Items ([Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt)
        SELECT seed.[Name], N'Product', seed.Category, seed.[Description], seed.Price, seed.Unit, seed.ImageKey,
               1, GETDATE(), GETDATE()
        FROM (VALUES
            (N'Cloudberry Puffs', N'Crunchy, Aerated & Powdery', N'Soft strawberry and vanilla marshmallow ropes twisted in pink and white and lightly dusted with sugar.', 125, N'80 g bag', N'cloudberry-puffs'),
            (N'Midnight Salt Bark', N'Chocolate-Based', N'Thin shards of dark chocolate bark topped with flaky sea salt and crushed almonds.', 190, N'80 g bag', N'midnight-salt-bark'),
            (N'Toasted Almond Pebbles', N'Chocolate-Based', N'Whole roasted almonds rolled in smooth milk chocolate with a satin finish.', 175, N'90 g bag', N'toasted-almond-pebbles'),
            (N'Sherbet Dip Tube', N'Crunchy, Aerated & Powdery', N'A white candy stick for dipping into pale yellow lemon sherbet powder that fizzes on your tongue.', 75, N'30 g cup', N'sherbet-dip-tube'),
            (N'Salted Mango Ribbons', N'Licorice, Nut & Spice', N'Thin, chewy strips of golden dried mango finished with a light dusting of salt.', 150, N'80 g bag', N'salted-mango-ribbons'),
            (N'Crimson Twist Rope', N'Licorice, Nut & Spice', N'Glossy red berry licorice ropes with ribbed sides and hollow centers.', 115, N'90 g bag', N'crimson-twist-rope'),
            (N'Pistachio Nougat Cubes', N'Licorice, Nut & Spice', N'Chewy vanilla nougat cut into squares and studded with roasted green pistachios.', 185, N'80 g box', N'pistachio-nougat-cubes'),
            (N'Riverbed Pebbles', N'Chocolate-Based', N'Chocolate-flavored candy pieces with speckled shells shaped like slate, rust, and tan river stones.', 155, N'90 g bag', N'riverbed-pebbles'),
            (N'Comet Jawbreakers', N'Hard & Slow-Dissolving', N'Oversized white jawbreakers with colorful speckles and rings of hard fruit candy inside.', 95, N'each', N'comet-jawbreakers')
        ) seed ([Name], Category, [Description], Price, Unit, ImageKey)
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.Items item WITH (UPDLOCK, HOLDLOCK) WHERE item.[Name] = seed.[Name]
        );

        EXEC sys.sp_addextendedproperty @name = N'SweetMenuExpansionSeeded', @value = 1,
            @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Items';
    END

    IF NOT EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 1 AND major_id = OBJECT_ID(N'dbo.Items') AND minor_id = 0
          AND [name] = N'EventServicesSeeded'
    )
    BEGIN
        INSERT INTO dbo.Items ([Name], [Type], Category, [Description], Price, Unit, ImageKey, IsActive, CreatedAt, UpdatedAt)
        SELECT seed.[Name], N'Service', seed.Category, seed.[Description], seed.Price, seed.Unit, seed.ImageKey,
               1, GETDATE(), GETDATE()
        FROM (VALUES
            (N'Cotton Candy Live Station', N'Live Stations', N'A candy maker spins fresh cotton candy on paper cones at your birthday, school fair, or party.', 2800, N'event', N'cotton-candy-live-station'),
            (N'Chocolate Dipping Bar', N'Live Stations', N'A staffed dessert bar with melted chocolate, fruit and marshmallow skewers, and a selection of toppings.', 3600, N'event', N'chocolate-dipping-bar'),
            (N'Pick & Mix Party Favors', N'Party Favors', N'Pick a candy assortment for your guests. Each favor comes in its own bag with a ribbon and a custom label.', 95, N'guest', N'pick-mix-party-favors'),
            (N'Office Candy Drop', N'Corporate Events', N'Ready-to-share candy trays delivered for team celebrations, office parties, and client meetings.', 1500, N'tray', N'office-candy-drop')
        ) seed ([Name], Category, [Description], Price, Unit, ImageKey)
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.Items item WITH (UPDLOCK, HOLDLOCK) WHERE item.[Name] = seed.[Name]
        );

        EXEC sys.sp_addextendedproperty @name = N'EventServicesSeeded', @value = 1,
            @level0type = N'SCHEMA', @level0name = N'dbo', @level1type = N'TABLE', @level1name = N'Items';
    END

    COMMIT TRANSACTION;
END
GO
