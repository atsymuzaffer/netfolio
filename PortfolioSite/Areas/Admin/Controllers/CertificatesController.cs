using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CertificatesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;
    public CertificatesController(ApplicationDbContext db, IFileStorageService files) { _db = db; _files = files; }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _db.Certificates.OrderBy(c => c.SortOrder).ThenByDescending(c => c.IssuedDate).ToListAsync(ct));

    [HttpGet] public IActionResult Create() => View(new Certificate { IssuedDate = DateTime.Today });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Certificate model, IFormFile? image, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        if (image != null && image.Length > 0)
            model.ImagePath = await _files.SaveImageAsync(image, "certificates", ct);
        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.Certificates.Add(model);
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Sertifika eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var cert = await _db.Certificates.FindAsync([id], ct);
        if (cert == null) return NotFound();
        return View(cert);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Certificate model, IFormFile? image, CancellationToken ct)
    {
        var cert = await _db.Certificates.FindAsync([id], ct);
        if (cert == null) return NotFound();
        cert.Name = model.Name; cert.NameEn = model.NameEn;
        cert.IssuingOrganization = model.IssuingOrganization; cert.IssuingOrganizationEn = model.IssuingOrganizationEn;
        cert.IssuedDate = model.IssuedDate; cert.ExpiryDate = model.ExpiryDate;
        cert.CredentialId = model.CredentialId; cert.VerificationUrl = model.VerificationUrl;
        cert.RelatedSkills = model.RelatedSkills; cert.IsFeatured = model.IsFeatured;
        cert.IsActive = model.IsActive; cert.SortOrder = model.SortOrder;
        cert.UpdatedAt = DateTime.UtcNow;
        if (image != null && image.Length > 0)
        {
            var path = await _files.SaveImageAsync(image, "certificates", ct);
            if (!string.IsNullOrEmpty(path)) cert.ImagePath = path;
        }
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Sertifika güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        var items = await _db.Certificates.Where(c => orderedIds.Contains(c.Id)).ToListAsync(ct);
        for (int i = 0; i < orderedIds.Count; i++)
        {
            var x = items.FirstOrDefault(r => r.Id == orderedIds[i]);
            if (x != null) x.SortOrder = i + 1;
        }
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var cert = await _db.Certificates.FindAsync([id], ct);
        if (cert != null) { cert.IsDeleted = true; await _db.SaveChangesAsync(ct); }
        TempData["Success"] = "Sertifika silindi.";
        return RedirectToAction(nameof(Index));
    }
}
