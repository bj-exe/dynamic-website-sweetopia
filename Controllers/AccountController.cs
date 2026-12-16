using DynamicWebsite.Data;
using DynamicWebsite.Models;
using DynamicWebsite.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;

    public AccountController(AppDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        string email = model.Email.Trim().ToLower();
        var user = _db.CallOne<LoginRow>("usp_Users_GetLoginByEmail", new { Email = email });

        if (user == null)
        {
            AddLog(null, email, LogEvents.FailedSignIn);
            ModelState.AddModelError("", "No account was found for that email. Please sign up first.");
            ViewBag.ShowSignUp = true;
            return View(model);
        }

        if (!PasswordService.Verify(model.Password, user.PasswordHash))
        {
            AddLog(user.Id, email, LogEvents.FailedSignIn);
            ModelState.AddModelError("", "Incorrect password.");
            return View(model);
        }

        if (user.Status != UserStatus.Active)
        {
            ModelState.AddModelError("", "Your account is inactive. Please contact the administrator.");
            return View(model);
        }

        _db.Run("usp_Users_RecordSignIn", new { user.Id });
        AddLog(user.Id, email, LogEvents.SignIn);

        HttpContext.Session.Clear();
        await AuthHelper.SignInUserAsync(HttpContext, user.Id, user.FullName, user.Email, user.Role);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        if (user.Role == Roles.Admin)
            return Redirect("/Admin");

        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    public IActionResult Register(RegisterViewModel model)
    {
        string email = (model.Email ?? "").Trim().ToLower();

        if (ModelState.IsValid && _db.CallNumber("usp_Users_EmailExists", new { Email = email }) > 0)
            ModelState.AddModelError(nameof(model.Email), "That email is already registered. Please sign in instead.");

        if (!ModelState.IsValid) return View(model);

        var created = _db.CallOne<NewIdRow>("usp_Users_Create", new
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Email = email,
            PasswordHash = PasswordService.Hash(model.Password),
            Phone = PhoneHelper.Normalize(model.Phone),
            Street = model.Street.Trim(),
            City = model.City.Trim(),
            Province = model.Province.Trim(),
            PostalCode = model.PostalCode.Trim()
        });

        AddLog(created!.Id, email, LogEvents.SignUp);

        TempData["Success"] = "Your account was created. Please sign in.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    private void AddLog(int? userId, string email, string eventType)
    {
        _db.Run("usp_ActivityLog_Add", new { Email = email, EventType = eventType, UserId = userId });
    }
}
