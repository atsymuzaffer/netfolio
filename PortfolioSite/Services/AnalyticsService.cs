using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<AnalyticsService> _logger;

    private static readonly Regex BotPattern = new(
        @"(bot|crawl|spider|slurp|bingpreview|duckduckbot|yandex|baidu|facebookexternalhit|twitterbot|linkedinbot|whatsapp|telegrambot|discordbot|applebot|semrush|ahrefs|mj12bot|dotbot|screaming frog|lighthouse|pagespeed|gtmetrix|headlesschrome|phantomjs|puppeteer|playwright|selenium|curl|wget|python-requests|go-http-client|java/|httpclient|postman|insomnia|uptimerobot|pingdom)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly HashSet<string> ValidEventTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "PageView", "ProjectView", "CvDownload", "GitHubClick", "LinkedInClick",
        "DemoClick", "PlayClick", "ContactSubmit", "ExternalClick"
    };

    public AnalyticsService(ApplicationDbContext db, ILogger<AnalyticsService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public bool IsBot(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent)) return true;
        return BotPattern.IsMatch(userAgent);
    }

    public string DetectDeviceType(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent)) return "Desktop";
        var ua = userAgent.ToLowerInvariant();
        if (ua.Contains("ipad") || ua.Contains("tablet") || (ua.Contains("android") && !ua.Contains("mobile")))
            return "Tablet";
        if (ua.Contains("mobi") || ua.Contains("iphone") || ua.Contains("android"))
            return "Mobile";
        return "Desktop";
    }

    public string ComputeVisitorHash(string? ipAddress, string? userAgent, DateTime utcDate)
    {
        // Daily rotating salt ensures privacy (raw IP never stored, cannot track across days)
        var raw = $"{utcDate:yyyy-MM-dd}|PortfolioV2|{ipAddress ?? "unknown"}|{userAgent ?? "ua"}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public string? ExtractReferrerHost(string? referrerHeader, string? ownHost)
    {
        if (string.IsNullOrWhiteSpace(referrerHeader)) return "Direct";
        if (!Uri.TryCreate(referrerHeader, UriKind.Absolute, out var uri)) return "Direct";
        var host = uri.Host.ToLowerInvariant();
        if (host.StartsWith("www.")) host = host[4..];
        if (!string.IsNullOrWhiteSpace(ownHost))
        {
            var cleanOwn = ownHost.ToLowerInvariant();
            if (cleanOwn.StartsWith("www.")) cleanOwn = cleanOwn[4..];
            if (host == cleanOwn) return null; // Internal navigation
        }
        return host.Length > 200 ? host[..200] : host;
    }

    public async Task RecordEventAsync(
        string eventType,
        string path,
        string lang,
        HttpContext httpContext,
        string? targetSlug = null,
        CancellationToken ct = default)
    {
        try
        {
            if (!ValidEventTypes.Contains(eventType)) return;

            var settings = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
            if (settings != null && !settings.AnalyticsEnabled) return;

            if (settings != null && settings.RequireAnalyticsConsent)
            {
                var consent = httpContext.Request.Cookies["analytics_consent"];
                if (!string.Equals(consent, "granted", StringComparison.OrdinalIgnoreCase))
                    return;
            }

            var ua = httpContext.Request.Headers.UserAgent.ToString();
            var isBot = IsBot(ua);
            var ip = httpContext.Connection.RemoteIpAddress?.ToString();
            var referrer = ExtractReferrerHost(
                httpContext.Request.Headers.Referer.ToString(),
                httpContext.Request.Host.Host);

            var cleanPath = string.IsNullOrWhiteSpace(path) ? "/" : path.Trim();
            if (cleanPath.Length > 300) cleanPath = cleanPath[..300];
            if (targetSlug?.Length > 200) targetSlug = targetSlug[..200];

            var now = DateTime.UtcNow;
            var ev = new AnalyticsEvent
            {
                EventType = eventType,
                Path = cleanPath,
                TargetSlug = targetSlug,
                Language = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr",
                ReferrerHost = referrer,
                DeviceType = DetectDeviceType(ua),
                VisitorHash = ComputeVisitorHash(ip, ua, now),
                IsBot = isBot,
                OccurredAt = now
            };

            _db.AnalyticsEvents.Add(ev);
            await _db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Analytics event write skipped for {EventType} {Path}", eventType, path);
        }
    }

    public async Task<AnalyticsSummary> GetSummaryAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var summary = new AnalyticsSummary
        {
            FromUtc = fromUtc,
            ToUtc = toUtc,
            FirstRecordedAtUtc = await _db.AnalyticsEvents
                .AsNoTracking()
                .Where(e => !e.IsBot)
                .OrderBy(e => e.OccurredAt)
                .Select(e => (DateTime?)e.OccurredAt)
                .FirstOrDefaultAsync(ct)
        };

        var rangeQuery = _db.AnalyticsEvents
            .AsNoTracking()
            .Where(e => e.OccurredAt >= fromUtc && e.OccurredAt <= toUtc);

        summary.BotEventsFiltered = await rangeQuery.CountAsync(e => e.IsBot, ct);

        var humanEvents = await rangeQuery
            .Where(e => !e.IsBot)
            .ToListAsync(ct);

        var pageViews = humanEvents.Where(e => e.EventType == "PageView" || e.EventType == "ProjectView").ToList();
        summary.TotalPageViews = pageViews.Count;
        summary.EstimatedUniqueVisitors = pageViews.Select(e => e.VisitorHash).Distinct().Count();
        summary.CvDownloads = humanEvents.Count(e => e.EventType == "CvDownload");
        summary.GitHubClicks = humanEvents.Count(e => e.EventType == "GitHubClick");
        summary.LinkedInClicks = humanEvents.Count(e => e.EventType == "LinkedInClick");
        summary.DemoClicks = humanEvents.Count(e => e.EventType == "DemoClick");
        summary.PlayClicks = humanEvents.Count(e => e.EventType == "PlayClick");
        summary.ContactConversions = humanEvents.Count(e => e.EventType == "ContactSubmit");

        // Build complete daily series
        var startDate = fromUtc.Date;
        var endDate = toUtc.Date;
        var groupedByDay = pageViews
            .GroupBy(e => e.OccurredAt.Date)
            .ToDictionary(g => g.Key, g => g.ToList());

        for (var d = startDate; d <= endDate; d = d.AddDays(1))
        {
            if (groupedByDay.TryGetValue(d, out var dayList))
            {
                summary.DailySeries.Add(new DailyMetric
                {
                    Date = d,
                    PageViews = dayList.Count,
                    UniqueVisitors = dayList.Select(x => x.VisitorHash).Distinct().Count()
                });
            }
            else
            {
                summary.DailySeries.Add(new DailyMetric { Date = d, PageViews = 0, UniqueVisitors = 0 });
            }
        }

        summary.TrafficSources = pageViews
            .Where(e => !string.IsNullOrEmpty(e.ReferrerHost))
            .GroupBy(e => e.ReferrerHost!)
            .Select(g => new NamedCount { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();

        summary.TopProjects = humanEvents
            .Where(e => e.EventType == "ProjectView" && !string.IsNullOrEmpty(e.TargetSlug))
            .GroupBy(e => e.TargetSlug!)
            .Select(g => new NamedCount { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToList();

        summary.DeviceBreakdown = pageViews
            .GroupBy(e => e.DeviceType)
            .Select(g => new NamedCount { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        summary.LanguageBreakdown = pageViews
            .GroupBy(e => e.Language.ToUpperInvariant())
            .Select(g => new NamedCount { Label = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        return summary;
    }

    public async Task<int> PurgeOldDataAsync(int retentionDays, CancellationToken ct = default)
    {
        if (retentionDays < 7) retentionDays = 7;
        var cutoff = DateTime.UtcNow.AddDays(-retentionDays);
        var oldEvents = await _db.AnalyticsEvents.Where(e => e.OccurredAt < cutoff).ToListAsync(ct);
        if (oldEvents.Count == 0) return 0;
        _db.AnalyticsEvents.RemoveRange(oldEvents);
        await _db.SaveChangesAsync(ct);
        return oldEvents.Count;
    }
}
