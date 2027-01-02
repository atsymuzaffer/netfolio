using Microsoft.AspNetCore.Http;

namespace PortfolioSite.Interfaces;

public interface ILocalizationService
{
    string GetLanguage(HttpContext httpContext);
    void SetLanguageCookie(HttpContext httpContext, string lang);
    string Pick(string? tr, string? en, string lang);
    string T(string key, string lang);
    string BuildLocalizedPath(string currentPath, string targetLang);
}
