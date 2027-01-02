using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Entities;

public class CommunityEvent : BaseEntity
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? TitleEn { get; set; }

    [MaxLength(200)]
    public string? Organization { get; set; }

    [MaxLength(200)]
    public string? OrganizationEn { get; set; }

    [MaxLength(80)]
    public string Category { get; set; } = "Community";

    [MaxLength(80)]
    public string? CategoryEn { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    [MaxLength(200)]
    public string? LocationEn { get; set; }

    public DateTime EventDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }

    [MaxLength(600)]
    public string? Summary { get; set; }

    [MaxLength(600)]
    public string? SummaryEn { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }

    [MaxLength(4000)]
    public string? DescriptionEn { get; set; }

    [MaxLength(500)]
    public string? ImagePath { get; set; }

    [MaxLength(500)]
    public string? ExternalUrl { get; set; }

    public bool IsFeatured { get; set; } = false;
}
