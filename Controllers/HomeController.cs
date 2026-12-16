using System.Diagnostics;
using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    private BusinessProfile GetProfile() => _db.CallOne<BusinessProfile>("usp_BusinessProfile_Get") ?? new BusinessProfile();

    public IActionResult Index()
    {
        ViewBag.Latest = _db.Call<Item>("usp_Items_Latest", new { Take = 4 }).OrderBy(i => i.Id).ToList();
        ViewBag.CustomerCount = _db.CallNumber("usp_Users_CountActive");
        return View(GetProfile());
    }

    public IActionResult About() => View(GetProfile());

    public IActionResult Contact() => View(GetProfile());

    public IActionResult Owners()
    {
        return View(_db.Call<Owner>("usp_Owners_ListPublic"));
    }

    public IActionResult Offerings(string? type, string? q, string? category)
    {
        if (type != ItemTypes.Service && type != ItemTypes.Product && type != ItemTypes.Equipment)
            type = null;

        var items = _db.Call<Item>("usp_Items_ListPublic", new { Type = type });
        var categories = items.Select(item => item.Category?.Trim())
            .OfType<string>()
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToList();

        q = q?.Trim();
        category = categories.FirstOrDefault(value =>
            string.Equals(value, category?.Trim(), StringComparison.OrdinalIgnoreCase));

        var terms = (q ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var results = items.Where(item =>
            (category == null || string.Equals(item.Category?.Trim(), category, StringComparison.OrdinalIgnoreCase)) &&
            terms.All(term => item.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.Category?.Contains(term, StringComparison.OrdinalIgnoreCase) == true ||
                item.Description?.Contains(term, StringComparison.OrdinalIgnoreCase) == true))
            .ToList();

        return View(new OfferingsViewModel(results, categories, type, q, category));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
