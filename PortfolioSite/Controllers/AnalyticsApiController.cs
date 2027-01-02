using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsApiController : ControllerBase
{
    private readonly IAnalyticsService _analytics;
    private readonly ILocalizationService _loc;

    public AnalyticsApiController(IAnalyticsService analytics, ILocalizationService loc)
    {
        _analytics = analytics;
        _loc = loc;
    }

    public class EventPayload
    {
        public string? EventType { get; set; }
        public string? Path { get; set; }
        public string? TargetSlug { get; set; }
        public string? Lang { get; set; }
    }

    [HttpPost("event")]
    public async Task<IActionResult> Track([FromBody] EventPayload payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(payload.EventType))
            return BadRequest();

        var lang = string.IsNullOrWhiteSpace(payload.Lang) ? _loc.GetLanguage(HttpContext) : payload.Lang;
        await _analytics.RecordEventAsync(
            payload.EventType,
            payload.Path ?? "/",
            lang,
            HttpContext,
            payload.TargetSlug,
            ct);

        return NoContent();
    }
}
