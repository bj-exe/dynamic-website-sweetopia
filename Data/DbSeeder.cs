using DynamicWebsite.Models;
using DynamicWebsite.Services;

namespace DynamicWebsite.Data;

public static class DbSeeder
{
    public const string AdminEmail = "admin@sweetopia.ph";
    public const string AdminPassword = "Admin@123";
    public const string SampleCustomerPassword = "Customer@123";

    public static void Seed(AppDbContext db, IConfiguration configuration, bool development)
    {
        var have = db.CallOne<SetupCountsRow>("usp_Setup_Counts") ?? new SetupCountsRow();

        if (have.Admins == 0)
        {
            string? email = configuration["Seed:AdminEmail"]?.Trim().ToLowerInvariant();
            string? password = configuration["Seed:AdminPassword"];
            if (development)
            {
                email ??= AdminEmail;
                password ??= AdminPassword;
            }
            else if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || password.Length < 12)
            {
                throw new InvalidOperationException("Set Seed__AdminEmail and Seed__AdminPassword (at least 12 characters) to create the first administrator.");
            }

            db.Run("usp_Users_Create", new
            {
                FirstName = "Mia",
                LastName = "Santos",
                Email = email,
                PasswordHash = PasswordService.Hash(password!),
                Phone = "09175550192",
                Street = "142 Maginhawa Street",
                City = "Quezon City",
                Province = "Metro Manila",
                PostalCode = "1101",
                Role = Roles.Admin
            });
        }

        if (have.Profiles == 0)
        {
            db.Run("usp_BusinessProfile_SaveAbout", new
            {
                BusinessName = "Sweetopia",
                About = "We're a small crew of makers, dreamers, and serious taste-testers based in Quezon City. Every batch is made by hand with good ingredients, bright ideas, and the belief that a little sweetness can turn an ordinary day into something worth remembering.\n" +
                        "From the first swirl of a lollipop to the last ribbon on a gift box, we put care into every little detail. Because the best candy doesn't just taste good: it makes you feel good, too.",
                Tagline = "Small-batch sweets and candy-filled celebrations, handmade with joy in Quezon City.",
                HeroBadge = "Small batch, big happiness",
                HeroTitle = "Life is sweeter with a little",
                HeroAccent = "magic.",
                HeroText = "Handmade sweets, made to make your everyday feel like a celebration. Find your new favorite little joy.",
                AboutTitle = "A little love, a lot of sugar.",
                AboutIntro = "Sweetopia started with a simple idea: make the kind of candy that makes people feel something. A little nostalgia. A little surprise. A whole lot of joy.",
                AboutHeading = "Sweetness is our love language.",
                MissionTitle = "Make joy a little more shareable.",
                Mission = "We create handmade sweets and thoughtful experiences that bring people together, one happy bite at a time.",
                VisionTitle = "A sweeter world, one treat at a time.",
                Vision = "We dream of a world where small moments of delight are part of every day, and every celebration feels a little more magical.",
                Quote = "The kind of candy that makes you close your eyes and say oh wow.",
                QuoteCaption = "Our very official taste testers"
            });
            db.Run("usp_BusinessProfile_SaveContact", new
            {
                Address = "142 Maginhawa Street, Quezon City, Philippines",
                Phone = "+63 917 555 0192",
                Email = "hello@sweetopia.ph",
                ContactTitle = "Let's make something sweet.",
                ContactIntro = "Have a question, an idea, or just want to say hi? We're all ears.",
                OpeningHours = "Tue to Sun, 10am to 7pm\nMonday, we make more candy"
            });
        }

        if (have.Owners == 0)
        {
            AddOwner(db, "Mia Santos", "Founder and head candy maker", 1, "mia@sweetopia.ph", "Mia started Sweetopia with one tiny kitchen and a big love for handmade sweets.");
            AddOwner(db, "Leo Cruz", "Co-founder and events lead", 2, "leo@sweetopia.ph", "Leo turns every celebration into a colorful, can't-stop-smiling kind of day.");
            AddOwner(db, "Ivy Reyes", "Creative director", 3, "ivy@sweetopia.ph", "Ivy dreams up the details that make every box feel like it was made just for you.");
        }

        if (have.Items == 0)
        {
            AddItem(db, "Rainbow Lollipops", ItemTypes.Product, "Lollipops", 85, "each", "lollipop", "A swirl of fruity joy, hand-spun in bright colors.");
            AddItem(db, "Chocolate Truffles", ItemTypes.Product, "Chocolate", 220, "each", "chocolate", "Velvety dark chocolate, rolled in cocoa dust.");
            AddItem(db, "Gummy Bears Jar", ItemTypes.Product, "Gummies", 180, "each", "gummy-bear", "A little jar packed with chewy, fruity favorites.");
            AddItem(db, "Cotton Candy", ItemTypes.Product, "Classics", 120, "each", "cotton-candy", "Cloud-soft spun sugar in a dreamy pink hue.");
            AddItem(db, "Custom Candy Gift Boxes", ItemTypes.Service, "Gifting", 650, "box", "gift", "A personalized box of sweet things for every occasion.");
            AddItem(db, "Wedding Candy Buffet", ItemTypes.Service, "Events", 4800, "event", "wedding", "A picture-perfect candy bar, styled for your big day.");
            AddItem(db, "Candy Making Workshop", ItemTypes.Service, "Experiences", 950, "person", "workshop", "Get hands-on and make a batch of your own.");
            AddItem(db, "Cotton Candy Machine", ItemTypes.Equipment, "Equipment", 0, null, "cotton-candy-machine", "Professional tabletop spinner for your next party.");
            AddItem(db, "Chocolate Tempering Machine", ItemTypes.Equipment, "Equipment", 0, null, "tempering-machine", "Smooth, glossy chocolate starts right here.");
        }

