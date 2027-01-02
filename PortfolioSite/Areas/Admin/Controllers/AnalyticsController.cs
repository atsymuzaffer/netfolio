using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AnalyticsController : Controller
{
    private readonly IAnalyticsService _analytics;
    private readonly ApplicationDbContext _db;

    public AnalyticsController(IAnalyticsService analytics, ApplicationDbContext db)
    {
        _analytics = analytics;
        _db = db;
    }

    public async Task<IActionResult> Index(string range = "30d", DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        DateTime startUtc;
        DateTime endUtc = now;

        if (range == "custom" && from.HasValue && to.HasValue)
        {
            startUtc = DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc);
            endUtc = DateTime.SpecifyKind(to.Value.Date.AddDays(1).AddSeconds(-1), DateTimeKind.Utc);
        }
        else
        {
            startUtc = range switch
            {
                "today" => now.Date,
                "7d" => now.Date.AddDays(-6),
                "90d" => now.Date.AddDays(-89),
                _ => now.Date.AddDays(-29)
            };
        }

        var summary = await _analytics.GetSummaryAsync(startUtc, endUtc, ct);
        var settings = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);

        ViewBag.Range = range;
        ViewBag.FromInput = startUtc.ToString("yyyy-MM-dd");
        ViewBag.ToInput = endUtc.ToString("yyyy-MM-dd");
        ViewBag.Settings = settings;

        return View(summary);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Purge(CancellationToken ct)
    {
        var settings = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var days = settings?.AnalyticsRetentionDays ?? 180;
        var deleted = await _analytics.PurgeOldDataAsync(days, ct);
        TempData["Success"] = $"{days} günden eski {deleted} analitik kaydı temizlendi.";
        return RedirectToAction(nameof(Index));
    }
}
