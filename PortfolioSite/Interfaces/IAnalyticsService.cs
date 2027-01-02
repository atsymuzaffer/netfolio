using PortfolioSite.Entities;

namespace PortfolioSite.Interfaces;

public class AnalyticsSummary
{
    public DateTime FromUtc { get; set; }
    public DateTime ToUtc { get; set; }
    public DateTime? FirstRecordedAtUtc { get; set; }
    public int TotalPageViews { get; set; }
    public int EstimatedUniqueVisitors { get; set; }
    public int BotEventsFiltered { get; set; }
    public int CvDownloads { get; set; }
    public int GitHubClicks { get; set; }
    public int LinkedInClicks { get; set; }
    public int DemoClicks { get; set; }
    public int PlayClicks { get; set; }
    public int ContactConversions { get; set; }
    public List<DailyMetric> DailySeries { get; set; } = new();
    public List<NamedCount> TrafficSources { get; set; } = new();
    public List<NamedCount> TopProjects { get; set; } = new();
    public List<NamedCount> DeviceBreakdown { get; set; } = new();
    public List<NamedCount> LanguageBreakdown { get; set; } = new();
}

public class DailyMetric
{
    public DateTime Date { get; set; }
    public int PageViews { get; set; }
    public int UniqueVisitors { get; set; }
}

public class NamedCount
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public interface IAnalyticsService
{
    bool IsBot(string? userAgent);
    string DetectDeviceType(string? userAgent);
    string ComputeVisitorHash(string? ipAddress, string? userAgent, DateTime utcDate);
    string? ExtractReferrerHost(string? referrerHeader, string? ownHost);
    Task RecordEventAsync(
        string eventType,
        string path,
        string lang,
        HttpContext httpContext,
        string? targetSlug = null,
        CancellationToken ct = default);
    Task<AnalyticsSummary> GetSummaryAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<int> PurgeOldDataAsync(int retentionDays, CancellationToken ct = default);
}
