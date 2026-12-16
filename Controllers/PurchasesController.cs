using DynamicWebsite.Data;
using DynamicWebsite.Models;
using DynamicWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

public class PurchasesController : Controller
{
    private readonly AppDbContext _db;

    public PurchasesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Mine()
    {
        return View(_db.Call<Purchase>("usp_Purchases_ListByUser", new { UserId = User.GetUserId() }));
    }
}
