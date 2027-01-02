using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class EventsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public EventsController(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<IActionResult> Index(string? q = null, CancellationToken ct = default)
    {
        var query = _db.CommunityEvents.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(e => e.Title.Contains(q) || (e.Organization != null && e.Organization.Contains(q)));

        ViewBag.Query = q ?? "";
        return View(await query.OrderBy(e => e.SortOrder).ThenByDescending(e => e.EventDate).ToListAsync(ct));
    }

    [HttpGet]
    public IActionResult Create() => View(new CommunityEvent { EventDate = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CommunityEvent model, IFormFile? image, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);

        if (image != null && image.Length > 0)
            model.ImagePath = await _files.SaveImageAsync(image, "events", ct);

        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.CommunityEvents.Add(model);
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Etkinlik eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var ev = await _db.CommunityEvents.FindAsync([id], ct);
        if (ev == null) return NotFound();
        return View(ev);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CommunityEvent model, IFormFile? image, CancellationToken ct)
    {
        var ev = await _db.CommunityEvents.FindAsync([id], ct);
        if (ev == null) return NotFound();

        ev.Title = model.Title;
        ev.TitleEn = model.TitleEn;
        ev.Organization = model.Organization;
        ev.OrganizationEn = model.OrganizationEn;
        ev.Category = model.Category;
        ev.CategoryEn = model.CategoryEn;
        ev.Location = model.Location;
        ev.LocationEn = model.LocationEn;
        ev.EventDate = model.EventDate;
        ev.EndDate = model.EndDate;
        ev.Summary = model.Summary;
        ev.SummaryEn = model.SummaryEn;
        ev.Description = model.Description;
        ev.DescriptionEn = model.DescriptionEn;
        ev.ExternalUrl = model.ExternalUrl;
        ev.IsFeatured = model.IsFeatured;
        ev.IsActive = model.IsActive;
        ev.SortOrder = model.SortOrder;
        ev.UpdatedAt = DateTime.UtcNow;

        if (image != null && image.Length > 0)
            ev.ImagePath = await _files.SaveImageAsync(image, "events", ct);

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Etkinlik güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        if (orderedIds == null || orderedIds.Count == 0) return BadRequest();
        var items = await _db.CommunityEvents.Where(e => orderedIds.Contains(e.Id)).ToListAsync(ct);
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
        var ev = await _db.CommunityEvents.FindAsync([id], ct);
        if (ev != null)
        {
            ev.IsDeleted = true;
            ev.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
        TempData["Success"] = "Etkinlik silindi.";
        return RedirectToAction(nameof(Index));
    }
}
