using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;
using PortfolioSite.Interfaces;

namespace PortfolioSite.Services;

public class ContentTransferService : IContentTransferService
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public ContentTransferService(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<ContentTransferBundle> ExportBundleAsync(CancellationToken ct = default)
    {
        var profile = await _db.SiteProfiles.AsNoTracking().FirstOrDefaultAsync(ct);
        var settings = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        var projects = await _db.Projects.AsNoTracking()
            .Include(p => p.Images.Where(i => !i.IsDeleted).OrderBy(i => i.SortOrder))
            .OrderBy(p => p.SortOrder)
            .ToListAsync(ct);
        var experiences = await _db.Experiences.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(ct);
        var educations = await _db.Educations.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(ct);
        var certificates = await _db.Certificates.AsNoTracking().OrderBy(c => c.SortOrder).ToListAsync(ct);
        var categories = await _db.SkillCategories.AsNoTracking()
            .Where(c => !c.IsDeleted)
            .Include(c => c.Skills.Where(s => !s.IsDeleted).OrderBy(s => s.SortOrder))
            .OrderBy(c => c.SortOrder)
            .ToListAsync(ct);
        var events = await _db.CommunityEvents.AsNoTracking().OrderBy(e => e.SortOrder).ToListAsync(ct);
        var socials = await _db.SocialLinks.AsNoTracking().OrderBy(s => s.SortOrder).ToListAsync(ct);

        var media = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddMedia(string? path)
        {
            if (!string.IsNullOrWhiteSpace(path) && path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
                media.Add(path.Trim());
        }

        if (profile != null)
        {
            AddMedia(profile.ProfileImagePath);
            AddMedia(profile.CvFilePath);
            AddMedia(profile.CvFilePathEn);
            AddMedia(profile.LogoPath);
            AddMedia(profile.FaviconPath);
        }
        if (settings != null) AddMedia(settings.OgImagePath);

        var projectDtos = projects.Select(p =>
        {
            AddMedia(p.CoverImagePath);
            AddMedia(p.VideoPosterPath);
            var imgs = p.Images.Select(i =>
            {
                AddMedia(i.ImagePath);
                return new ProjectImage
                {
                    ImagePath = i.ImagePath,
                    Caption = i.Caption,
                    CaptionEn = i.CaptionEn,
                    IsCover = i.IsCover,
                    SortOrder = i.SortOrder,
                    IsActive = i.IsActive
                };
            }).ToList();
            p.Images = new List<ProjectImage>();
            return new ProjectTransferDto { Project = p, Images = imgs };
        }).ToList();

        foreach (var e in educations) AddMedia(e.LogoPath);
        foreach (var c in certificates) AddMedia(c.ImagePath);
        foreach (var ev in events) AddMedia(ev.ImagePath);

        var catDtos = categories.Select(c =>
        {
            var skills = c.Skills.Select(s => new Skill
            {
                Name = s.Name,
                NameEn = s.NameEn,
                Description = s.Description,
                DescriptionEn = s.DescriptionEn,
                Level = s.Level,
                IsFeatured = s.IsFeatured,
                SortOrder = s.SortOrder,
                IsActive = s.IsActive
            }).ToList();
            c.Skills = new List<Skill>();
            return new SkillCategoryTransferDto { Category = c, Skills = skills };
        }).ToList();

        return new ContentTransferBundle
        {
            ExportedAtUtc = DateTime.UtcNow,
            Profile = profile,
            Settings = settings,
            Projects = projectDtos,
            Experiences = experiences,
            Educations = educations,
            Certificates = certificates,
            SkillCategories = catDtos,
            CommunityEvents = events,
            SocialLinks = socials,
            MediaPaths = media.OrderBy(x => x).ToList()
        };
    }

    public async Task<ContentTransferReport> ImportBundleAsync(ContentTransferBundle bundle, bool dryRun, CancellationToken ct = default)
    {
        var report = new ContentTransferReport { DryRun = dryRun };

        // Helper: fill only when target is null/empty and source has value
        bool FillIfEmpty(string? current, string? incoming, Action<string?> apply, string label)
        {
            if (string.IsNullOrWhiteSpace(current) && !string.IsNullOrWhiteSpace(incoming))
            {
                apply(incoming);
                report.Actions.Add($"[Zenginleştir] {label}");
                return true;
            }
            return false;
        }

        // 1. Check referenced media existence in wwwroot
        foreach (var mp in bundle.MediaPaths.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var rel = mp.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);
            var full = Path.Combine(_env.WebRootPath, rel);
            if (!File.Exists(full))
                report.MissingMediaFiles.Add(mp);
        }

        // 2. SiteProfile — non-destructive: ONLY fill missing V2/EN fields
        if (bundle.Profile != null)
        {
            var target = await _db.SiteProfiles.FirstOrDefaultAsync(ct);
            if (target != null)
            {
                var src = bundle.Profile;
                int changes = 0;
                if (FillIfEmpty(target.TitleEn, src.TitleEn, v => target.TitleEn = v, "Profil.TitleEn")) changes++;
                if (FillIfEmpty(target.RolesTr, src.RolesTr, v => target.RolesTr = v, "Profil.RolesTr")) changes++;
                if (FillIfEmpty(target.RolesEn, src.RolesEn, v => target.RolesEn = v, "Profil.RolesEn")) changes++;
                if (FillIfEmpty(target.ShortBioEn, src.ShortBioEn, v => target.ShortBioEn = v, "Profil.ShortBioEn")) changes++;
                if (FillIfEmpty(target.AboutTextEn, src.AboutTextEn, v => target.AboutTextEn = v, "Profil.AboutTextEn")) changes++;
                if (FillIfEmpty(target.LocationEn, src.LocationEn, v => target.LocationEn = v, "Profil.LocationEn")) changes++;
                if (FillIfEmpty(target.HeroBadgeTextEn, src.HeroBadgeTextEn, v => target.HeroBadgeTextEn = v, "Profil.HeroBadgeTextEn")) changes++;
                if (FillIfEmpty(target.CvFilePathEn, src.CvFilePathEn, v => target.CvFilePathEn = v, "Profil.CvFilePathEn")) changes++;
                if (FillIfEmpty(target.SpecializationLabelEn, src.SpecializationLabelEn, v => target.SpecializationLabelEn = v, "Profil.SpecializationLabelEn")) changes++;
                if (FillIfEmpty(target.SpecializationEn, src.SpecializationEn, v => target.SpecializationEn = v, "Profil.SpecializationEn")) changes++;
                if (FillIfEmpty(target.FocusAreaLabelEn, src.FocusAreaLabelEn, v => target.FocusAreaLabelEn = v, "Profil.FocusAreaLabelEn")) changes++;
                if (FillIfEmpty(target.FocusAreaEn, src.FocusAreaEn, v => target.FocusAreaEn = v, "Profil.FocusAreaEn")) changes++;
                if (FillIfEmpty(target.PrimaryTechsLabelEn, src.PrimaryTechsLabelEn, v => target.PrimaryTechsLabelEn = v, "Profil.PrimaryTechsLabelEn")) changes++;
                if (FillIfEmpty(target.PrimaryTechsEn, src.PrimaryTechsEn, v => target.PrimaryTechsEn = v, "Profil.PrimaryTechsEn")) changes++;
                if (FillIfEmpty(target.DatabaseSkillsLabelEn, src.DatabaseSkillsLabelEn, v => target.DatabaseSkillsLabelEn = v, "Profil.DatabaseSkillsLabelEn")) changes++;
                if (FillIfEmpty(target.DatabaseSkillsEn, src.DatabaseSkillsEn, v => target.DatabaseSkillsEn = v, "Profil.DatabaseSkillsEn")) changes++;
                if (FillIfEmpty(target.BusinessProcessesLabelEn, src.BusinessProcessesLabelEn, v => target.BusinessProcessesLabelEn = v, "Profil.BusinessProcessesLabelEn")) changes++;
                if (FillIfEmpty(target.BusinessProcessesEn, src.BusinessProcessesEn, v => target.BusinessProcessesEn = v, "Profil.BusinessProcessesEn")) changes++;
                if (FillIfEmpty(target.MetaDescriptionEn, src.MetaDescriptionEn, v => target.MetaDescriptionEn = v, "Profil.MetaDescriptionEn")) changes++;

                if (changes > 0)
                {
                    target.UpdatedAt = DateTime.UtcNow;
                    report.EnrichedCount++;
                }
                else report.SkippedCount++;
            }
        }

        // 3. SiteSettings — create if missing, never overwrite existing
        if (bundle.Settings != null && !await _db.SiteSettings.AnyAsync(ct))
        {
            var s = bundle.Settings;
            _db.SiteSettings.Add(new SiteSetting
            {
                SiteName = s.SiteName,
                TitleSuffixTr = s.TitleSuffixTr,
                TitleSuffixEn = s.TitleSuffixEn,
                DefaultMetaDescriptionTr = s.DefaultMetaDescriptionTr,
                DefaultMetaDescriptionEn = s.DefaultMetaDescriptionEn,
                CanonicalBaseUrl = s.CanonicalBaseUrl,
                OgImagePath = s.OgImagePath,
                FooterNoteTr = s.FooterNoteTr,
                FooterNoteEn = s.FooterNoteEn,
                RobotsExtraRules = s.RobotsExtraRules,
                AnalyticsEnabled = s.AnalyticsEnabled,
                AnalyticsRetentionDays = s.AnalyticsRetentionDays,
                RequireAnalyticsConsent = s.RequireAnalyticsConsent,
                ContactRateLimitEnabled = s.ContactRateLimitEnabled,
                UpdatedAt = DateTime.UtcNow
            });
            report.InsertedCount++;
            report.Actions.Add("[Ekle] SiteSettings (varsayılan V2 ayarları)");
        }

        // 4. Projects (match by Slug) + Gallery Images (match by ImagePath)
        var existingProjects = await _db.Projects.IgnoreQueryFilters()
            .Include(p => p.Images)
            .ToListAsync(ct);

        foreach (var dto in bundle.Projects)
        {
            var src = dto.Project;
            if (string.IsNullOrWhiteSpace(src.Slug)) continue;

            var existing = existingProjects.FirstOrDefault(p => string.Equals(p.Slug, src.Slug, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                var created = new Project
                {
                    Name = src.Name,
                    NameEn = src.NameEn,
                    Slug = src.Slug,
                    Summary = src.Summary,
                    SummaryEn = src.SummaryEn,
                    Description = src.Description,
                    DescriptionEn = src.DescriptionEn,
                    ProblemStatement = src.ProblemStatement,
                    ProblemStatementEn = src.ProblemStatementEn,
                    Solution = src.Solution,
                    SolutionEn = src.SolutionEn,
                    MyRole = src.MyRole,
                    MyRoleEn = src.MyRoleEn,
                    TechDetails = src.TechDetails,
                    TechDetailsEn = src.TechDetailsEn,
                    Category = src.Category,
                    CategoryEn = src.CategoryEn,
                    Year = src.Year,
                    CoverImagePath = src.CoverImagePath,
                    VideoUrl = src.VideoUrl,
                    VideoPosterPath = src.VideoPosterPath,
                    GitHubUrl = src.GitHubUrl,
                    LiveUrl = src.LiveUrl,
                    LiveUrlLabel = src.LiveUrlLabel,
                    LiveUrlLabelEn = src.LiveUrlLabelEn,
                    SecondaryUrl = src.SecondaryUrl,
                    SecondaryUrlLabel = src.SecondaryUrlLabel,
                    SecondaryUrlLabelEn = src.SecondaryUrlLabelEn,
                    Technologies = src.Technologies,
                    Status = src.Status,
                    IsFeatured = src.IsFeatured,
                    IsDraft = src.IsDraft,
                    SortOrder = src.SortOrder,
                    IsActive = src.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                foreach (var img in dto.Images)
                {
                    created.Images.Add(new ProjectImage
                    {
                        ImagePath = img.ImagePath,
                        Caption = img.Caption,
                        CaptionEn = img.CaptionEn,
                        IsCover = img.IsCover,
                        SortOrder = img.SortOrder,
                        IsActive = true
                    });
                }
                _db.Projects.Add(created);
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Proje: {src.Name} (/{src.Slug}, {dto.Images.Count} galeri görseli)");
            }
            else
            {
                int changes = 0;
                if (FillIfEmpty(existing.NameEn, src.NameEn, v => existing.NameEn = v, $"Proje({src.Slug}).NameEn")) changes++;
                if (FillIfEmpty(existing.SummaryEn, src.SummaryEn, v => existing.SummaryEn = v, $"Proje({src.Slug}).SummaryEn")) changes++;
                if (FillIfEmpty(existing.DescriptionEn, src.DescriptionEn, v => existing.DescriptionEn = v, $"Proje({src.Slug}).DescriptionEn")) changes++;
                if (FillIfEmpty(existing.ProblemStatementEn, src.ProblemStatementEn, v => existing.ProblemStatementEn = v, $"Proje({src.Slug}).ProblemStatementEn")) changes++;
                if (FillIfEmpty(existing.SolutionEn, src.SolutionEn, v => existing.SolutionEn = v, $"Proje({src.Slug}).SolutionEn")) changes++;
                if (FillIfEmpty(existing.MyRoleEn, src.MyRoleEn, v => existing.MyRoleEn = v, $"Proje({src.Slug}).MyRoleEn")) changes++;
                if (FillIfEmpty(existing.TechDetailsEn, src.TechDetailsEn, v => existing.TechDetailsEn = v, $"Proje({src.Slug}).TechDetailsEn")) changes++;
                if (FillIfEmpty(existing.Category, src.Category, v => existing.Category = v, $"Proje({src.Slug}).Category")) changes++;
                if (FillIfEmpty(existing.CategoryEn, src.CategoryEn, v => existing.CategoryEn = v, $"Proje({src.Slug}).CategoryEn")) changes++;
                if (!existing.Year.HasValue && src.Year.HasValue) { existing.Year = src.Year; changes++; report.Actions.Add($"[Zenginleştir] Proje({src.Slug}).Year"); }
                if (FillIfEmpty(existing.VideoUrl, src.VideoUrl, v => existing.VideoUrl = v, $"Proje({src.Slug}).VideoUrl")) changes++;
                if (FillIfEmpty(existing.VideoPosterPath, src.VideoPosterPath, v => existing.VideoPosterPath = v, $"Proje({src.Slug}).VideoPosterPath")) changes++;
                if (FillIfEmpty(existing.LiveUrlLabel, src.LiveUrlLabel, v => existing.LiveUrlLabel = v, $"Proje({src.Slug}).LiveUrlLabel")) changes++;
                if (FillIfEmpty(existing.LiveUrlLabelEn, src.LiveUrlLabelEn, v => existing.LiveUrlLabelEn = v, $"Proje({src.Slug}).LiveUrlLabelEn")) changes++;
                if (FillIfEmpty(existing.SecondaryUrl, src.SecondaryUrl, v => existing.SecondaryUrl = v, $"Proje({src.Slug}).SecondaryUrl")) changes++;
                if (FillIfEmpty(existing.SecondaryUrlLabel, src.SecondaryUrlLabel, v => existing.SecondaryUrlLabel = v, $"Proje({src.Slug}).SecondaryUrlLabel")) changes++;
                if (FillIfEmpty(existing.SecondaryUrlLabelEn, src.SecondaryUrlLabelEn, v => existing.SecondaryUrlLabelEn = v, $"Proje({src.Slug}).SecondaryUrlLabelEn")) changes++;

                foreach (var img in dto.Images)
                {
                    if (!existing.Images.Any(i => string.Equals(i.ImagePath, img.ImagePath, StringComparison.OrdinalIgnoreCase)))
                    {
                        existing.Images.Add(new ProjectImage
                        {
                            ImagePath = img.ImagePath,
                            Caption = img.Caption,
                            CaptionEn = img.CaptionEn,
                            IsCover = img.IsCover,
                            SortOrder = img.SortOrder,
                            IsActive = true
                        });
                        changes++;
                        report.Actions.Add($"[Ekle] Galeri({src.Slug}): {img.ImagePath}");
                    }
                }

                if (changes > 0)
                {
                    existing.UpdatedAt = DateTime.UtcNow;
                    report.EnrichedCount++;
                }
                else report.SkippedCount++;
            }
        }

        // 5. Experiences (match by Company + StartDate Year/Month)
        var existingExp = await _db.Experiences.IgnoreQueryFilters().ToListAsync(ct);
        foreach (var src in bundle.Experiences)
        {
            var match = existingExp.FirstOrDefault(e =>
                string.Equals(e.Company, src.Company, StringComparison.OrdinalIgnoreCase) &&
                e.StartDate.Year == src.StartDate.Year &&
                e.StartDate.Month == src.StartDate.Month);

            if (match == null)
            {
                _db.Experiences.Add(new Experience
                {
                    Position = src.Position, PositionEn = src.PositionEn,
                    Company = src.Company, HideCompanyName = src.HideCompanyName,
                    Location = src.Location, LocationEn = src.LocationEn,
                    EmploymentType = src.EmploymentType, EmploymentTypeEn = src.EmploymentTypeEn,
                    StartDate = src.StartDate, EndDate = src.EndDate, IsCurrentJob = src.IsCurrentJob,
                    Description = src.Description, DescriptionEn = src.DescriptionEn,
                    Technologies = src.Technologies, SortOrder = src.SortOrder, IsActive = src.IsActive
                });
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Deneyim: {src.Company} — {src.Position}");
            }
            else
            {
                int ch = 0;
                if (FillIfEmpty(match.PositionEn, src.PositionEn, v => match.PositionEn = v, $"Deneyim({src.Company}).PositionEn")) ch++;
                if (FillIfEmpty(match.LocationEn, src.LocationEn, v => match.LocationEn = v, $"Deneyim({src.Company}).LocationEn")) ch++;
                if (FillIfEmpty(match.EmploymentTypeEn, src.EmploymentTypeEn, v => match.EmploymentTypeEn = v, $"Deneyim({src.Company}).EmploymentTypeEn")) ch++;
                if (FillIfEmpty(match.DescriptionEn, src.DescriptionEn, v => match.DescriptionEn = v, $"Deneyim({src.Company}).DescriptionEn")) ch++;
                if (ch > 0) report.EnrichedCount++; else report.SkippedCount++;
            }
        }

        // 6. Educations (match by School + Department; NEVER force ShowGpa=true)
        var existingEdu = await _db.Educations.IgnoreQueryFilters().ToListAsync(ct);
        foreach (var src in bundle.Educations)
        {
            var match = existingEdu.FirstOrDefault(e =>
                string.Equals(e.School, src.School, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.Department, src.Department, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                _db.Educations.Add(new Education
                {
                    School = src.School, SchoolEn = src.SchoolEn,
                    Department = src.Department, DepartmentEn = src.DepartmentEn,
                    Degree = src.Degree, DegreeEn = src.DegreeEn,
                    StartDate = src.StartDate, EndDate = src.EndDate, IsCurrent = src.IsCurrent,
                    Description = src.Description, DescriptionEn = src.DescriptionEn,
                    LogoPath = src.LogoPath, ShowGpa = false, SortOrder = src.SortOrder, IsActive = src.IsActive
                });
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Eğitim: {src.School} — {src.Department}");
            }
            else
            {
                int ch = 0;
                if (FillIfEmpty(match.SchoolEn, src.SchoolEn, v => match.SchoolEn = v, $"Eğitim({src.School}).SchoolEn")) ch++;
                if (FillIfEmpty(match.DepartmentEn, src.DepartmentEn, v => match.DepartmentEn = v, $"Eğitim({src.School}).DepartmentEn")) ch++;
                if (FillIfEmpty(match.DegreeEn, src.DegreeEn, v => match.DegreeEn = v, $"Eğitim({src.School}).DegreeEn")) ch++;
                if (FillIfEmpty(match.DescriptionEn, src.DescriptionEn, v => match.DescriptionEn = v, $"Eğitim({src.School}).DescriptionEn")) ch++;
                if (ch > 0) report.EnrichedCount++; else report.SkippedCount++;
            }
        }

        // 7. Certificates (match by Name)
        var existingCerts = await _db.Certificates.IgnoreQueryFilters().ToListAsync(ct);
        foreach (var src in bundle.Certificates)
        {
            var match = existingCerts.FirstOrDefault(c => string.Equals(c.Name, src.Name, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                _db.Certificates.Add(new Certificate
                {
                    Name = src.Name, NameEn = src.NameEn,
                    IssuingOrganization = src.IssuingOrganization, IssuingOrganizationEn = src.IssuingOrganizationEn,
                    IssuedDate = src.IssuedDate, ExpiryDate = src.ExpiryDate,
                    CredentialId = src.CredentialId, VerificationUrl = src.VerificationUrl,
                    ImagePath = src.ImagePath, RelatedSkills = src.RelatedSkills,
                    IsFeatured = src.IsFeatured, SortOrder = src.SortOrder, IsActive = src.IsActive
                });
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Sertifika: {src.Name}");
            }
            else
            {
                int ch = 0;
                if (FillIfEmpty(match.NameEn, src.NameEn, v => match.NameEn = v, $"Sertifika({src.Name}).NameEn")) ch++;
                if (FillIfEmpty(match.IssuingOrganizationEn, src.IssuingOrganizationEn, v => match.IssuingOrganizationEn = v, $"Sertifika({src.Name}).IssuingOrganizationEn")) ch++;
                if (ch > 0) report.EnrichedCount++; else report.SkippedCount++;
            }
        }

        // 8. SkillCategories & Skills (match by Category Name, then Skill Name)
        var existingCats = await _db.SkillCategories.IgnoreQueryFilters().Include(c => c.Skills).ToListAsync(ct);
        foreach (var dto in bundle.SkillCategories)
        {
            var cat = existingCats.FirstOrDefault(c => string.Equals(c.Name, dto.Category.Name, StringComparison.OrdinalIgnoreCase));
            if (cat == null)
            {
                cat = new SkillCategory
                {
                    Name = dto.Category.Name,
                    NameEn = dto.Category.NameEn,
                    IconKey = dto.Category.IconKey,
                    SortOrder = dto.Category.SortOrder,
                    IsActive = true
                };
                _db.SkillCategories.Add(cat);
                existingCats.Add(cat);
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Yetkinlik Kategorisi: {cat.Name}");
            }
            else if (FillIfEmpty(cat.NameEn, dto.Category.NameEn, v => cat.NameEn = v, $"Kategori({cat.Name}).NameEn"))
            {
                report.EnrichedCount++;
            }

            foreach (var sk in dto.Skills)
            {
                var exSkill = cat.Skills.FirstOrDefault(s => string.Equals(s.Name, sk.Name, StringComparison.OrdinalIgnoreCase));
                if (exSkill == null)
                {
                    cat.Skills.Add(new Skill
                    {
                        Name = sk.Name, NameEn = sk.NameEn,
                        Description = sk.Description, DescriptionEn = sk.DescriptionEn,
                        Level = sk.Level, IsFeatured = sk.IsFeatured,
                        SortOrder = sk.SortOrder, IsActive = sk.IsActive
                    });
                    report.InsertedCount++;
                    report.Actions.Add($"[Ekle] Yetkinlik: {sk.Name}");
                }
                else
                {
                    int ch = 0;
                    if (FillIfEmpty(exSkill.NameEn, sk.NameEn, v => exSkill.NameEn = v, $"Yetkinlik({sk.Name}).NameEn")) ch++;
                    if (FillIfEmpty(exSkill.DescriptionEn, sk.DescriptionEn, v => exSkill.DescriptionEn = v, $"Yetkinlik({sk.Name}).DescriptionEn")) ch++;
                    if (ch > 0) report.EnrichedCount++; else report.SkippedCount++;
                }
            }
        }

        // 9. CommunityEvents (match by Title + EventDate.Year)
        var existingEvents = await _db.CommunityEvents.IgnoreQueryFilters().ToListAsync(ct);
        foreach (var src in bundle.CommunityEvents)
        {
            var match = existingEvents.FirstOrDefault(e =>
                string.Equals(e.Title, src.Title, StringComparison.OrdinalIgnoreCase) &&
                e.EventDate.Year == src.EventDate.Year);

            if (match == null)
            {
                _db.CommunityEvents.Add(new CommunityEvent
                {
                    Title = src.Title, TitleEn = src.TitleEn,
                    Organization = src.Organization, OrganizationEn = src.OrganizationEn,
                    Category = src.Category, CategoryEn = src.CategoryEn,
                    Location = src.Location, LocationEn = src.LocationEn,
                    EventDate = src.EventDate, EndDate = src.EndDate,
                    Summary = src.Summary, SummaryEn = src.SummaryEn,
                    Description = src.Description, DescriptionEn = src.DescriptionEn,
                    ImagePath = src.ImagePath, ExternalUrl = src.ExternalUrl,
                    IsFeatured = src.IsFeatured, SortOrder = src.SortOrder, IsActive = src.IsActive
                });
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Etkinlik: {src.Title}");
            }
            else report.SkippedCount++;
        }

        // 10. SocialLinks (match by Url)
        var existingSocials = await _db.SocialLinks.IgnoreQueryFilters().ToListAsync(ct);
        foreach (var src in bundle.SocialLinks)
        {
            if (!existingSocials.Any(s => string.Equals(s.Url, src.Url, StringComparison.OrdinalIgnoreCase)))
            {
                _db.SocialLinks.Add(new SocialLink
                {
                    Platform = src.Platform,
                    DisplayName = src.DisplayName,
                    Url = src.Url,
                    OpenInNewTab = src.OpenInNewTab,
                    SortOrder = src.SortOrder,
                    IsActive = src.IsActive
                });
                report.InsertedCount++;
                report.Actions.Add($"[Ekle] Sosyal Bağlantı: {src.DisplayName}");
            }
            else report.SkippedCount++;
        }

        if (!dryRun && (report.InsertedCount > 0 || report.EnrichedCount > 0))
            await _db.SaveChangesAsync(ct);

        return report;
    }
}
