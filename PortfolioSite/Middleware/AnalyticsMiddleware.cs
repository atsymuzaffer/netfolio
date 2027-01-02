using PortfolioSite.Interfaces;

namespace PortfolioSite.Middleware;

public class AnalyticsMiddleware
{
    private readonly RequestDelegate _next;

    public AnalyticsMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAnalyticsService analytics, ILocalizationService loc)
    {
        await _next(context);

        if (context.Request.Method != HttpMethods.Get) return;
        if (context.Response.StatusCode != StatusCodes.Status200OK) return;

        var contentType = context.Response.ContentType ?? string.Empty;
        if (!contentType.Contains("text/html", StringComparison.OrdinalIgnoreCase)) return;

        var path = context.Request.Path.Value ?? "/";
        if (path.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/Identity", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/error", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/lang/", StringComparison.OrdinalIgnoreCase))
            return;

        if (context.Request.Query.ContainsKey("preview")) return;

        var lang = loc.GetLanguage(context);
        var eventType = "PageView";
        string? slug = null;

        if (context.Items.TryGetValue("TrackedProjectSlug", out var slugObj) && slugObj is string trackedSlug)
        {
            eventType = "ProjectView";
            slug = trackedSlug;
        }

        await analytics.RecordEventAsync(eventType, path, lang, context, slug, context.RequestAborted);
    }
}
