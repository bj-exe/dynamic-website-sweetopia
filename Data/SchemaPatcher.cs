using DynamicWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace DynamicWebsite.Data;

public static class SchemaPatcher
{
    public static void Patch(AppDbContext db)
    {
        db.Database.ExecuteSqlRaw("EXEC dbo.usp_PatchBusinessProfile");
        db.Database.ExecuteSqlRaw("EXEC dbo.usp_PatchIntegrity");

        FillBusinessProfileDefaults(db);
        FixSeededPictureKeys(db);
        db.SaveChanges();
    }

    private static void FillBusinessProfileDefaults(AppDbContext db)
    {
        var p = db.BusinessProfiles.FirstOrDefault();
        if (p == null) return;

        p.HeroBadge ??= "Small batch, big happiness";
        p.HeroTitle ??= "Life is sweeter with a little";
        p.HeroAccent ??= "magic.";
        p.HeroText ??= "Handmade sweets, made to make your everyday feel like a celebration. Find your new favorite little joy.";
        p.AboutTitle ??= "A little love, a lot of sugar.";
        p.AboutIntro ??= "Sweetopia started with a simple idea: make the kind of candy that makes people feel something. A little nostalgia. A little surprise. A whole lot of joy.";
        p.AboutHeading ??= "Sweetness is our love language.";
        p.MissionTitle ??= "Make joy a little more shareable.";
        p.VisionTitle ??= "A sweeter world, one treat at a time.";
        p.Quote ??= "The kind of candy that makes you close your eyes and say oh wow.";
        p.QuoteCaption ??= "Our very official taste testers";
        p.ContactTitle ??= "Let's make something sweet.";
        p.ContactIntro ??= "Have a question, an idea, or just want to say hi? We're all ears.";
    }

    private static void FixSeededPictureKeys(AppDbContext db)
    {
        void Move(string itemName, string from, string to)
        {
            var item = db.Items.FirstOrDefault(i => i.Name == itemName && i.ImageKey == from);
            if (item != null) item.ImageKey = to;
        }

        Move("Candy Making Workshop", "cupcake", "workshop");
        Move("Cotton Candy Machine", "cotton-candy", "cotton-candy-machine");
        Move("Chocolate Tempering Machine", "chocolate", "tempering-machine");
    }
}
