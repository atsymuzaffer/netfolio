using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public ProfileController(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        return View(profile);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        SiteProfile model,
        IFormFile? profileImage,
        IFormFile? cvFile,
        IFormFile? cvFileEn,
        IFormFile? faviconFile,
        IFormFile? logoFile,
        CancellationToken ct)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        if (profile == null) { TempData["Error"] = "Profil bulunamadı."; return RedirectToAction(nameof(Index)); }

        profile.FullName = model.FullName;
        profile.Title = model.Title;
        profile.TitleEn = model.TitleEn;
        profile.RolesTr = model.RolesTr;
        profile.RolesEn = model.RolesEn;
        profile.ShortBio = model.ShortBio;
        profile.ShortBioEn = model.ShortBioEn;
        profile.AboutText = model.AboutText;
        profile.AboutTextEn = model.AboutTextEn;
        profile.Email = model.Email;
        profile.GitHubUrl = model.GitHubUrl;
        profile.LinkedInUrl = model.LinkedInUrl;
        profile.WebsiteUrl = model.WebsiteUrl;
        profile.Location = model.Location;
        profile.LocationEn = model.LocationEn;
        profile.SpecializationLabel = model.SpecializationLabel;
        profile.SpecializationLabelEn = model.SpecializationLabelEn;
        profile.Specialization = model.Specialization;
        profile.SpecializationEn = model.SpecializationEn;
        profile.FocusAreaLabel = model.FocusAreaLabel;
        profile.FocusAreaLabelEn = model.FocusAreaLabelEn;
        profile.FocusArea = model.FocusArea;
        profile.FocusAreaEn = model.FocusAreaEn;
        profile.PrimaryTechsLabel = model.PrimaryTechsLabel;
        profile.PrimaryTechsLabelEn = model.PrimaryTechsLabelEn;
        profile.PrimaryTechs = model.PrimaryTechs;
        profile.PrimaryTechsEn = model.PrimaryTechsEn;
        profile.DatabaseSkillsLabel = model.DatabaseSkillsLabel;
        profile.DatabaseSkillsLabelEn = model.DatabaseSkillsLabelEn;
        profile.DatabaseSkills = model.DatabaseSkills;
        profile.DatabaseSkillsEn = model.DatabaseSkillsEn;
        profile.BusinessProcessesLabel = model.BusinessProcessesLabel;
        profile.BusinessProcessesLabelEn = model.BusinessProcessesLabelEn;
        profile.BusinessProcesses = model.BusinessProcesses;
        profile.BusinessProcessesEn = model.BusinessProcessesEn;
        profile.IsAvailableForWork = model.IsAvailableForWork;
        profile.HeroBadgeText = model.HeroBadgeText;
        profile.HeroBadgeTextEn = model.HeroBadgeTextEn;
        profile.MetaDescription = model.MetaDescription;
        profile.MetaDescriptionEn = model.MetaDescriptionEn;
        profile.UpdatedAt = DateTime.UtcNow;

        if (profileImage != null && profileImage.Length > 0)
        {
            if (_files.ValidateImageFile(profileImage, out var imgError))
                profile.ProfileImagePath = await _files.SaveImageAsync(profileImage, "profiles", ct);
            else { TempData["Error"] = imgError; return View(profile); }
        }

        if (cvFile != null && cvFile.Length > 0)
        {
            if (_files.ValidatePdfFile(cvFile, out var pdfError))
                profile.CvFilePath = await _files.SaveFileAsync(cvFile, "cv", [".pdf"], ct);
            else { TempData["Error"] = pdfError; return View(profile); }
        }

        if (cvFileEn != null && cvFileEn.Length > 0)
        {
            if (_files.ValidatePdfFile(cvFileEn, out var pdfError))
                profile.CvFilePathEn = await _files.SaveFileAsync(cvFileEn, "cv", [".pdf"], ct);
            else { TempData["Error"] = pdfError; return View(profile); }
        }

        if (faviconFile != null && faviconFile.Length > 0)
        {
            if (_files.ValidateFaviconFile(faviconFile, out var favError))
                profile.FaviconPath = await _files.SaveFileAsync(faviconFile, "branding", [".ico", ".png", ".svg", ".webp"], ct);
            else { TempData["Error"] = favError; return View(profile); }
        }

        if (logoFile != null && logoFile.Length > 0)
        {
            if (_files.ValidateLogoFile(logoFile, out var logoError))
                profile.LogoPath = await _files.SaveFileAsync(logoFile, "branding", [".png", ".svg", ".jpg", ".jpeg", ".webp"], ct);
            else { TempData["Error"] = logoError; return View(profile); }
        }

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Profil ve CV bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCv(string lang = "tr", CancellationToken ct = default)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        if (profile != null)
        {
            if (lang == "en") profile.CvFilePathEn = null;
            else profile.CvFilePath = null;
            profile.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            TempData["Success"] = $"CV ({lang.ToUpperInvariant()}) bağlantısı kaldırıldı.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLogo(CancellationToken ct)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        if (profile != null)
        {
            profile.LogoPath = null;
            profile.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            TempData["Success"] = "Özel logo kaldırıldı, varsayılan MA monogram kullanılıyor.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFavicon(CancellationToken ct)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        if (profile != null)
        {
            profile.FaviconPath = null;
            profile.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            TempData["Success"] = "Özel favicon kaldırıldı, varsayılan MA monogram kullanılıyor.";
        }
        return RedirectToAction(nameof(Index));
    }
}
