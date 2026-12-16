using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Owners")]
public class AdminOwnersController : Controller
{
    private const int PageSize = 8;
    private readonly AppDbContext _db;

    public AdminOwnersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public IActionResult Index(string? q, string? status, int page = 1)
    {
        string? term = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        if (status != "Shown" && status != "Hidden") status = null;

        var paging = new PageInfo { PageSize = PageSize, Total = _db.CallNumber("usp_Owners_Count", new { Q = term, Status = status }) };
        paging.Page = Math.Min(Math.Max(1, page), paging.TotalPages);

        var list = _db.Call<Owner>("usp_Owners_List", new { Q = term, Status = status, Offset = (paging.Page - 1) * PageSize, Take = PageSize });
        paging.Showing = list.Count;

        return View(new OwnerListViewModel { Owners = list, Paging = paging, Q = q, Status = status });
    }

    [HttpGet("{id:int}")]
    public IActionResult Details(int id)
    {
        var owner = _db.CallOne<Owner>("usp_Owners_Get", new { Id = id });
        if (owner == null) return NotFound();
        return View(owner);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View("Edit", new Owner { DisplayOrder = _db.CallNumber("usp_Owners_NextOrder") });
    }

    [HttpGet("{id:int}/edit")]
    public IActionResult Edit(int id)
    {
        var owner = _db.CallOne<Owner>("usp_Owners_Get", new { Id = id });
        if (owner == null) return NotFound();
        return View(owner);
    }

    [HttpPost("save")]
    public IActionResult Save(Owner model)
    {
        if (!ModelState.IsValid) return View("Edit", model);

        if (model.Id != 0 && _db.CallOne<Owner>("usp_Owners_Get", new { model.Id }) == null) return NotFound();

        _db.Run("usp_Owners_Save", new
        {
            model.Id,
            FullName = model.FullName.Trim(),
            Position = model.Position.Trim(),
            model.DisplayOrder,
            model.IsActive,
            Bio = model.Bio?.Trim(),
            Email = model.Email?.Trim()
        });

        TempData["Success"] = $"{model.FullName.Trim()} was saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/delete")]
    public IActionResult Delete(int id)
    {
        var owner = _db.CallOne<Owner>("usp_Owners_Get", new { Id = id });
        if (owner == null) return NotFound();

        _db.Run("usp_Owners_Delete", new { Id = id });

        TempData["Success"] = $"{owner.FullName} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
