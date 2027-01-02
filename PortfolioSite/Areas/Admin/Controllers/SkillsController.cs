using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SkillsController : Controller
{
    private readonly ApplicationDbContext _db;
    public SkillsController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? categoryId = null, string? q = null, CancellationToken ct = default)
    {
        ViewBag.Categories = await _db.SkillCategories.Where(c => !c.IsDeleted).OrderBy(c => c.SortOrder).ToListAsync(ct);
        ViewBag.ActiveCategoryId = categoryId;
        ViewBag.Query = q ?? "";

        var query = _db.Skills.Include(s => s.Category).AsQueryable();
        if (categoryId.HasValue) query = query.Where(s => s.SkillCategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(s => s.Name.Contains(q));

        return View(await query.OrderBy(s => s.Category!.SortOrder).ThenBy(s => s.SortOrder).ToListAsync(ct));
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        ViewBag.Categories = await _db.SkillCategories.Where(c => !c.IsDeleted).OrderBy(c => c.SortOrder).ToListAsync(ct);
        return View(new Skill());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Skill model, CancellationToken ct)
    {
        ModelState.Remove("Category");
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = await _db.SkillCategories.Where(c => !c.IsDeleted).OrderBy(c => c.SortOrder).ToListAsync(ct);
            return View(model);
        }
        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.Skills.Add(model);
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Yetkinlik eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var skill = await _db.Skills.FindAsync([id], ct);
        if (skill == null) return NotFound();
        ViewBag.Categories = await _db.SkillCategories.Where(c => !c.IsDeleted).OrderBy(c => c.SortOrder).ToListAsync(ct);
        return View(skill);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Skill model, CancellationToken ct)
    {
        var skill = await _db.Skills.FindAsync([id], ct);
        if (skill == null) return NotFound();
        skill.Name = model.Name; skill.NameEn = model.NameEn;
        skill.Description = model.Description; skill.DescriptionEn = model.DescriptionEn;
        skill.IsFeatured = model.IsFeatured; skill.SkillCategoryId = model.SkillCategoryId;
        skill.SortOrder = model.SortOrder; skill.IsActive = model.IsActive;
        skill.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Yetkinlik güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(string name, string? nameEn, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            var max = await _db.SkillCategories.Where(c => !c.IsDeleted).Select(c => (int?)c.SortOrder).MaxAsync(ct) ?? 0;
            _db.SkillCategories.Add(new SkillCategory { Name = name.Trim(), NameEn = nameEn?.Trim(), SortOrder = max + 1, IsActive = true });
            await _db.SaveChangesAsync(ct);
            TempData["Success"] = "Kategori eklendi.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        var items = await _db.Skills.Where(s => orderedIds.Contains(s.Id)).ToListAsync(ct);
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
        var skill = await _db.Skills.FindAsync([id], ct);
        if (skill != null) { skill.IsDeleted = true; await _db.SaveChangesAsync(ct); }
        TempData["Success"] = "Yetkinlik silindi.";
        return RedirectToAction(nameof(Index));
    }
}
