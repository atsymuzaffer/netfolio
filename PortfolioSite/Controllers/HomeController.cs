using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;
using PortfolioSite.ViewModels;

namespace PortfolioSite.Controllers;

public class HomeController : Controller
{
    private readonly IPortfolioService _portfolio;
    private readonly ILocalizationService _loc;
    private readonly IAnalyticsService _analytics;
    private readonly IMemoryCache _cache;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public HomeController(
        IPortfolioService portfolio,
        ILocalizationService loc,
        IAnalyticsService analytics,
        IMemoryCache cache,
        ApplicationDbContext db,
        IWebHostEnvironment env)
    {
        _portfolio = portfolio;
        _loc = loc;
        _analytics = analytics;
        _cache = cache;
        _db = db;
        _env = env;
    }

    [HttpGet("/")]
    [HttpGet("/{lang:regex(^(tr|en)$)}")]
    public async Task<IActionResult> Index(string? lang = null, CancellationToken ct = default)
    {
        var activeLang = ResolveAndPersistIfExplicit(lang);
        var vm = await BuildHomeViewModelAsync(activeLang, ct);
        return View("Index", vm);
    }

    [HttpGet("/tr/projeler")]
    [HttpGet("/en/projects")]
    public async Task<IActionResult> Projects(string? q = null, string? category = null, CancellationToken ct = default)
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        var projects = await _portfolio.GetAllProjectsAsync(ct);

        ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
        ViewBag.Settings = await _portfolio.GetSettingsAsync(ct);
        ViewBag.Lang = activeLang;
        ViewBag.Query = q ?? string.Empty;
        ViewBag.Category = category ?? string.Empty;
        ViewBag.Categories = projects
            .Select(p => _loc.Pick(p.Category, p.CategoryEn, activeLang))
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        if (!string.IsNullOrWhiteSpace(category))
        {
            projects = projects.Where(p =>
                string.Equals(_loc.Pick(p.Category, p.CategoryEn, activeLang), category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            projects = projects.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                (p.NameEn?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Technologies?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.Summary?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (p.SummaryEn?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();
        }

        return View("Projects", projects);
    }

    [HttpGet("/tr/projeler/{slug}")]
    [HttpGet("/en/projects/{slug}")]
    public async Task<IActionResult> Project(string slug, bool preview = false, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(slug)) return NotFound();

        var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole("Admin");
        var allowDraft = preview && isAdmin;

        var project = await _portfolio.GetProjectBySlugAsync(slug, allowDraft, ct);
        if (project == null) return NotFound();

        var activeLang = _loc.GetLanguage(HttpContext);
        var (prev, next) = await _portfolio.GetAdjacentProjectsAsync(project.Id, ct);

        HttpContext.Items["TrackedProjectSlug"] = project.Slug;
        ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
        ViewBag.Settings = await _portfolio.GetSettingsAsync(ct);
        ViewBag.Lang = activeLang;
        ViewBag.PreviousProject = prev;
        ViewBag.NextProject = next;
        ViewBag.IsPreview = allowDraft && (project.IsDraft || !project.IsActive);

        return View("Project", project);
    }

    [HttpGet("/tr/hakkimda")]
    [HttpGet("/en/about")]
    public async Task<IActionResult> About(CancellationToken ct = default)
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        var vm = await BuildHomeViewModelAsync(activeLang, ct);
        return View("About", vm);
    }

    [HttpGet("/tr/iletisim")]
    [HttpGet("/en/contact")]
    public async Task<IActionResult> Contact(CancellationToken ct = default)
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
        ViewBag.Settings = await _portfolio.GetSettingsAsync(ct);
        ViewBag.SocialLinks = await _portfolio.GetSocialLinksAsync(ct);
        ViewBag.Lang = activeLang;
        return View("Contact", new ContactViewModel { FormLoadedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds() });
    }

    [HttpPost("/tr/iletisim")]
    [HttpPost("/en/contact")]
    [HttpPost("/Home/Contact")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactViewModel vm, string? returnTo = null, CancellationToken ct = default)
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        var settings = await _portfolio.GetSettingsAsync(ct);

