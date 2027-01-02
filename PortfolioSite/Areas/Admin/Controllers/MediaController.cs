using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MediaController : Controller
{
    private readonly IFileStorageService _files;
    public MediaController(IFileStorageService files) => _files = files;

    public async Task<IActionResult> Index(string? folder = null, string? q = null, CancellationToken ct = default)
    {
        var all = await _files.GetAllMediaFilesAsync(ct);
        var folders = all.Select(m => m.Folder).Distinct().OrderBy(f => f).ToList();

        if (!string.IsNullOrWhiteSpace(folder))
            all = all.Where(m => string.Equals(m.Folder, folder, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(q))
            all = all.Where(m => m.FileName.Contains(q, StringComparison.OrdinalIgnoreCase) || m.RelativePath.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        ViewBag.Folders = folders;
        ViewBag.ActiveFolder = folder ?? "";
        ViewBag.Query = q ?? "";
        return View(all);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile file, string folder = "library", CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Lütfen bir dosya seçin.";
            return RedirectToAction(nameof(Index));
        }

        if (_files.ValidateImageFile(file, out var err))
        {
            var saved = await _files.SaveImageAsync(file, folder, ct);
            if (!string.IsNullOrEmpty(saved))
                TempData["Success"] = $"Görsel WebP olarak optimize edildi ve yüklendi: {saved}";
            else
                TempData["Error"] = "Görsel yüklenemedi.";
        }
        else
        {
            TempData["Error"] = err;
        }

        return RedirectToAction(nameof(Index), new { folder });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string relativePath, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return RedirectToAction(nameof(Index));

        var usages = await _files.GetMediaUsagesAsync(relativePath, ct);
        if (usages.Count > 0)
        {
            TempData["Error"] = $"Bu dosya aktif olarak kullanıldığı için silinemez: {string.Join(", ", usages)}";
            return RedirectToAction(nameof(Index));
        }

        await _files.DeleteFileAsync(relativePath);
        TempData["Success"] = "Kullanılmayan medya dosyası silindi.";
        return RedirectToAction(nameof(Index));
    }
}
