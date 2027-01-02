using Microsoft.AspNetCore.Http;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Services;

public class LocalizationService : ILocalizationService
{
    public const string LangCookieName = "portfolio_lang";

    private static readonly Dictionary<string, (string Tr, string En)> Strings = new(StringComparer.OrdinalIgnoreCase)
    {
        // Navigation
        ["nav.home"] = ("Ana Sayfa", "Home"),
        ["nav.projects"] = ("Projeler", "Projects"),
        ["nav.about"] = ("Hakkımda", "About"),
        ["nav.contact"] = ("İletişim", "Contact"),
        ["nav.cv"] = ("CV İndir", "Download CV"),
        ["nav.admin"] = ("Yönetim", "Admin"),
        ["nav.menu"] = ("Menü", "Menu"),
        ["nav.close"] = ("Kapat", "Close"),
        ["nav.skip"] = ("İçeriğe geç", "Skip to content"),

        // Hero
        ["hero.cta_projects"] = ("Projelerimi Keşfet", "Explore Projects"),
        ["hero.cta_cv"] = ("CV İndir", "Download CV"),
        ["hero.cta_contact"] = ("İletişim", "Contact"),
        ["hero.scroll"] = ("Kaydır", "Scroll"),
        ["hero.portrait_alt"] = ("Muzaffer Atasoy stüdyo portresi", "Muzaffer Atasoy studio portrait"),
        ["hero.status_label"] = ("Konum", "Location"),
        ["hero.focus_label"] = ("Odak", "Focus"),

        // Sections
        ["sec.selected_tag"] = ("01 / SEÇİLMİŞ ÇALIŞMALAR", "01 / SELECTED WORKS"),
        ["sec.selected_title"] = ("Öne Çıkan Projeler", "Featured Projects"),
        ["sec.selected_sub"] = ("Kurumsal yazılımlar, yapay zekâ otomasyonları ve tarayıcı tabanlı 3D oyunlar.", "Enterprise software, AI automation systems, and browser-based 3D games."),
        ["sec.all_projects"] = ("Tüm Projeleri Gör", "View All Projects"),
        ["sec.expertise_tag"] = ("02 / UZMANLIK", "02 / EXPERTISE"),
        ["sec.expertise_title"] = ("Teknik Yetkinlikler", "Technical Capabilities"),
        ["sec.expertise_sub"] = ("Üretim ortamlarında aktif olarak kullandığım yazılım, veri ve otomasyon yığını.", "Software, data, and automation technologies used actively in production."),
        ["sec.career_tag"] = ("03 / KARİYER", "03 / CAREER"),
        ["sec.career_title"] = ("Deneyim & Eğitim", "Experience & Education"),
        ["sec.career_sub"] = ("Kurumsal ERP/BPM projelerinden yazılım geliştirmeye uzanan kariyer çizgisi.", "A career spanning enterprise ERP/BPM systems and software engineering."),
        ["sec.education_title"] = ("Eğitim", "Education"),
        ["sec.creds_tag"] = ("04 / BELGELER & TOPLULUK", "04 / CREDENTIALS & COMMUNITY"),
        ["sec.certs_title"] = ("Sertifikalar", "Certificates"),
        ["sec.events_title"] = ("Etkinlikler & Topluluk", "Events & Community"),
        ["sec.contact_tag"] = ("05 / İLETİŞİM", "05 / CONTACT"),
        ["sec.contact_title"] = ("Birlikte Çalışalım", "Let's Build Together"),
        ["sec.contact_sub"] = ("Yeni projeler, yazılım rolleri veya teknik iş birlikleri için doğrudan yazabilirsiniz.", "Reach out directly for engineering roles, new projects, or technical collaborations."),

        // Projects
        ["proj.archive_title"] = ("Proje Arşivi", "Project Archive"),
        ["proj.archive_sub"] = ("Geliştirdiğim öne çıkan ürünler, kurumsal uygulamalar ve önceki çalışmalar.", "Featured products, enterprise applications, and earlier software builds."),
        ["proj.filter_all"] = ("Tümü", "All"),
        ["proj.search_placeholder"] = ("Proje veya teknoloji ara...", "Search project or tech..."),
        ["proj.empty"] = ("Bu filtreyle eşleşen proje bulunamadı.", "No projects match this filter."),
        ["proj.view_case"] = ("İncele", "View Case"),
        ["proj.live_demo"] = ("Canlı Demo", "Live Demo"),
        ["proj.visit_site"] = ("Web Sitesi", "Visit Site"),
        ["proj.play_game"] = ("Oyunu Oyna", "Play Game"),
        ["proj.watch_trailer"] = ("Fragmanı Oynat", "Play Trailer"),
        ["proj.github"] = ("GitHub", "GitHub"),
        ["proj.back"] = ("Tüm Projelere Dön", "Back to Projects"),
        ["proj.featured"] = ("Öne Çıkan", "Featured"),
        ["proj.status_completed"] = ("Tamamlandı", "Completed"),
        ["proj.status_active"] = ("Geliştiriliyor", "In Development"),
        ["proj.status_archived"] = ("Arşiv", "Archived"),
        ["proj.story"] = ("Proje Hikâyesi", "Project Story"),
        ["proj.problem"] = ("Çözülen Problem", "Problem Solved"),
        ["proj.solution"] = ("Geliştirme Yaklaşımı", "Engineering Approach"),
        ["proj.role"] = ("Benim Katkım", "My Contribution"),
        ["proj.tech"] = ("Kullanılan Teknolojiler", "Technologies Used"),
        ["proj.tech_details"] = ("Teknik Notlar", "Architecture Notes"),
        ["proj.gallery"] = ("Görsel Galerisi", "Gallery"),
        ["proj.trailer"] = ("Video / Fragman", "Video / Trailer"),
        ["proj.next_project"] = ("Sonraki Proje", "Next Project"),
        ["proj.prev_project"] = ("Önceki Proje", "Previous Project"),
        ["proj.preview_banner"] = ("Taslak Önizleme — Yalnızca yöneticiler görebilir.", "Draft Preview — Visible to administrators only."),
        ["proj.no_role_note"] = ("Mimarî tasarım, geliştirme ve yayın süreçleri tarafımdan yürütülmüştür.", "Architecture, development, and deployment led by me."),

        // About & Experience
        ["about.page_title"] = ("Hakkımda", "About"),
        ["about.present"] = ("Halen", "Present"),
        ["about.ongoing"] = ("Devam Ediyor", "Ongoing"),
        ["about.full_bio"] = ("Kısa Özgeçmiş", "Biography"),
        ["about.details"] = ("Odak & Yığın", "Focus & Stack"),
        ["about.verify"] = ("Doğrula", "Verify"),
        ["about.read_more"] = ("Detaylı Özgeçmiş", "Full Biography"),

        // Contact
        ["contact.page_title"] = ("İletişim", "Contact"),
        ["contact.name"] = ("Ad Soyad", "Full Name"),
        ["contact.name_ph"] = ("Adınız Soyadınız", "Your full name"),
        ["contact.email"] = ("E-posta", "Email"),
        ["contact.email_ph"] = ("ornek@alanadi.com", "you@domain.com"),
        ["contact.subject"] = ("Konu", "Subject"),
        ["contact.subject_ph"] = ("Proje, iş fırsatı veya merhaba", "Project, role, or inquiry"),
        ["contact.message"] = ("Mesaj", "Message"),
        ["contact.message_ph"] = ("Kısaca projenizden veya konudan bahsedin...", "Briefly describe your project or inquiry..."),
        ["contact.consent"] = ("İletişim talebime dönüş yapılması için bilgilerimin işlenmesini onaylıyorum.", "I consent to the processing of my details solely to respond to this message."),
        ["contact.submit"] = ("Mesaj Gönder", "Send Message"),
        ["contact.success"] = ("Mesajınız alındı. En kısa sürede dönüş yapacağım.", "Message received. I will get back to you shortly."),
        ["contact.rate_limited"] = ("Çok fazla deneme yapıldı. Lütfen birkaç dakika sonra tekrar deneyin.", "Too many attempts. Please try again in a few minutes."),
        ["contact.invalid"] = ("Lütfen zorunlu alanları doğru şekilde doldurun.", "Please complete all required fields accurately."),
        ["contact.direct_email"] = ("Doğrudan E-posta", "Direct Email"),
        ["contact.profiles"] = ("Bağlantılar", "Profiles"),
        ["contact.response_note"] = ("Genellikle 24 saat içinde yanıtlıyorum.", "I usually reply within 24 hours."),

        // Footer
        ["footer.rights"] = ("Tüm hakları saklıdır.", "All rights reserved."),
        ["footer.privacy"] = ("Gizlilik", "Privacy"),
        ["footer.nav"] = ("Gezinti", "Navigation"),
        ["footer.connect"] = ("Bağlantı", "Connect"),

        // Privacy
        ["privacy.title"] = ("Gizlilik & Analitik", "Privacy & Analytics"),

        // Error Pages
        ["err.404_title"] = ("Sayfa Bulunamadı", "Page Not Found"),
        ["err.404_desc"] = ("Aradığınız sayfa taşınmış, silinmiş veya hiç var olmamış olabilir.", "The page you are looking for may have been moved, removed, or does not exist."),
        ["err.500_title"] = ("Bir Hata Oluştu", "Something Went Wrong"),
        ["err.500_desc"] = ("İsteğiniz işlenirken beklenmedik bir sorun oluştu. Lütfen biraz sonra tekrar deneyin.", "An unexpected error occurred while processing your request. Please try again shortly."),
        ["err.back_home"] = ("Ana Sayfaya Dön", "Return Home"),
        ["err.view_projects"] = ("Projelere Git", "Browse Projects"),

        // Consent Banner (only shown if enabled in Settings)
        ["consent.text"] = ("Bu site çerezsiz, gizlilik odaklı yerel ziyaret istatistikleri kullanır.", "This site uses privacy-first local analytics with no third-party tracking."),
        ["consent.accept"] = ("Kabul Et", "Accept"),
        ["consent.decline"] = ("Reddet", "Decline"),

        // CV Errors
        ["cv.missing"] = ("Bu dil için henüz bir CV dosyası yüklenmedi.", "No CV file has been uploaded for this language yet.")
    };

