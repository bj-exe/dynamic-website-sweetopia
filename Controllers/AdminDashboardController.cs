using DynamicWebsite.Data;
using DynamicWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicWebsite.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("Admin")]
public class AdminDashboardController : Controller
{
    private const int MaxDays = 366;
    private readonly AppDbContext _db;

    public AdminDashboardController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("")]
    public IActionResult Index(string? preset, DateTime? from, DateTime? to)
    {
        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);

        DateTime start, end = today;
        if (preset == "all")
        {
            var first = _db.CallOne<FirstActivityRow>("usp_Dashboard_FirstActivity");
            start = new[] { first?.FirstLog?.Date ?? today, first?.FirstSale?.Date ?? today }.Min();
        }
        else if (preset == "30") start = today.AddDays(-29);
        else if (preset == "90") start = today.AddDays(-89);
        else if (preset == "custom" || from.HasValue || to.HasValue)
        {
            preset = "custom";
            start = (from ?? today.AddDays(-6)).Date;
            end = (to ?? today).Date;
            if (end < start) (start, end) = (end, start);
        }
        else { preset = "7"; start = today.AddDays(-6); }

        if (preset is not ("custom" or "all" or "30" or "90")) preset = "7";
        if ((end - start).Days + 1 > MaxDays) start = end.AddDays(-(MaxDays - 1));

        var range = new { From = start, ToExclusive = end.AddDays(1) };

        var userCounts = _db.Call<CountRow>("usp_Dashboard_UserCounts");
        var itemCounts = _db.Call<CountRow>("usp_Dashboard_ItemCounts");
        var eventCounts = _db.Call<CountRow>("usp_Dashboard_EventCounts", range);
        var todayCounts = _db.Call<CountRow>("usp_Dashboard_EventCounts", new { From = today, ToExclusive = tomorrow });
        var totals = _db.CallOne<SalesTotalsRow>("usp_Dashboard_SalesTotals", range) ?? new SalesTotalsRow();

        int In(List<CountRow> rows, string name) => rows.FirstOrDefault(c => c.Name == name)?.Number ?? 0;

        var model = new StatsViewModel
        {
            From = start,
            To = end,
            Preset = preset,
            RangeLabel = start == end ? start.ToString("d MMM yyyy") : $"{start:d MMM yyyy} to {end:d MMM yyyy}",

            ActiveUsers = In(userCounts, UserStatus.Active),
            InactiveUsers = In(userCounts, UserStatus.Inactive),

            TotalSignUps = In(eventCounts, LogEvents.SignUp),
            TotalSignIns = In(eventCounts, LogEvents.SignIn),
            FailedSignIns = In(eventCounts, LogEvents.FailedSignIn),
            SignInsToday = In(todayCounts, LogEvents.SignIn),
            SignUpsToday = In(todayCounts, LogEvents.SignUp),

            ProductCount = In(itemCounts, ItemTypes.Product),
            ServiceCount = In(itemCounts, ItemTypes.Service),
            EquipmentCount = In(itemCounts, ItemTypes.Equipment),
            HiddenCount = In(itemCounts, "Hidden"),

            PurchaseEntries = totals.Entries,
            UnitsSold = totals.Units,
            Revenue = totals.Revenue
        };
        model.TotalUsers = model.ActiveUsers + model.InactiveUsers;

        var dailyEvents = _db.Call<DayEventRow>("usp_Dashboard_DailyEvents", range);
        var saleLines = _db.Call<SaleLineRow>("usp_Dashboard_SaleLines", range);

        for (DateTime day = start; day <= end; day = day.AddDays(1))
        {
            DateTime d = day;
            int EventsOn(string type) => dailyEvents.Where(e => e.Day.Date == d && e.EventType == type).Sum(e => e.Number);
            var lines = saleLines.Where(p => p.PurchasedAt.Date == d).ToList();

            model.Days.Add(new DayPoint
            {
                Date = d.ToString("yyyy-MM-dd"),
                Label = d.ToString("ddd d MMM"),
                SignUps = EventsOn(LogEvents.SignUp),
                SignIns = EventsOn(LogEvents.SignIn),
                Failed = EventsOn(LogEvents.FailedSignIn),
                Amount = lines.Sum(p => p.Total),
                Units = lines.Sum(p => p.Quantity),
                Purchases = lines.Select(p => new PurchaseDetail
                {
                    Buyer = p.Buyer,
                    Item = p.ItemName,
                    Type = p.ItemType,
                    Qty = p.Quantity,
                    Total = p.Total,
                    Time = p.PurchasedAt.ToString("h:mm tt")
                }).ToList()
            });
        }

        model.ByType = _db.Call<TypeSalesRow>("usp_Dashboard_SalesByType", range)
            .Select(t => new TypeSlice { Name = t.Name, Revenue = t.Revenue, Units = t.Units, Orders = t.Orders })
            .ToList();

        model.TopItems = _db.Call<ItemSalesRow>("usp_Dashboard_TopItems", range)
            .Select(t => new ItemSales { Name = t.ItemName, Type = t.ItemType, ImageKey = t.ImageKey, Units = t.Units, Revenue = t.Revenue })
            .ToList();

        model.RecentPurchases = _db.Call<RecentSaleRow>("usp_Dashboard_RecentPurchases", range)
            .Select(p => new PurchaseRow { When = p.PurchasedAt, Buyer = p.Buyer, ItemName = p.ItemName, ImageKey = p.ImageKey, Quantity = p.Quantity, Total = p.Total })
            .ToList();

        return View(model);
    }
}
