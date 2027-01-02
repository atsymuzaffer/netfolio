using System.ComponentModel.DataAnnotations;

namespace PortfolioSite.Entities;

public class Education : BaseEntity
{
    [Required, MaxLength(200)]
    public string School { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? SchoolEn { get; set; }
    
    [MaxLength(200)]
    public string? Department { get; set; }

    [MaxLength(200)]
    public string? DepartmentEn { get; set; }
    
    [MaxLength(100)]
    public string? Degree { get; set; }

    [MaxLength(100)]
    public string? DegreeEn { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; } = false;
    
    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(2000)]
    public string? DescriptionEn { get; set; }

    [MaxLength(40)]
    public string? Gpa { get; set; }

    public bool ShowGpa { get; set; } = false;
    
    [MaxLength(500)]
    public string? LogoPath { get; set; }
}
