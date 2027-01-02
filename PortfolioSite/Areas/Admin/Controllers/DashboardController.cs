using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IAnalyticsService _analytics;

    public DashboardController(ApplicationDbContext db, IAnalyticsService analytics)
    {
        _db = db;
        _analytics = analytics;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var profile = await _db.SiteProfiles.AsNoTracking().FirstOrDefaultAsync(ct);
        var from = DateTime.UtcNow.Date.AddDays(-13);
        var to = DateTime.UtcNow;

        ViewBag.TotalProjects = await _db.Projects.CountAsync(ct);
        ViewBag.PublishedProjects = await _db.Projects.CountAsync(p => p.IsActive && !p.IsDraft, ct);
        ViewBag.DraftProjects = await _db.Projects.CountAsync(p => p.IsDraft || !p.IsActive, ct);
        ViewBag.UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead && !m.IsDeleted, ct);
        ViewBag.TotalCertificates = await _db.Certificates.CountAsync(ct);
        ViewBag.TotalEvents = await _db.CommunityEvents.CountAsync(ct);
        ViewBag.TotalSkills = await _db.Skills.CountAsync(ct);
        ViewBag.CvDownloadsTotal = profile?.CvDownloadCount ?? 0;

        ViewBag.Analytics14d = await _analytics.GetSummaryAsync(from, to, ct);
        ViewBag.RecentMessages = await _db.ContactMessages
            .AsNoTracking()
            .Where(m => !m.IsDeleted)
            .OrderByDescending(m => m.SentAt)
            .Take(5)
            .ToListAsync(ct);

        ViewBag.RecentProjects = await _db.Projects
            .AsNoTracking()
            .OrderBy(p => p.SortOrder)
            .Take(5)
            .ToListAsync(ct);

        return View();
    }
}
