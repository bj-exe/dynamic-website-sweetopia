using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Items")]
public class AdminItemsController : Controller
{
    private const int PageSize = 8;
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminItemsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    private string UploadFolder => Path.Combine(_env.WebRootPath, "uploads", "items");

    private void DeleteUpload(string? key)
    {
        if (!ItemImages.IsUpload(key)) return;
        try { System.IO.File.Delete(Path.Combine(UploadFolder, key!)); } catch { }
    }

    [HttpGet("")]
    public IActionResult Index(string? q, string? status, int page = 1)
    {
        string? term = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        if (status != "Shown" && status != "Hidden") status = null;

        var paging = new PageInfo { PageSize = PageSize, Total = _db.CallNumber("usp_Items_Count", new { Q = term, Status = status }) };
        paging.Page = Math.Min(Math.Max(1, page), paging.TotalPages);

        var list = _db.Call<Item>("usp_Items_List", new { Q = term, Status = status, Offset = (paging.Page - 1) * PageSize, Take = PageSize });
        paging.Showing = list.Count;

        return View(new ItemListViewModel { Items = list, Paging = paging, Q = q, Status = status });
    }

    [HttpGet("{id:int}")]
    public IActionResult Details(int id)
    {
        var item = _db.CallOne<Item>("usp_Items_Get", new { Id = id });
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View("Edit", new Item());
    }

    [HttpGet("{id:int}/edit")]
    public IActionResult Edit(int id)
    {
        var item = _db.CallOne<Item>("usp_Items_Get", new { Id = id });
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost("save")]
    [RequestSizeLimit(ItemImages.MaxBytes + 1024 * 1024)]
    public async Task<IActionResult> Save(Item model, IFormFile? picture, bool removePicture)
    {
        if (!ItemTypes.All.Contains(model.Type))
            ModelState.AddModelError(nameof(model.Type), "Choose Product, Service or Equipment.");

        string name = (model.Name ?? "").Trim();
        if (name.Length > 0 && _db.CallNumber("usp_Items_NameExists", new { Name = name, ExceptId = model.Id }) > 0)
            ModelState.AddModelError(nameof(model.Name), "An item with this name already exists.");

        byte[]? bytes = null;
        string? ext = null;
        if (picture != null && picture.Length > 0)
        {
            if (picture.Length > ItemImages.MaxBytes)
                ModelState.AddModelError("Picture", "The picture is too big. Please use one under 5 MB.");
            else
            {
                using var ms = new MemoryStream();
                await picture.CopyToAsync(ms);
                bytes = ms.ToArray();
                ext = ItemImages.DetectExtension(bytes);
                if (ext == null) ModelState.AddModelError("Picture", "Please upload a JPG, PNG, WEBP or GIF picture.");
            }
        }

        Item? existing = model.Id == 0 ? null : _db.CallOne<Item>("usp_Items_Get", new { model.Id });
        if (model.Id != 0 && existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            model.ImageKey = existing?.ImageKey ?? "";
            return View("Edit", model);
        }

        string oldKey = existing?.ImageKey ?? "";
        string newKey = oldKey;
        if (bytes != null && ext != null)
        {
            Directory.CreateDirectory(UploadFolder);
            newKey = Guid.NewGuid().ToString("N") + ext;
            await System.IO.File.WriteAllBytesAsync(Path.Combine(UploadFolder, newKey), bytes);
        }
        else if (removePicture || model.Id == 0)
        {
            newKey = "";
        }

        bool equipment = model.Type == ItemTypes.Equipment;
        _db.Run("usp_Items_Save", new
        {
            model.Id,
            Name = name,
            model.Type,
            Price = equipment ? 0m : model.Price,
            ImageKey = newKey,
            model.IsActive,
            Category = model.Category?.Trim(),
            Description = model.Description?.Trim(),
            Unit = equipment ? null : (string.IsNullOrWhiteSpace(model.Unit) ? "each" : model.Unit.Trim())
        });

        if (oldKey != newKey) DeleteUpload(oldKey);

        TempData["Success"] = $"{name} was saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:int}/delete")]
    public IActionResult Delete(int id)
    {
        var item = _db.CallOne<Item>("usp_Items_Get", new { Id = id });
        if (item == null) return NotFound();

        _db.Run("usp_Items_Delete", new { Id = id });
        DeleteUpload(item.ImageKey);

        TempData["Success"] = $"{item.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