        db.Run("usp_SeedSweetCatalog");

        if (development && have.Customers == 0)
            SeedSampleActivity(db);
    }

    private static void AddOwner(AppDbContext db, string name, string position, int order, string email, string bio)
    {
        db.Run("usp_Owners_Save", new { Id = 0, FullName = name, Position = position, DisplayOrder = order, IsActive = true, Bio = bio, Email = email });
    }

    private static void AddItem(AppDbContext db, string name, string type, string category, decimal price, string? unit, string imageKey, string description)
    {
        db.Run("usp_Items_Save", new { Id = 0, Name = name, Type = type, Price = price, ImageKey = imageKey, IsActive = true, Category = category, Description = description, Unit = unit });
    }

    private static void SeedSampleActivity(AppDbContext db)
    {
        DateTime now = DateTime.Now;
        string hash = PasswordService.Hash(SampleCustomerPassword);

        int NewCustomer(string first, string last, string email, string phone, string street, string city, string postal, int daysAgo, string status)
        {
            var created = db.CallOne<NewIdRow>("usp_Users_Create", new
            {
                FirstName = first, LastName = last, Email = email, PasswordHash = hash, Phone = phone,
                Street = street, City = city, Province = "Metro Manila", PostalCode = postal,
                Status = status, CreatedAt = now.AddDays(-daysAgo)
            });
            db.Run("usp_ActivityLog_Add", new { Email = email, EventType = LogEvents.SignUp, UserId = created!.Id, CreatedAt = now.AddDays(-daysAgo) });
            return created.Id;
        }

        int ana = NewCustomer("Ana", "Reyes", "ana.reyes@email.com", "09171002000", "25 Katipunan Avenue", "Quezon City", "1108", 6, UserStatus.Active);
        int paolo = NewCustomer("Paolo", "Lim", "paolo.lim@email.com", "09183004000", "88 Ayala Avenue", "Makati City", "1226", 4, UserStatus.Active);
        int jv = NewCustomer("Jun", "Villanueva", "jv@email.com", "09195005000", "12 Shaw Boulevard", "Pasig City", "1603", 2, UserStatus.Inactive);

        db.Run("usp_ActivityLog_Add", new { Email = "ghost@email.com", EventType = LogEvents.FailedSignIn, CreatedAt = now.AddDays(-3) });
        db.Run("usp_ActivityLog_Add", new { Email = "ana.reyes@email.com", EventType = LogEvents.FailedSignIn, UserId = ana, CreatedAt = now.AddDays(-1) });

        var signIns = new (int user, string email, int daysAgo)[]
        {
            (ana, "ana.reyes@email.com", 6), (ana, "ana.reyes@email.com", 5), (ana, "ana.reyes@email.com", 3),
            (ana, "ana.reyes@email.com", 3), (ana, "ana.reyes@email.com", 1), (ana, "ana.reyes@email.com", 0),
            (paolo, "paolo.lim@email.com", 4), (paolo, "paolo.lim@email.com", 4), (paolo, "paolo.lim@email.com", 2),
            (paolo, "paolo.lim@email.com", 1), (paolo, "paolo.lim@email.com", 0),
            (jv, "jv@email.com", 2), (jv, "jv@email.com", 1)
        };
        foreach (var (user, email, daysAgo) in signIns)
            db.Run("usp_ActivityLog_Add", new { Email = email, EventType = LogEvents.SignIn, UserId = user, CreatedAt = now.AddDays(-daysAgo).AddMinutes(-daysAgo * 7) });

        var items = db.Call<Item>("usp_Items_ListPublic");
        void Buy(int user, string itemName, int quantity, int daysAgo)
        {
            int itemId = items.First(i => i.Name == itemName).Id;
            db.Run("usp_Purchases_Add", new { UserId = user, ItemId = itemId, Quantity = quantity, PurchasedAt = now.AddDays(-daysAgo).AddHours(-2) });
        }
        Buy(ana, "Gummy Bears Jar", 3, 5);
        Buy(ana, "Rainbow Lollipops", 2, 3);
        Buy(paolo, "Cotton Candy", 2, 4);
        Buy(paolo, "Custom Candy Gift Boxes", 1, 2);
        Buy(jv, "Chocolate Truffles", 1, 1);
    }
}
