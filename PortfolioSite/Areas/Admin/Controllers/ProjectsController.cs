using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Helpers;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public ProjectsController(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<IActionResult> Index(string? q = null, string? status = null, CancellationToken ct = default)
    {
        var query = _db.Projects.Include(p => p.Images.Where(i => !i.IsDeleted)).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Name.Contains(q) || (p.Technologies != null && p.Technologies.Contains(q)) || p.Slug.Contains(q));

        if (status == "published") query = query.Where(p => p.IsActive && !p.IsDraft);
        else if (status == "draft") query = query.Where(p => p.IsDraft || !p.IsActive);
        else if (status == "featured") query = query.Where(p => p.IsFeatured);

        ViewBag.Query = q ?? "";
        ViewBag.Status = status ?? "";

        return View(await query.OrderBy(p => p.SortOrder).ThenByDescending(p => p.Year).ToListAsync(ct));
    }

    [HttpGet]
    public IActionResult Create() => View(new Project { Year = DateTime.UtcNow.Year });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project model, IFormFile? coverImage, IFormFile? videoPoster, CancellationToken ct)
    {
        ModelState.Remove("Slug");
        ModelState.Remove("Images");
        if (!ModelState.IsValid) return View(model);

        model.Slug = SlugHelper.Generate(model.Name);
        if (await _db.Projects.IgnoreQueryFilters().AnyAsync(p => p.Slug == model.Slug, ct))
            model.Slug = $"{model.Slug}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";

        if (coverImage != null && coverImage.Length > 0)
            model.CoverImagePath = await _files.SaveImageAsync(coverImage, "projects", ct);

        if (videoPoster != null && videoPoster.Length > 0)
            model.VideoPosterPath = await _files.SaveImageAsync(videoPoster, "projects", ct);

        model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
        _db.Projects.Add(model);
        await _db.SaveChangesAsync(ct);

        TempData["Success"] = "Proje oluşturuldu. Görsel galerisi eklemek için düzenleme ekranına yönlendirildiniz.";
        return RedirectToAction(nameof(Edit), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var project = await _db.Projects
            .Include(p => p.Images.Where(i => !i.IsDeleted).OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        if (project == null) return NotFound();
        return View(project);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project model, IFormFile? coverImage, IFormFile? videoPoster, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([id], ct);
        if (project == null) return NotFound();

        project.Name = model.Name;
        project.NameEn = model.NameEn;
        project.Summary = model.Summary;
        project.SummaryEn = model.SummaryEn;
        project.Description = model.Description;
        project.DescriptionEn = model.DescriptionEn;
        project.ProblemStatement = model.ProblemStatement;
        project.ProblemStatementEn = model.ProblemStatementEn;
        project.Solution = model.Solution;
        project.SolutionEn = model.SolutionEn;
        project.MyRole = model.MyRole;
        project.MyRoleEn = model.MyRoleEn;
        project.TechDetails = model.TechDetails;
        project.TechDetailsEn = model.TechDetailsEn;
        project.Category = model.Category;
        project.CategoryEn = model.CategoryEn;
        project.Year = model.Year;
        project.VideoUrl = model.VideoUrl;
        project.Technologies = model.Technologies;
        project.GitHubUrl = model.GitHubUrl;
        project.LiveUrl = model.LiveUrl;
        project.LiveUrlLabel = model.LiveUrlLabel;
        project.LiveUrlLabelEn = model.LiveUrlLabelEn;
        project.SecondaryUrl = model.SecondaryUrl;
        project.SecondaryUrlLabel = model.SecondaryUrlLabel;
        project.SecondaryUrlLabelEn = model.SecondaryUrlLabelEn;
        project.Status = model.Status;
        project.IsFeatured = model.IsFeatured;
        project.IsDraft = model.IsDraft;
        project.IsActive = model.IsActive;
        project.SortOrder = model.SortOrder;
        project.UpdatedAt = DateTime.UtcNow;

        if (coverImage != null && coverImage.Length > 0)
        {
            var saved = await _files.SaveImageAsync(coverImage, "projects", ct);
            if (!string.IsNullOrEmpty(saved)) project.CoverImagePath = saved;
        }

        if (videoPoster != null && videoPoster.Length > 0)
        {
            var saved = await _files.SaveImageAsync(videoPoster, "projects", ct);
            if (!string.IsNullOrEmpty(saved)) project.VideoPosterPath = saved;
        }

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Proje güncellendi.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFeatured(int id, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([id], ct);
        if (project != null)
        {
            project.IsFeatured = !project.IsFeatured;
            project.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> TogglePublish(int id, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([id], ct);
        if (project != null)
        {
            project.IsDraft = !project.IsDraft;
            if (!project.IsDraft) project.IsActive = true;
            project.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reorder([FromBody] List<int> orderedIds, CancellationToken ct)
    {
        if (orderedIds == null || orderedIds.Count == 0) return BadRequest();
        var items = await _db.Projects.Where(p => orderedIds.Contains(p.Id)).ToListAsync(ct);
        for (int i = 0; i < orderedIds.Count; i++)
        {
            var item = items.FirstOrDefault(x => x.Id == orderedIds[i]);
            if (item != null) item.SortOrder = i + 1;
        }
        await _db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadGallery(int projectId, List<IFormFile> galleryFiles, string? caption, string? captionEn, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([projectId], ct);
        if (project == null) return NotFound();

        var maxSort = await _db.ProjectImages.Where(i => i.ProjectId == projectId).Select(i => (int?)i.SortOrder).MaxAsync(ct) ?? 0;
        int added = 0;

        foreach (var file in galleryFiles)
        {
            if (file.Length == 0) continue;
            var saved = await _files.SaveImageAsync(file, $"projects/{project.Slug}", ct);
            if (!string.IsNullOrEmpty(saved))
            {
                _db.ProjectImages.Add(new ProjectImage
                {
                    ProjectId = projectId,
                    ImagePath = saved,
                    Caption = caption,
                    CaptionEn = captionEn,
                    SortOrder = ++maxSort,
                    IsActive = true
                });
                added++;
            }
        }

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = $"{added} galeri görseli eklendi (WebP optimize edildi).";
        return RedirectToAction(nameof(Edit), new { id = projectId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCoverImage(int projectId, int imageId, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([projectId], ct);
        var img = await _db.ProjectImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProjectId == projectId, ct);
        if (project == null || img == null) return NotFound();

        project.CoverImagePath = img.ImagePath;
        project.UpdatedAt = DateTime.UtcNow;
        var all = await _db.ProjectImages.Where(i => i.ProjectId == projectId).ToListAsync(ct);
        foreach (var x in all) x.IsCover = x.Id == imageId;

        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Kapak görseli güncellendi.";
        return RedirectToAction(nameof(Edit), new { id = projectId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGalleryImage(int projectId, int imageId, CancellationToken ct)
    {
        var img = await _db.ProjectImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProjectId == projectId, ct);
        if (img != null)
        {
            img.IsDeleted = true;
            await _db.SaveChangesAsync(ct);
            TempData["Success"] = "Galeri görseli kaldırıldı.";
        }
        return RedirectToAction(nameof(Edit), new { id = projectId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var project = await _db.Projects.FindAsync([id], ct);
        if (project == null) return NotFound();
        project.IsDeleted = true;
        project.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        TempData["Success"] = "Proje arşivlendi/silindi.";
        return RedirectToAction(nameof(Index));
    }
}