        // Silent honeypot drop
        if (!string.IsNullOrWhiteSpace(vm.Website))
            return RedirectSafe(returnTo, activeLang);

        // Reject unrealistically fast automated submits (< 2 seconds)
        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (vm.FormLoadedAt > 0 && (nowEpoch - vm.FormLoadedAt) < 2)
            return RedirectSafe(returnTo, activeLang);

        // Sliding window rate limit (5 submissions per 15 min per IP)
        if (settings.ContactRateLimitEnabled)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var cacheKey = $"contact_rl_{ip}";
            var count = _cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);
                return 0;
            });
            if (count >= 5)
            {
                TempData["Error"] = _loc.T("contact.rate_limited", activeLang);
                return RedirectSafe(returnTo, activeLang);
            }
            _cache.Set(cacheKey, count + 1, TimeSpan.FromMinutes(15));
        }

        if (!ModelState.IsValid || !vm.ConsentGiven)
        {
            TempData["Error"] = _loc.T("contact.invalid", activeLang);
            if (!string.IsNullOrEmpty(returnTo))
                return RedirectSafe(returnTo, activeLang);

            ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
            ViewBag.Settings = settings;
            ViewBag.SocialLinks = await _portfolio.GetSocialLinksAsync(ct);
            ViewBag.Lang = activeLang;
            vm.FormLoadedAt = nowEpoch;
            return View("Contact", vm);
        }

        var message = new ContactMessage
        {
            FullName = vm.FullName.Trim(),
            Email = vm.Email.Trim(),
            Subject = vm.Subject?.Trim(),
            Message = vm.Message.Trim(),
            SentAt = DateTime.UtcNow,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = Request.Headers.UserAgent.ToString()
        };

        _db.ContactMessages.Add(message);
        await _db.SaveChangesAsync(ct);

        await _analytics.RecordEventAsync("ContactSubmit", Request.Path.Value ?? "/contact", activeLang, HttpContext, null, ct);

        TempData["Success"] = _loc.T("contact.success", activeLang);
        return RedirectSafe(returnTo, activeLang);
    }

    [HttpGet("/tr/gizlilik")]
    [HttpGet("/en/privacy")]
    public async Task<IActionResult> Privacy(CancellationToken ct = default)
    {
        ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
        ViewBag.Settings = await _portfolio.GetSettingsAsync(ct);
        ViewBag.Lang = _loc.GetLanguage(HttpContext);
        return View("Privacy");
    }

    // Permanent 301 redirects for legacy V1 URLs
    [HttpGet("/Home/Project")]
    [HttpGet("/projeler/{slug}")]
    public IActionResult LegacyProjectRedirect(string? slug, bool preview = false)
    {
        if (string.IsNullOrWhiteSpace(slug)) return NotFound();
        var activeLang = _loc.GetLanguage(HttpContext);
        var section = activeLang == "en" ? "projects" : "projeler";
        var target = $"/{activeLang}/{section}/{Uri.EscapeDataString(slug.Trim())}";
        if (preview) target += "?preview=true";
        return RedirectPermanent(target);
    }

    [HttpGet("/Home/Projects")]
    public IActionResult LegacyProjectsRedirect()
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        return RedirectPermanent(activeLang == "en" ? "/en/projects" : "/tr/projeler");
    }

    [HttpGet("/Home/Contact")]
    public IActionResult LegacyContactRedirect()
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        return RedirectPermanent(activeLang == "en" ? "/en/contact" : "/tr/iletisim");
    }

    [HttpGet("/Home/Privacy")]
    public IActionResult LegacyPrivacyRedirect()
    {
        var activeLang = _loc.GetLanguage(HttpContext);
        return RedirectPermanent(activeLang == "en" ? "/en/privacy" : "/tr/gizlilik");
    }

    [HttpGet("/lang/{targetLang:regex(^(tr|en)$)}")]
    public IActionResult SwitchLanguage(string targetLang, string? returnUrl = null)
    {
        _loc.SetLanguageCookie(HttpContext, targetLang);
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            var mapped = _loc.BuildLocalizedPath(returnUrl, targetLang);
            return LocalRedirect(mapped);
        }
        return LocalRedirect($"/{targetLang}");
    }

    [HttpGet("/Home/DownloadCv")]
    [HttpGet("/cv/{lang:regex(^(tr|en)$)?}")]
    public async Task<IActionResult> DownloadCv(string? lang = null, CancellationToken ct = default)
    {
        var activeLang = string.IsNullOrWhiteSpace(lang) ? _loc.GetLanguage(HttpContext) : lang.ToLowerInvariant();
        var cvPath = await _portfolio.IncrementCvDownloadAsync(activeLang, ct);

        if (string.IsNullOrEmpty(cvPath))
        {
            TempData["Error"] = _loc.T("cv.missing", activeLang);
            return Redirect($"/{activeLang}");
        }

        var fullPath = Path.Combine(_env.WebRootPath, cvPath.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
        if (!System.IO.File.Exists(fullPath))
        {
            TempData["Error"] = _loc.T("cv.missing", activeLang);
            return Redirect($"/{activeLang}");
        }

        await _analytics.RecordEventAsync("CvDownload", Request.Path.Value ?? "/cv", activeLang, HttpContext, activeLang, ct);

        var fileName = activeLang == "en" ? "Muzaffer_Atasoy_CV_EN.pdf" : "Muzaffer_Atasoy_CV_TR.pdf";
        var bytes = await System.IO.File.ReadAllBytesAsync(fullPath, ct);
        return File(bytes, "application/pdf", fileName);
    }

    [Route("error/{statusCode:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> StatusError(int statusCode, CancellationToken ct = default)
    {
        Response.StatusCode = statusCode >= 400 && statusCode <= 599 ? statusCode : 500;
        ViewBag.StatusCode = Response.StatusCode;
        ViewBag.Profile = await _portfolio.GetProfileAsync(ct);
        ViewBag.Settings = await _portfolio.GetSettingsAsync(ct);
        ViewBag.Lang = _loc.GetLanguage(HttpContext);
        return View("StatusError");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error(CancellationToken ct = default)
        => await StatusError(500, ct);

    private string ResolveAndPersistIfExplicit(string? lang)
    {
        if (!string.IsNullOrWhiteSpace(lang))
        {
            var normalized = lang.Equals("en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
            HttpContext.Items["ActiveLang"] = normalized;
            _loc.SetLanguageCookie(HttpContext, normalized);
            return normalized;
        }
        return _loc.GetLanguage(HttpContext);
    }

    private IActionResult RedirectSafe(string? returnTo, string activeLang)
    {
        if (!string.IsNullOrWhiteSpace(returnTo) && Url.IsLocalUrl(returnTo))
            return LocalRedirect(returnTo);
        return Redirect(activeLang == "en" ? "/en/contact" : "/tr/iletisim");
    }

    private async Task<HomeViewModel> BuildHomeViewModelAsync(string activeLang, CancellationToken ct)
    {
        return new HomeViewModel
        {
            Lang = activeLang,
            Profile = await _portfolio.GetProfileAsync(ct),
            Settings = await _portfolio.GetSettingsAsync(ct),
            SkillCategories = await _portfolio.GetSkillCategoriesWithSkillsAsync(ct),
            Experiences = await _portfolio.GetExperiencesAsync(ct),
            FeaturedProjects = await _portfolio.GetFeaturedProjectsAsync(ct),
            Educations = await _portfolio.GetEducationsAsync(ct),
            Certificates = await _portfolio.GetCertificatesAsync(ct),
            Events = await _portfolio.GetEventsAsync(false, ct),
            SocialLinks = await _portfolio.GetSocialLinksAsync(ct),
            RecentBlogPosts = await _portfolio.GetPublishedBlogPostsAsync(3, ct)
        };
    }
}