    public string GetLanguage(HttpContext httpContext)
    {
        if (httpContext.Items.TryGetValue("ActiveLang", out var cached) && cached is string cachedLang)
            return cachedLang;

        if (httpContext.Request.RouteValues.TryGetValue("lang", out var routeLangObj) && routeLangObj is string routeLang)
        {
            var norm = Normalize(routeLang);
            httpContext.Items["ActiveLang"] = norm;
            return norm;
        }

        var path = httpContext.Request.Path.Value ?? "";
        if (path.Equals("/en", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/en/", StringComparison.OrdinalIgnoreCase))
        {
            httpContext.Items["ActiveLang"] = "en";
            return "en";
        }
        if (path.Equals("/tr", StringComparison.OrdinalIgnoreCase) || path.StartsWith("/tr/", StringComparison.OrdinalIgnoreCase))
        {
            httpContext.Items["ActiveLang"] = "tr";
            return "tr";
        }

        if (httpContext.Request.Cookies.TryGetValue(LangCookieName, out var cookieLang))
        {
            var norm = Normalize(cookieLang);
            httpContext.Items["ActiveLang"] = norm;
            return norm;
        }

        httpContext.Items["ActiveLang"] = "tr";
        return "tr";
    }

    public void SetLanguageCookie(HttpContext httpContext, string lang)
    {
        var norm = Normalize(lang);
        httpContext.Response.Cookies.Append(LangCookieName, norm, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(365),
            HttpOnly = false,
            SameSite = SameSiteMode.Lax,
            Secure = httpContext.Request.IsHttps,
            IsEssential = true,
            Path = "/"
        });
    }

    public string Pick(string? tr, string? en, string lang)
    {
        if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase))
            return !string.IsNullOrWhiteSpace(en) ? en : (tr ?? string.Empty);
        return !string.IsNullOrWhiteSpace(tr) ? tr : (en ?? string.Empty);
    }

    public string T(string key, string lang)
    {
        if (Strings.TryGetValue(key, out var pair))
            return string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? pair.En : pair.Tr;
        return key;
    }

    public string BuildLocalizedPath(string currentPath, string targetLang)
    {
        var target = Normalize(targetLang);
        var path = (currentPath ?? "/").Trim();
        var qIdx = path.IndexOf('?');
        if (qIdx >= 0) path = path[..qIdx];

        if (path == "/" || path.Equals("/tr", StringComparison.OrdinalIgnoreCase) || path.Equals("/en", StringComparison.OrdinalIgnoreCase))
            return $"/{target}";

        // Swap prefix
        if (path.StartsWith("/tr/", StringComparison.OrdinalIgnoreCase))
            path = path[3..];
        else if (path.StartsWith("/en/", StringComparison.OrdinalIgnoreCase))
            path = path[3..];

        // Map known slugs between TR & EN
        if (target == "en")
        {
            if (path.StartsWith("/projeler/", StringComparison.OrdinalIgnoreCase))
                return "/en/projects/" + path["/projeler/".Length..];
            if (path.Equals("/projeler", StringComparison.OrdinalIgnoreCase))
                return "/en/projects";
            if (path.Equals("/hakkimda", StringComparison.OrdinalIgnoreCase))
                return "/en/about";
            if (path.Equals("/iletisim", StringComparison.OrdinalIgnoreCase))
                return "/en/contact";
            if (path.Equals("/gizlilik", StringComparison.OrdinalIgnoreCase))
                return "/en/privacy";
        }
        else
        {
            if (path.StartsWith("/projects/", StringComparison.OrdinalIgnoreCase))
                return "/tr/projeler/" + path["/projects/".Length..];
            if (path.Equals("/projects", StringComparison.OrdinalIgnoreCase))
                return "/tr/projeler";
            if (path.Equals("/about", StringComparison.OrdinalIgnoreCase))
                return "/tr/hakkimda";
            if (path.Equals("/contact", StringComparison.OrdinalIgnoreCase))
                return "/tr/iletisim";
            if (path.Equals("/privacy", StringComparison.OrdinalIgnoreCase))
                return "/tr/gizlilik";
        }

        if (!path.StartsWith('/')) path = "/" + path;
        return $"/{target}{path}";
    }

    private static string Normalize(string? lang)
        => string.Equals(lang?.Trim(), "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
}
