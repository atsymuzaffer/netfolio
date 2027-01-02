namespace PortfolioSite.Interfaces;

public class MediaFileInfo
{
    public string RelativePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Folder { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime LastModifiedUtc { get; set; }
    public bool IsImage { get; set; }
    public List<string> UsedIn { get; set; } = new();
    public bool IsInUse => UsedIn.Count > 0;
}

public interface IFileStorageService
{
    Task<string?> SaveImageAsync(IFormFile file, string subfolder, CancellationToken ct = default);
    Task<string?> SaveFileAsync(IFormFile file, string subfolder, string[] allowedExtensions, CancellationToken ct = default);
    Task DeleteFileAsync(string? relativePath);
    bool ValidateImageFile(IFormFile file, out string? error);
    bool ValidatePdfFile(IFormFile file, out string? error);
    bool ValidateFaviconFile(IFormFile file, out string? error);
    bool ValidateLogoFile(IFormFile file, out string? error);
    Task<List<MediaFileInfo>> GetAllMediaFilesAsync(CancellationToken ct = default);
    Task<List<string>> GetMediaUsagesAsync(string relativePath, CancellationToken ct = default);
}
