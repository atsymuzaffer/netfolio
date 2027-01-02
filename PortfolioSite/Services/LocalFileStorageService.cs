using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Interfaces;
using SkiaSharp;

namespace PortfolioSite.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<LocalFileStorageService> _logger;
    private const long MaxImageSizeBytes = 10 * 1024 * 1024; // 10MB raw before optimization
    private const long MaxFileSizeBytes = 15 * 1024 * 1024; // 15MB
    private const int MaxImageDimension = 1920;

    private static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AllowedImageMimeTypes = ["image/jpeg", "image/png", "image/webp"];

    public LocalFileStorageService(
        IWebHostEnvironment env,
        ApplicationDbContext db,
        ILogger<LocalFileStorageService> logger)
    {
        _env = env;
        _db = db;
        _logger = logger;
    }

    public async Task<string?> SaveImageAsync(IFormFile file, string subfolder, CancellationToken ct = default)
    {
        if (!ValidateImageFile(file, out var error))
        {
            _logger.LogWarning("Invalid image file: {Error}", error);
            return null;
        }

        try
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", SanitizeSubfolder(subfolder));
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid():N}.webp";
            var filePath = Path.Combine(uploadsDir, fileName);

            await using var inputStream = file.OpenReadStream();
            using var memory = new MemoryStream();
            await inputStream.CopyToAsync(memory, ct);
            var bytes = memory.ToArray();

            using var codec = SKCodec.Create(new MemoryStream(bytes));
            if (codec == null)
                throw new InvalidDataException("Görsel çözümlenemedi.");

            var info = codec.Info;
            using var decoded = SKBitmap.Decode(codec);
            if (decoded == null)
                throw new InvalidDataException("Görsel bitmap olarak okunamadı.");

            SKBitmap working = ApplyExifOrientation(decoded, codec.EncodedOrigin);
            bool ownsWorking = !ReferenceEquals(working, decoded);

            SKBitmap? resized = null;
            try
            {
                if (working.Width > MaxImageDimension || working.Height > MaxImageDimension)
                {
                    var scale = Math.Min(
                        MaxImageDimension / (double)working.Width,
                        MaxImageDimension / (double)working.Height);
                    var targetW = Math.Max(1, (int)Math.Round(working.Width * scale));
                    var targetH = Math.Max(1, (int)Math.Round(working.Height * scale));
                    var resizeInfo = new SKImageInfo(targetW, targetH, working.ColorType, working.AlphaType);
                    resized = working.Resize(resizeInfo, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
                }

                var targetBitmap = resized ?? working;
                using var skImage = SKImage.FromBitmap(targetBitmap);
                using var encoded = skImage.Encode(SKEncodedImageFormat.Webp, 84);
                if (encoded == null)
                    throw new InvalidOperationException("WebP kodlama başarısız.");

                await using var outStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                encoded.SaveTo(outStream);
            }
            finally
            {
                resized?.Dispose();
                if (ownsWorking) working.Dispose();
            }

            return $"/uploads/{SanitizeSubfolder(subfolder)}/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SkiaSharp WebP conversion failed, falling back to raw save.");
            return await SaveFileAsync(file, subfolder, AllowedImageExtensions, ct);
        }
    }

    private static SKBitmap ApplyExifOrientation(SKBitmap bitmap, SKEncodedOrigin origin)
    {
        if (origin == SKEncodedOrigin.TopLeft || origin == SKEncodedOrigin.Default)
            return bitmap;

        bool rotate90 = origin is SKEncodedOrigin.RightTop or SKEncodedOrigin.LeftBottom or SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightBottom;
        var outW = rotate90 ? bitmap.Height : bitmap.Width;
        var outH = rotate90 ? bitmap.Width : bitmap.Height;
        var rotated = new SKBitmap(outW, outH, bitmap.ColorType, bitmap.AlphaType);

        using var canvas = new SKCanvas(rotated);
        switch (origin)
        {
            case SKEncodedOrigin.TopRight:
                canvas.Translate(outW, 0); canvas.Scale(-1, 1); break;
            case SKEncodedOrigin.BottomRight:
                canvas.Translate(outW, outH); canvas.RotateDegrees(180); break;
            case SKEncodedOrigin.BottomLeft:
                canvas.Translate(0, outH); canvas.Scale(1, -1); break;
            case SKEncodedOrigin.LeftTop:
                canvas.Translate(outW, 0); canvas.RotateDegrees(90); canvas.Scale(-1, 1); break;
            case SKEncodedOrigin.RightTop:
                canvas.Translate(outW, 0); canvas.RotateDegrees(90); break;
            case SKEncodedOrigin.RightBottom:
                canvas.Translate(0, outH); canvas.RotateDegrees(270); canvas.Scale(-1, 1); break;
            case SKEncodedOrigin.LeftBottom:
                canvas.Translate(0, outH); canvas.RotateDegrees(270); break;
        }
        using var srcImg = SKImage.FromBitmap(bitmap);
        canvas.DrawImage(srcImg, 0, 0, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
        canvas.Flush();
        return rotated;
    }

    public async Task<string?> SaveFileAsync(IFormFile file, string subfolder, string[] allowedExtensions, CancellationToken ct = default)
    {
        try
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext)) return null;

            var cleanSub = SanitizeSubfolder(subfolder);
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", cleanSub);
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return $"/uploads/{cleanSub}/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "File save error");
            return null;
        }
    }

    public Task DeleteFileAsync(string? relativePath)
    {
        if (string.IsNullOrEmpty(relativePath)) return Task.CompletedTask;
        try
        {
            var normalized = relativePath.Replace('\\', '/').TrimStart('/');
            if (normalized.Contains("..")) return Task.CompletedTask;
            var fullPath = Path.GetFullPath(Path.Combine(_env.WebRootPath, normalized));
            var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, "uploads"));
            if (!fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase)) return Task.CompletedTask;

            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "File delete error: {Path}", relativePath);
        }
        return Task.CompletedTask;
    }

    public bool ValidateImageFile(IFormFile file, out string? error)
    {
        error = null;
        if (file.Length > MaxImageSizeBytes) { error = "Görsel boyutu 10MB'dan büyük olamaz."; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedImageExtensions.Contains(ext)) { error = "Yalnızca JPG, PNG ve WebP dosyaları kabul edilmektedir."; return false; }
        if (!AllowedImageMimeTypes.Contains(file.ContentType.ToLowerInvariant())) { error = "Geçersiz dosya türü."; return false; }
        return true;
    }

    public bool ValidatePdfFile(IFormFile file, out string? error)
    {
        error = null;
        if (file.Length > MaxFileSizeBytes) { error = "CV dosyası 15MB'dan büyük olamaz."; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".pdf") { error = "Yalnızca PDF dosyaları kabul edilmektedir."; return false; }
        if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)) { error = "Geçersiz dosya türü."; return false; }
        return true;
    }

    public bool ValidateFaviconFile(IFormFile file, out string? error)
    {
        error = null;
        if (file.Length > 2 * 1024 * 1024) { error = "Favicon dosyası 2MB'dan büyük olamaz."; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        string[] allowed = [".ico", ".png", ".svg", ".webp"];
        if (!allowed.Contains(ext)) { error = "Favicon için yalnızca ICO, PNG, SVG veya WebP dosyaları kabul edilir."; return false; }
        return true;
    }

    public bool ValidateLogoFile(IFormFile file, out string? error)
    {
        error = null;
        if (file.Length > MaxImageSizeBytes) { error = "Logo dosyası 10MB'dan büyük olamaz."; return false; }
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        string[] allowed = [".png", ".svg", ".jpg", ".jpeg", ".webp"];
        if (!allowed.Contains(ext)) { error = "Logo için yalnızca PNG, SVG, JPG veya WebP dosyaları kabul edilir."; return false; }
        return true;
    }

    public async Task<List<MediaFileInfo>> GetAllMediaFilesAsync(CancellationToken ct = default)
    {
        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsRoot)) return new List<MediaFileInfo>();

        var usageMap = await BuildUsageMapAsync(ct);
        var imageExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp", ".svg", ".ico" };

        var results = new List<MediaFileInfo>();
        foreach (var file in Directory.EnumerateFiles(uploadsRoot, "*", SearchOption.AllDirectories))
        {
            var fileName = Path.GetFileName(file);
            if (fileName.StartsWith('.')) continue;

            var rel = "/" + Path.GetRelativePath(_env.WebRootPath, file).Replace('\\', '/');
            var folderRel = Path.GetRelativePath(uploadsRoot, Path.GetDirectoryName(file) ?? uploadsRoot).Replace('\\', '/');
            var fi = new FileInfo(file);

            usageMap.TryGetValue(rel, out var usages);
            results.Add(new MediaFileInfo
            {
                RelativePath = rel,
                FileName = fileName,
                Folder = folderRel == "." ? "root" : folderRel,
                SizeBytes = fi.Length,
                LastModifiedUtc = fi.LastWriteTimeUtc,
                IsImage = imageExts.Contains(fi.Extension),
                UsedIn = usages ?? new List<string>()
            });
        }

        return results.OrderByDescending(m => m.LastModifiedUtc).ToList();
    }

    public async Task<List<string>> GetMediaUsagesAsync(string relativePath, CancellationToken ct = default)
    {
        var normalized = NormalizeMediaPath(relativePath);
        if (string.IsNullOrEmpty(normalized)) return new List<string>();
        var map = await BuildUsageMapAsync(ct);
        return map.TryGetValue(normalized, out var usages) ? usages : new List<string>();
    }

    private async Task<Dictionary<string, List<string>>> BuildUsageMapAsync(CancellationToken ct)
    {
        var map = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        void Track(string? path, string label)
        {
            var norm = NormalizeMediaPath(path);
            if (string.IsNullOrEmpty(norm)) return;
            if (!map.TryGetValue(norm, out var list))
            {
                list = new List<string>();
                map[norm] = list;
            }
            if (!list.Contains(label)) list.Add(label);
        }

        var profile = await _db.SiteProfiles.AsNoTracking().FirstOrDefaultAsync(ct);
        if (profile != null)
        {
            Track(profile.ProfileImagePath, "Profil Fotoğrafı");
            Track(profile.CvFilePath, "CV (TR)");
            Track(profile.CvFilePathEn, "CV (EN)");
            Track(profile.FaviconPath, "Favicon");
            Track(profile.LogoPath, "Logo");
        }

        var settings = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        if (settings != null)
            Track(settings.OgImagePath, "OG Paylaşım Görseli");

        foreach (var p in await _db.Projects.IgnoreQueryFilters().AsNoTracking().ToListAsync(ct))
        {
            var tag = p.IsDeleted ? $"Proje (Silinmiş): {p.Name}" : $"Proje: {p.Name}";
            Track(p.CoverImagePath, tag);
            Track(p.VideoPosterPath, $"Proje Poster: {p.Name}");
        }

        foreach (var img in await _db.ProjectImages.AsNoTracking().Include(i => i.Project).ToListAsync(ct))
        {
            Track(img.ImagePath, $"Proje Galerisi: {img.Project?.Name ?? img.ProjectId.ToString()}");
        }

        foreach (var c in await _db.Certificates.IgnoreQueryFilters().AsNoTracking().ToListAsync(ct))
            Track(c.ImagePath, $"Sertifika: {c.Name}");

        foreach (var e in await _db.Educations.IgnoreQueryFilters().AsNoTracking().ToListAsync(ct))
            Track(e.LogoPath, $"Eğitim: {e.School}");

        foreach (var ev in await _db.CommunityEvents.IgnoreQueryFilters().AsNoTracking().ToListAsync(ct))
            Track(ev.ImagePath, $"Etkinlik: {ev.Title}");

        return map;
    }

    private static string NormalizeMediaPath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return string.Empty;
        var clean = path.Trim().Replace('\\', '/');
        if (!clean.StartsWith('/')) clean = "/" + clean;
        return clean;
    }

    private static string SanitizeSubfolder(string subfolder)
    {
        var clean = (subfolder ?? "misc").Replace('\\', '/').Trim('/');
        var parts = clean.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p != "." && p != ".." && p.All(ch => char.IsLetterOrDigit(ch) || ch == '-' || ch == '_'));
        var result = string.Join('/', parts);
        return string.IsNullOrEmpty(result) ? "misc" : result;
    }
}
