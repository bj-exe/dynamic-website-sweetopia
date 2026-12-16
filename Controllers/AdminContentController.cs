using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Content")]
public class AdminContentController : Controller
{
    private readonly AppDbContext _db;

    public AdminContentController(AppDbContext db)
    {
        _db = db;
    }

    private BusinessProfile Profile() => _db.CallOne<BusinessProfile>("usp_BusinessProfile_Get") ?? new BusinessProfile();

    [HttpGet("")]
    public IActionResult Index()
    {
        return View(Profile());
    }

    [HttpGet("about")]
    public IActionResult EditAbout()
    {
        var p = Profile();
        return View(new AboutContentViewModel
        {
            BusinessName = p.BusinessName, Tagline = p.Tagline,
            HeroBadge = p.HeroBadge, HeroTitle = p.HeroTitle ?? "", HeroAccent = p.HeroAccent, HeroText = p.HeroText,
            AboutTitle = p.AboutTitle, AboutIntro = p.AboutIntro, AboutHeading = p.AboutHeading, About = p.About,
            MissionTitle = p.MissionTitle, Mission = p.Mission, VisionTitle = p.VisionTitle, Vision = p.Vision,
            Quote = p.Quote, QuoteCaption = p.QuoteCaption
        });
    }

    [HttpPost("about")]
    public IActionResult EditAbout(AboutContentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        _db.Run("usp_BusinessProfile_SaveAbout", new
        {
            BusinessName = model.BusinessName.Trim(),
            About = model.About.Trim(),
            Tagline = model.Tagline?.Trim(),
            HeroBadge = model.HeroBadge?.Trim(),
            HeroTitle = model.HeroTitle.Trim(),
            HeroAccent = model.HeroAccent?.Trim(),
            HeroText = model.HeroText?.Trim(),
            AboutTitle = model.AboutTitle?.Trim(),
            AboutIntro = model.AboutIntro?.Trim(),
            AboutHeading = model.AboutHeading?.Trim(),
            MissionTitle = model.MissionTitle?.Trim(),
            Mission = model.Mission?.Trim(),
            VisionTitle = model.VisionTitle?.Trim(),
            Vision = model.Vision?.Trim(),
            Quote = model.Quote?.Trim(),
            QuoteCaption = model.QuoteCaption?.Trim()
        });

        TempData["Success"] = "The business details were saved. They are now live on the Home and About pages.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("contact")]
    public IActionResult EditContact()
    {
        var p = Profile();
        return View(new ContactContentViewModel
        {
            ContactTitle = p.ContactTitle, ContactIntro = p.ContactIntro,
            Address = p.Address ?? "", Phone = p.Phone ?? "", Email = p.Email ?? "", OpeningHours = p.OpeningHours
        });
    }

    [HttpPost("contact")]
    public IActionResult EditContact(ContactContentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        _db.Run("usp_BusinessProfile_SaveContact", new
        {
            Address = model.Address.Trim(),
            Phone = model.Phone.Trim(),
            Email = model.Email.Trim(),
            ContactTitle = model.ContactTitle?.Trim(),
            ContactIntro = model.ContactIntro?.Trim(),
            OpeningHours = model.OpeningHours?.Trim()
        });

        TempData["Success"] = "The contact information was saved. It is now live on the Contact page and footer.";
        return RedirectToAction(nameof(Index));
    }
}
