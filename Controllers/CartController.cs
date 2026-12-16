using DynamicWebsite.Data;
using DynamicWebsite.Models;
using DynamicWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

public class CartController : Controller
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.IsInRole(Roles.Admin)) return RedirectToAction("Index", "Home");

        var cart = CartStore.Get(HttpContext.Session);
        var model = new CartViewModel();
        foreach (var line in cart)
        {
            var item = _db.CallOne<Item>("usp_Items_GetAvailable", new { Id = line.Key });
            if (item != null)
                model.Lines.Add(new CartLineView { Item = item, Quantity = line.Value });
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int itemId, int quantity, string? returnUrl)
    {
        if (User.IsInRole(Roles.Admin)) return Forbid();
        bool ajax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";
        if (quantity < 1) quantity = 1;

        var item = _db.CallOne<Item>("usp_Items_GetAvailable", new { Id = itemId });
        if (item == null)
        {
            const string message = "That item is not available.";
            if (ajax) return NotFound(new { message });
            TempData["Error"] = message;
            return RedirectToAction("Offerings", "Home");
        }

        var cart = CartStore.Get(HttpContext.Session);
        int current = cart.GetValueOrDefault(itemId);
        if (current >= 99)
        {
            string message = $"Your cart already has the maximum quantity of {item.Name}.";
            if (ajax) return Conflict(new { message, count = cart.Values.Sum() });
            TempData["Error"] = message;
        }
        else
        {
            cart[itemId] = current + Math.Min(quantity, 99 - current);
            CartStore.Save(HttpContext.Session, cart);
            string message = $"{item.Name} was added to your cart.";
            if (ajax)
            {
                await HttpContext.Session.CommitAsync();
                return Ok(new { message, count = cart.Values.Sum() });
            }
            TempData["Success"] = message;
        }
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Offerings", "Home");
    }

    [HttpPost]
    public IActionResult Update(int itemId, int quantity)
    {
        var cart = CartStore.Get(HttpContext.Session);
        if (cart.ContainsKey(itemId))
        {
            if (quantity < 1 || quantity > 99)
                TempData["Error"] = "Quantity must be between 1 and 99.";
            else
                cart[itemId] = quantity;
            CartStore.Save(HttpContext.Session, cart);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int itemId)
    {
        var cart = CartStore.Get(HttpContext.Session);
        cart.Remove(itemId);
        CartStore.Save(HttpContext.Session, cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Checkout()
    {
        if (User.IsInRole(Roles.Admin)) return Forbid();

        var cart = CartStore.Get(HttpContext.Session);
        int userId = User.GetUserId();
        int count = 0;

        foreach (var line in cart)
        {
            int added = _db.CallNumber("usp_Purchases_Add", new { UserId = userId, ItemId = line.Key, Quantity = line.Value });
            if (added > 0) count += line.Value;
        }

        if (count == 0)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        CartStore.Clear(HttpContext.Session);

        TempData["Success"] = $"Thank you! Your order of {count} item{(count == 1 ? "" : "s")} was recorded.";
        return RedirectToAction("Mine", "Purchases");
    }
}
