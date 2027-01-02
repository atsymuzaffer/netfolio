using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Entities;

public class AnalyticsEvent
{
    public long Id { get; set; }

    [Required, MaxLength(40)]
    public string EventType { get; set; } = "PageView";

    [Required, MaxLength(300)]
    public string Path { get; set; } = "/";

    [MaxLength(200)]
    public string? TargetSlug { get; set; }

    [MaxLength(10)]
    public string Language { get; set; } = "tr";

    [MaxLength(200)]
    public string? ReferrerHost { get; set; }

    [MaxLength(20)]
    public string DeviceType { get; set; } = "Desktop";

    [Required, MaxLength(64)]
    public string VisitorHash { get; set; } = string.Empty;

    public bool IsBot { get; set; } = false;

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
