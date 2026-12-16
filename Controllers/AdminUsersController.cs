using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Users")]
public class AdminUsersController : Controller
{
    private const int PageSize = 8;
    private readonly AppDbContext _db;

    public AdminUsersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public IActionResult Index(string? q, string? status, int page = 1)
    {
        string? term = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        if (status != UserStatus.Active && status != UserStatus.Inactive) status = null;

        var paging = new PageInfo { PageSize = PageSize, Total = _db.CallNumber("usp_Users_Count", new { Q = term, Status = status }) };
        paging.Page = Math.Min(Math.Max(1, page), paging.TotalPages);

        var list = _db.Call<User>("usp_Users_List", new { Q = term, Status = status, Offset = (paging.Page - 1) * PageSize, Take = PageSize });
        paging.Showing = list.Count;

        return View(new UserListViewModel { Users = list, Paging = paging, Q = q, Status = status });
    }

    [HttpGet("{id:int}")]
    public IActionResult Details(int id)
    {
        var user = _db.CallOne<User>("usp_Users_GetDetails", new { Id = id });
        if (user == null) return NotFound();

        var summary = _db.CallOne<UserSummaryRow>("usp_Users_Summary", new { Id = id }) ?? new UserSummaryRow();
        return View(new UserDetailsViewModel
        {
            User = user,
            PurchaseCount = summary.PurchaseCount,
            TotalSpent = summary.TotalSpent,
            SignInCount = summary.SignInCount
        });
    }

    [HttpPost("{id:int}/status")]
    public IActionResult SetStatus(int id, string status, string? returnTo)
    {
        var user = _db.CallOne<User>("usp_Users_GetDetails", new { Id = id });
        if (user == null) return NotFound();

        if (status != UserStatus.Active && status != UserStatus.Inactive)
            return BadRequest();

        _db.Run("usp_Users_SetStatus", new { Id = id, Status = status });

        TempData["Success"] = $"{user.FullName} is now {status.ToLower()}.";
        return returnTo == "details" ? RedirectToAction(nameof(Details), new { id }) : RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/remove")]
    public IActionResult Remove(int id)
    {
        var user = _db.CallOne<User>("usp_Users_GetDetails", new { Id = id });
        if (user == null) return NotFound();

        _db.Run("usp_Users_Remove", new { Id = id });

        TempData["Success"] = $"{user.FullName} was removed.";
        return RedirectToAction(nameof(Index));
    }
}
