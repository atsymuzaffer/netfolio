using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EducationsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public EducationsController(ApplicationDbContext db, IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _db.Educations.OrderBy(e => e.SortOrder).ThenByDescending(e => e.StartDate).ToListAsync(ct));

    [HttpGet] public IActionResult Create() => View(new Education { StartDate = DateTime.Today });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Education model, IFormFile? logoFile, CancellationToken ct)
    {
        if (model.IsCurrent) model.EndDate = null;
        if (!ModelState.IsValid) return View(model);
        if (logoFile != null && logoFile.Length > 0)
            model.LogoPath = await _fileStorage.SaveImageAsync(logoFile, "educations", ct);
        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.Educations.Add(model);
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Eğitim bilgisi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var edu = await _db.Educations.FindAsync([id], ct);
        if (edu == null) return NotFound();
        return View(edu);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Education model, IFormFile? logoFile, CancellationToken ct)
    {
        var edu = await _db.Educations.FindAsync([id], ct);
        if (edu == null) return NotFound();
        if (model.IsCurrent) model.EndDate = null;
        if (logoFile != null && logoFile.Length > 0)
        {
            var path = await _fileStorage.SaveImageAsync(logoFile, "educations", ct);
            if (!string.IsNullOrEmpty(path)) edu.LogoPath = path;
        }
        edu.School = model.School; edu.SchoolEn = model.SchoolEn;
        edu.Department = model.Department; edu.DepartmentEn = model.DepartmentEn;
        edu.Degree = model.Degree; edu.DegreeEn = model.DegreeEn;
        edu.StartDate = model.StartDate; edu.EndDate = model.EndDate;
        edu.IsCurrent = model.IsCurrent;
        edu.Description = model.Description; edu.DescriptionEn = model.DescriptionEn;
        edu.Gpa = model.Gpa; edu.ShowGpa = model.ShowGpa;
        edu.IsActive = model.IsActive; edu.SortOrder = model.SortOrder;
        edu.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Eğitim bilgisi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        var items = await _db.Educations.Where(e => orderedIds.Contains(e.Id)).ToListAsync(ct);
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
        var edu = await _db.Educations.FindAsync([id], ct);
        if (edu != null) { edu.IsDeleted = true; await _db.SaveChangesAsync(ct); }
        TempData["Success"] = "Eğitim bilgisi silindi.";
        return RedirectToAction(nameof(Index));
    }
}
