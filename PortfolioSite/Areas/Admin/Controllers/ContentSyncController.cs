using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ContentSyncController : Controller
{
    private readonly IContentTransferService _transfer;
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        PropertyNameCaseInsensitive = true
    };

    public ContentSyncController(IContentTransferService transfer)
    {
        _transfer = transfer;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        var bundle = await _transfer.ExportBundleAsync(ct);
        var json = JsonSerializer.Serialize(bundle, JsonOpts);
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json", "v2-content-bundle.json");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile? bundleFile, bool dryRun = true, CancellationToken ct = default)
    {
        if (bundleFile == null || bundleFile.Length == 0)
        {
            TempData["Error"] = "Lütfen geçerli bir v2-content-bundle.json dosyası seçin.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await using var stream = bundleFile.OpenReadStream();
            var bundle = await JsonSerializer.DeserializeAsync<ContentTransferBundle>(stream, JsonOpts, ct);
            if (bundle == null)
            {
                TempData["Error"] = "JSON paketi okunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var report = await _transfer.ImportBundleAsync(bundle, dryRun, ct);
            ViewBag.Report = report;
            return View("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Aktarım sırasında hata: {ex.Message}";
            return RedirectToAction(nameof(Index));
        }
    }
}
