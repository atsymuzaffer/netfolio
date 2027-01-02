using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Entities;

public class SiteProfile : BaseEntity
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = "Muzaffer Atasoy";
    
    [MaxLength(200)]
    public string Title { get; set; } = "Software Engineer & Backend Developer";

    [MaxLength(200)]
    public string? TitleEn { get; set; }

    [MaxLength(500)]
    public string? RolesTr { get; set; } = "Software Developer|AI & Automation|Game Developer";

    [MaxLength(500)]
    public string? RolesEn { get; set; } = "Software Developer|AI & Automation|Game Developer";
    
    [MaxLength(1000)]
    public string ShortBio { get; set; } = "Kurumsal iş süreçleri, SQL Server ve ASP.NET Core tabanlı sürdürülebilir yüksek performanslı uygulamalar geliştiriyorum.";

    [MaxLength(1000)]
    public string? ShortBioEn { get; set; }
    
    [MaxLength(5000)]
    public string AboutText { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? AboutTextEn { get; set; }
    
    [MaxLength(255)]
    public string? Email { get; set; }
    
    [MaxLength(500)]
    public string? GitHubUrl { get; set; }
    
    [MaxLength(500)]
    public string? LinkedInUrl { get; set; }
    
    [MaxLength(500)]
    public string? WebsiteUrl { get; set; } = "https://example.com";
    
    [MaxLength(500)]
    public string? ProfileImagePath { get; set; }
    
    [MaxLength(500)]
    public string? CvFilePath { get; set; }

    [MaxLength(500)]
    public string? CvFilePathEn { get; set; }
    
    [MaxLength(500)]
    public string? FaviconPath { get; set; }
    
    [MaxLength(500)]
    public string? LogoPath { get; set; }
    
    public int CvDownloadCount { get; set; } = 0;
    
    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(200)]
    public string? LocationEn { get; set; }
    
    [MaxLength(100)]
    public string? SpecializationLabel { get; set; } = "Uzmanlık";

    [MaxLength(100)]
    public string? SpecializationLabelEn { get; set; }
    
    [MaxLength(200)]
    public string? Specialization { get; set; } = "SQL Server / C#";

    [MaxLength(200)]
    public string? SpecializationEn { get; set; }
    
    [MaxLength(100)]
    public string? FocusAreaLabel { get; set; } = "Odak Alanı";

    [MaxLength(100)]
    public string? FocusAreaLabelEn { get; set; }
    
    [MaxLength(200)]
    public string? FocusArea { get; set; } = "Backend & Veritabanı Mimarisi";

    [MaxLength(200)]
    public string? FocusAreaEn { get; set; }
    
    [MaxLength(100)]
    public string? PrimaryTechsLabel { get; set; } = "Teknolojiler";

    [MaxLength(100)]
    public string? PrimaryTechsLabelEn { get; set; }
    
    [MaxLength(300)]
    public string? PrimaryTechs { get; set; } = "C#, ASP.NET Core, EF Core, SQL Server";

    [MaxLength(300)]
    public string? PrimaryTechsEn { get; set; }
    
    [MaxLength(100)]
    public string? DatabaseSkillsLabel { get; set; } = "Veritabanı Yetkinliği";

    [MaxLength(100)]
    public string? DatabaseSkillsLabelEn { get; set; }
    
    [MaxLength(300)]
    public string? DatabaseSkills { get; set; } = "T-SQL, Stored Procedure, Trigger, CTE, JSON";

    [MaxLength(300)]
    public string? DatabaseSkillsEn { get; set; }
    
    [MaxLength(100)]
    public string? BusinessProcessesLabel { get; set; } = "Süreçler";

    [MaxLength(100)]
    public string? BusinessProcessesLabelEn { get; set; }
    
    [MaxLength(300)]
    public string? BusinessProcesses { get; set; } = "ERP Entegrasyonu, İş Akışları, Muhasebe";

    [MaxLength(300)]
    public string? BusinessProcessesEn { get; set; }
    
    public bool IsAvailableForWork { get; set; } = true;
    
    [MaxLength(200)]
    public string? HeroBadgeText { get; set; } = "Yeni fırsatlara açık";

    [MaxLength(200)]
    public string? HeroBadgeTextEn { get; set; }
    
    // Hero section stats
    public int? CompletedProjects { get; set; }
    public int? TechnologiesUsed { get; set; }
    public int? CertificatesCount { get; set; }
    public int? YearsOfExperience { get; set; }
    
    [MaxLength(200)]
    public string? MetaDescription { get; set; }

    [MaxLength(200)]
    public string? MetaDescriptionEn { get; set; }
    
    [MaxLength(500)]
    public string? MetaKeywords { get; set; }
}
