using PortfolioSite.Entities;

namespace PortfolioSite.Interfaces;

public class ContentTransferBundle
{
    public string SchemaVersion { get; set; } = "v2.0";
    public DateTime ExportedAtUtc { get; set; } = DateTime.UtcNow;
    public SiteProfile? Profile { get; set; }
    public SiteSetting? Settings { get; set; }
    public List<ProjectTransferDto> Projects { get; set; } = new();
    public List<Experience> Experiences { get; set; } = new();
    public List<Education> Educations { get; set; } = new();
    public List<Certificate> Certificates { get; set; } = new();
    public List<SkillCategoryTransferDto> SkillCategories { get; set; } = new();
    public List<CommunityEvent> CommunityEvents { get; set; } = new();
    public List<SocialLink> SocialLinks { get; set; } = new();
    public List<string> MediaPaths { get; set; } = new();
}

public class ProjectTransferDto
{
    public Project Project { get; set; } = new();
    public List<ProjectImage> Images { get; set; } = new();
}

public class SkillCategoryTransferDto
{
    public SkillCategory Category { get; set; } = new();
    public List<Skill> Skills { get; set; } = new();
}

public class ContentTransferReport
{
    public bool DryRun { get; set; }
    public int InsertedCount { get; set; }
    public int EnrichedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Actions { get; set; } = new();
    public List<string> MissingMediaFiles { get; set; } = new();
}

public interface IContentTransferService
{
    Task<ContentTransferBundle> ExportBundleAsync(CancellationToken ct = default);
    Task<ContentTransferReport> ImportBundleAsync(ContentTransferBundle bundle, bool dryRun, CancellationToken ct = default);
}
