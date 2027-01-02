using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Controllers;

public class SeoController : Controller
{
    private readonly IPortfolioService _portfolio;
    private readonly IWebHostEnvironment _env;

    public SeoController(IPortfolioService portfolio, IWebHostEnvironment env)
    {
        _portfolio = portfolio;
        _env = env;
    }

    [HttpGet("/sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Sitemap(CancellationToken ct)
    {
        var settings = await _portfolio.GetSettingsAsync(ct);
        var baseUrl = (settings.CanonicalBaseUrl ?? "https://muzafferatasoy.com").TrimEnd('/');
        var projects = await _portfolio.GetAllProjectsAsync(ct);

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        XNamespace xhtml = "http://www.w3.org/1999/xhtml";

        XElement UrlEntry(string trPath, string enPath, DateTime? lastMod, string priority)
        {
            var el = new XElement(ns + "url",
                new XElement(ns + "loc", $"{baseUrl}{trPath}"),
                new XElement(xhtml + "link", new XAttribute("rel", "alternate"), new XAttribute("hreflang", "tr"), new XAttribute("href", $"{baseUrl}{trPath}")),
                new XElement(xhtml + "link", new XAttribute("rel", "alternate"), new XAttribute("hreflang", "en"), new XAttribute("href", $"{baseUrl}{enPath}")),
                new XElement(xhtml + "link", new XAttribute("rel", "alternate"), new XAttribute("hreflang", "x-default"), new XAttribute("href", $"{baseUrl}{trPath}")),
                new XElement(ns + "priority", priority));
            if (lastMod.HasValue)
                el.Add(new XElement(ns + "lastmod", lastMod.Value.ToString("yyyy-MM-dd")));
            return el;
        }

        var urlset = new XElement(ns + "urlset",
            new XAttribute(XNamespace.Xmlns + "xhtml", xhtml.NamespaceName),
            UrlEntry("/tr", "/en", DateTime.UtcNow, "1.0"),
            UrlEntry("/tr/projeler", "/en/projects", DateTime.UtcNow, "0.9"),
            UrlEntry("/tr/hakkimda", "/en/about", DateTime.UtcNow, "0.8"),
            UrlEntry("/tr/iletisim", "/en/contact", DateTime.UtcNow, "0.7")
        );

        foreach (var p in projects)
        {
            urlset.Add(UrlEntry($"/tr/projeler/{p.Slug}", $"/en/projects/{p.Slug}", p.UpdatedAt, p.IsFeatured ? "0.9" : "0.7"));
        }

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), urlset);
        return Content(doc.ToString(), "application/xml", Encoding.UTF8);
    }

    [HttpGet("/robots.txt")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Robots(CancellationToken ct)
    {
        var settings = await _portfolio.GetSettingsAsync(ct);
        var baseUrl = (settings.CanonicalBaseUrl ?? "https://muzafferatasoy.com").TrimEnd('/');

        var sb = new StringBuilder();
        sb.AppendLine("User-agent: *");
        sb.AppendLine("Allow: /");
        sb.AppendLine("Disallow: /Admin/");
        sb.AppendLine("Disallow: /api/");
        if (!string.IsNullOrWhiteSpace(settings.RobotsExtraRules))
            sb.AppendLine(settings.RobotsExtraRules.Trim());
        sb.AppendLine($"Sitemap: {baseUrl}/sitemap.xml");

        return Content(sb.ToString(), "text/plain", Encoding.UTF8);
    }

    [HttpGet("/favicon.ico")]
    [HttpGet("/favicon.svg")]
    [ResponseCache(Duration = 86400, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> Favicon(CancellationToken ct)
    {
        var profile = await _portfolio.GetProfileAsync(ct);
        if (!string.IsNullOrEmpty(profile?.FaviconPath))
        {
            var customPath = Path.Combine(_env.WebRootPath, profile.FaviconPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(customPath))
            {
                var ext = Path.GetExtension(customPath).ToLowerInvariant();
                var mime = ext switch
                {
                    ".png" => "image/png",
                    ".svg" => "image/svg+xml",
                    ".webp" => "image/webp",
                    _ => "image/x-icon"
                };
                return PhysicalFile(customPath, mime);
            }
        }

        var defaultFav = Path.Combine(_env.WebRootPath, "images", "favicon.svg");
        if (System.IO.File.Exists(defaultFav))
            return PhysicalFile(defaultFav, "image/svg+xml");

        return NotFound();
    }
}
