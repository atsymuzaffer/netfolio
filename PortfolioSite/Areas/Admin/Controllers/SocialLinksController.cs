using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SocialLinksController : Controller
{
    private readonly ApplicationDbContext _db;
    public SocialLinksController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _db.SocialLinks.OrderBy(s => s.SortOrder).ToListAsync(ct));

    [HttpGet]
    public IActionResult Create() => View(new SocialLink());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SocialLink model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.SocialLinks.Add(model);
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Sosyal bağlantı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var link = await _db.SocialLinks.FindAsync([id], ct);
        if (link == null) return NotFound();
        return View(link);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SocialLink model, CancellationToken ct)
    {
        var link = await _db.SocialLinks.FindAsync([id], ct);
        if (link == null) return NotFound();

        link.Platform = model.Platform;
        link.DisplayName = model.DisplayName;
        link.Url = model.Url;
        link.OpenInNewTab = model.OpenInNewTab;
        link.SortOrder = model.SortOrder;
        link.IsActive = model.IsActive;
        link.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Sosyal bağlantı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        var items = await _db.SocialLinks.Where(s => orderedIds.Contains(s.Id)).ToListAsync(ct);
        for (int i = 0; i < orderedIds.Count; i++)
        {
            var item = items.FirstOrDefault(x => x.Id == orderedIds[i]);
            if (item != null) item.SortOrder = i + 1;
        }
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var link = await _db.SocialLinks.FindAsync([id], ct);
        if (link != null)
        {
            link.IsDeleted = true;
            await _db.SaveChangesAsync(ct);
        }
        TempData["Success"] = "Sosyal bağlantı silindi.";
        return RedirectToAction(nameof(Index));
    }
}
