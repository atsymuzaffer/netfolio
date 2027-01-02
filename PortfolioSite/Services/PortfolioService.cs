using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Services;

public class PortfolioService : IPortfolioService
{
    private readonly ApplicationDbContext _db;

    public PortfolioService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<SiteProfile?> GetProfileAsync(CancellationToken ct = default)
        => await _db.SiteProfiles.AsNoTracking().FirstOrDefaultAsync(ct);

    public async Task<SiteSetting> GetSettingsAsync(CancellationToken ct = default)
    {
        var existing = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        return existing ?? new SiteSetting();
    }

    public async Task<List<SkillCategory>> GetSkillCategoriesWithSkillsAsync(CancellationToken ct = default)
        => await _db.SkillCategories
            .AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.SortOrder)
            .Include(c => c.Skills.Where(s => s.IsActive && !s.IsDeleted).OrderBy(s => s.SortOrder))
            .ToListAsync(ct);

    public async Task<List<Skill>> GetSkillsByCategoryAsync(CancellationToken ct = default)
        => await _db.Skills
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .Include(s => s.Category)
            .ToListAsync(ct);

    public async Task<List<Experience>> GetExperiencesAsync(CancellationToken ct = default)
        => await _db.Experiences
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.SortOrder)
            .ThenByDescending(e => e.StartDate)
            .ToListAsync(ct);

    public async Task<List<Project>> GetFeaturedProjectsAsync(CancellationToken ct = default)
        => await _db.Projects
            .AsNoTracking()
            .Where(p => p.IsActive && !p.IsDraft && p.IsFeatured)
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.Year)
            .Include(p => p.Images.Where(i => i.IsActive && !i.IsDeleted).OrderBy(i => i.SortOrder))
            .ToListAsync(ct);

    public async Task<List<Project>> GetAllProjectsAsync(CancellationToken ct = default)
        => await _db.Projects
            .AsNoTracking()
            .Where(p => p.IsActive && !p.IsDraft)
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.Year)
            .Include(p => p.Images.Where(i => i.IsActive && !i.IsDeleted).OrderBy(i => i.SortOrder))
            .ToListAsync(ct);

    public async Task<Project?> GetProjectBySlugAsync(string slug, bool includeDrafts = false, CancellationToken ct = default)
    {
        var query = _db.Projects
            .AsNoTracking()
            .Include(p => p.Images.Where(i => i.IsActive && !i.IsDeleted).OrderBy(i => i.SortOrder))
            .Where(p => p.Slug == slug);

        if (!includeDrafts)
            query = query.Where(p => p.IsActive && !p.IsDraft);

        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<(Project? Previous, Project? Next)> GetAdjacentProjectsAsync(int currentId, CancellationToken ct = default)
    {
        var all = await _db.Projects
            .AsNoTracking()
            .Where(p => p.IsActive && !p.IsDraft)
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.Year)
            .ToListAsync(ct);

        if (all.Count <= 1) return (null, null);
        var idx = all.FindIndex(p => p.Id == currentId);
        if (idx < 0) return (null, all.FirstOrDefault());

        var prev = idx > 0 ? all[idx - 1] : all[^1];
        var next = idx < all.Count - 1 ? all[idx + 1] : all[0];
        return (prev, next);
    }

    public async Task<List<Education>> GetEducationsAsync(CancellationToken ct = default)
        => await _db.Educations
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.SortOrder)
            .ThenByDescending(e => e.StartDate)
            .ToListAsync(ct);

    public async Task<List<Certificate>> GetCertificatesAsync(CancellationToken ct = default)
        => await _db.Certificates
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenByDescending(c => c.IssuedDate)
            .ToListAsync(ct);

    public async Task<List<CommunityEvent>> GetEventsAsync(bool featuredOnly = false, CancellationToken ct = default)
    {
        var query = _db.CommunityEvents
            .AsNoTracking()
            .Where(e => e.IsActive);

        if (featuredOnly)
            query = query.Where(e => e.IsFeatured);

        return await query
            .OrderBy(e => e.SortOrder)
            .ThenByDescending(e => e.EventDate)
            .ToListAsync(ct);
    }

    public async Task<List<SocialLink>> GetSocialLinksAsync(CancellationToken ct = default)
        => await _db.SocialLinks
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.SortOrder)
            .ToListAsync(ct);

    public async Task<List<BlogPost>> GetPublishedBlogPostsAsync(int count = 3, CancellationToken ct = default)
        => await _db.BlogPosts
            .AsNoTracking()
            .Where(b => b.IsActive && b.IsPublished)
            .OrderByDescending(b => b.PublishedAt)
            .Take(count)
            .ToListAsync(ct);

    public async Task<string> IncrementCvDownloadAsync(string lang = "tr", CancellationToken ct = default)
    {
        var profile = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
        if (profile == null) return string.Empty;
        profile.CvDownloadCount++;
        await _db.SaveChangesAsync(ct);

        if (string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(profile.CvFilePathEn))
            return profile.CvFilePathEn;
        return profile.CvFilePath ?? profile.CvFilePathEn ?? string.Empty;
    }
}
