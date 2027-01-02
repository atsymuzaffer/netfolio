using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public SettingsController(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var settings = await _db.SiteSettings.FirstOrDefaultAsync(ct);
        if (settings == null)
        {
            settings = new SiteSetting();
            _db.SiteSettings.Add(settings);
            await _db.SaveChangesAsync(ct);
        }
        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SiteSetting model, IFormFile? ogImage, CancellationToken ct)
    {
        var settings = await _db.SiteSettings.FirstOrDefaultAsync(ct);
        if (settings == null)
        {
            settings = new SiteSetting();
            _db.SiteSettings.Add(settings);
        }

        settings.SiteName = model.SiteName;
        settings.TitleSuffixTr = model.TitleSuffixTr;
        settings.TitleSuffixEn = model.TitleSuffixEn;
        settings.DefaultMetaDescriptionTr = model.DefaultMetaDescriptionTr;
        settings.DefaultMetaDescriptionEn = model.DefaultMetaDescriptionEn;
        settings.CanonicalBaseUrl = string.IsNullOrWhiteSpace(model.CanonicalBaseUrl) ? "https://muzafferatasoy.com" : model.CanonicalBaseUrl.Trim().TrimEnd('/');
        settings.FooterNoteTr = model.FooterNoteTr;
        settings.FooterNoteEn = model.FooterNoteEn;
        settings.RobotsExtraRules = model.RobotsExtraRules;
        settings.AnalyticsEnabled = model.AnalyticsEnabled;
        settings.AnalyticsRetentionDays = Math.Clamp(model.AnalyticsRetentionDays, 7, 1095);
        settings.RequireAnalyticsConsent = model.RequireAnalyticsConsent;
        settings.ContactRateLimitEnabled = model.ContactRateLimitEnabled;
        settings.UpdatedAt = DateTime.UtcNow;

        if (ogImage != null && ogImage.Length > 0)
        {
            if (_files.ValidateImageFile(ogImage, out var err))
            {
                var saved = await _files.SaveImageAsync(ogImage, "branding", ct);
                if (!string.IsNullOrEmpty(saved))
                    settings.OgImagePath = saved;
            }
            else
            {
                TempData["Error"] = err;
                return View(settings);
            }
        }

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "SEO ve site ayarları güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
