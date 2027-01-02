using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Entities;

public class SiteSetting
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string SiteName { get; set; } = "Muzaffer Atasoy";

    [MaxLength(160)]
    public string TitleSuffixTr { get; set; } = "Yazılım Geliştirici, AI & Oyun";

    [MaxLength(160)]
    public string TitleSuffixEn { get; set; } = "Software Developer, AI & Games";

    [MaxLength(300)]
    public string DefaultMetaDescriptionTr { get; set; } = "Muzaffer Atasoy — Software Developer, AI & Automation, Game Developer. Kurumsal yazılım, yapay zekâ otomasyonları ve tarayıcı tabanlı 3D oyun projeleri.";

    [MaxLength(300)]
    public string DefaultMetaDescriptionEn { get; set; } = "Muzaffer Atasoy — Software Developer, AI & Automation, Game Developer. Enterprise software, AI automation platforms, and browser-based 3D games.";

    [MaxLength(250)]
    public string CanonicalBaseUrl { get; set; } = "https://muzafferatasoy.com";

    [MaxLength(500)]
    public string? OgImagePath { get; set; }

    [MaxLength(300)]
    public string FooterNoteTr { get; set; } = "İstanbul, Türkiye'den tasarlandı ve geliştirildi.";

    [MaxLength(300)]
    public string FooterNoteEn { get; set; } = "Designed and engineered in Istanbul, Türkiye.";

    [MaxLength(2000)]
    public string? RobotsExtraRules { get; set; }

    public bool AnalyticsEnabled { get; set; } = true;
    public int AnalyticsRetentionDays { get; set; } = 180;
    public bool RequireAnalyticsConsent { get; set; } = false;
    public bool ContactRateLimitEnabled { get; set; } = true;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
