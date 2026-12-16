using DynamicWebsite.Data;
using DynamicWebsite.Models;
using DynamicWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

public class ProfileController : Controller
{
    private readonly AppDbContext _db;

    public ProfileController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var user = _db.CallOne<User>("usp_Users_GetById", new { Id = User.GetUserId() });
        if (user == null) return RedirectToAction("Login", "Account");

        return View(new ProfileViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = user.Phone,
            Street = user.Street,
            City = user.City,
            Province = user.Province,
            PostalCode = user.PostalCode,
            MemberSince = user.CreatedAt
        });
    }

    [HttpPost]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var user = _db.CallOne<User>("usp_Users_GetById", new { Id = User.GetUserId() });
        if (user == null) return RedirectToAction("Login", "Account");

        model.MemberSince = user.CreatedAt;
        string email = (model.Email ?? "").Trim().ToLower();

        if (ModelState.IsValid && _db.CallNumber("usp_Users_EmailExists", new { Email = email, ExceptUserId = user.Id }) > 0)
            ModelState.AddModelError(nameof(model.Email), "That email is already used by another account.");

        bool changingPassword = !string.IsNullOrEmpty(model.NewPassword);
        if (ModelState.IsValid && changingPassword)
        {
            string storedHash = _db.CallOne<TextRow>("usp_Users_GetPasswordHash", new { user.Id })?.Text ?? "";
            if (string.IsNullOrEmpty(model.CurrentPassword) || !PasswordService.Verify(model.CurrentPassword, storedHash))
                ModelState.AddModelError(nameof(model.CurrentPassword), "Enter your current password correctly to set a new one.");
        }

        if (!ModelState.IsValid) return View(model);

        string firstName = model.FirstName.Trim(), lastName = model.LastName.Trim();
        _db.Run("usp_Users_UpdateProfile", new
        {
            user.Id,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = PhoneHelper.Normalize(model.Phone),
            Street = model.Street.Trim(),
            City = model.City.Trim(),
            Province = model.Province.Trim(),
            PostalCode = model.PostalCode.Trim(),
            PasswordHash = changingPassword ? PasswordService.Hash(model.NewPassword!) : null
        });

        await AuthHelper.SignInUserAsync(HttpContext, user.Id, $"{firstName} {lastName}", email, user.Role);

        TempData["Success"] = "Your information was updated.";
        return RedirectToAction(nameof(Index));
    }
}
