using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Entities;

namespace PortfolioSite.Services;

public static class DevDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        if (!config.GetValue<bool>("PortfolioV2:EnableDevSeed"))
            return;

        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));

        // Ensure isolated local dev admin account ONLY when explicitly supplied via configuration (never hardcoded)
        var devEmail = config["PortfolioV2:DevAdminEmail"];
        var devPass = config["PortfolioV2:DevAdminPassword"];
        if (!string.IsNullOrWhiteSpace(devEmail) && !string.IsNullOrWhiteSpace(devPass))
        {
            var existingAdmin = await userManager.FindByEmailAsync(devEmail);
            if (existingAdmin == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = devEmail,
                    Email = devEmail,
                    EmailConfirmed = true,
                    MustChangeCredentials = false
                };
                var res = await userManager.CreateAsync(admin, devPass);
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }
            else if (existingAdmin.MustChangeCredentials)
            {
                existingAdmin.MustChangeCredentials = false;
                await userManager.UpdateAsync(existingAdmin);
            }
        }

        // Seed only when profile still holds placeholder "John Doe" or "contact@example.com"
        var profile = await db.SiteProfiles.FirstOrDefaultAsync();
        if (profile != null && profile.Email == "a_muzafferr@hotmail.com" && await db.Projects.AnyAsync(p => p.Slug == "son-yeniceri"))
            return;

        // 1. SiteSettings
        if (!await db.SiteSettings.AnyAsync())
        {
            db.SiteSettings.Add(new SiteSetting
            {
                SiteName = "Muzaffer Atasoy",
                TitleSuffixTr = "Software Developer · AI & Automation · Game Developer",
                TitleSuffixEn = "Software Developer · AI & Automation · Game Developer",
                DefaultMetaDescriptionTr = "Muzaffer Atasoy — Software Developer, AI & Automation, Game Developer. Kurumsal .NET ve SQL sistemleri, yapay zekâ otomasyonları ve tarayıcı tabanlı 3D oyunlar.",
                DefaultMetaDescriptionEn = "Muzaffer Atasoy — Software Developer, AI & Automation, Game Developer. Enterprise .NET and SQL systems, AI automation platforms, and browser-based 3D games.",
                CanonicalBaseUrl = "https://muzafferatasoy.com",
                OgImagePath = "/uploads/projects/son-yeniceri/hero.webp",
                FooterNoteTr = "İstanbul, Türkiye'den tasarlandı ve geliştirildi.",
                FooterNoteEn = "Designed and engineered in Istanbul, Türkiye.",
                AnalyticsEnabled = true,
                AnalyticsRetentionDays = 180,
                RequireAnalyticsConsent = false,
                ContactRateLimitEnabled = true,
                UpdatedAt = DateTime.UtcNow
            });
        }

        // 2. Profile
        if (profile == null)
        {
            profile = new SiteProfile();
            db.SiteProfiles.Add(profile);
        }

        profile.FullName = "Muzaffer Atasoy";
        profile.Title = "Software Developer · AI & Automation · Game Developer";
        profile.TitleEn = "Software Developer · AI & Automation · Game Developer";
        profile.RolesTr = "Software Developer|AI & Automation|Game Developer";
        profile.RolesEn = "Software Developer|AI & Automation|Game Developer";
        profile.ShortBio = "Kurumsal iş süreçleri, veri odaklı .NET/SQL sistemleri, yapay zekâ otomasyonları ve tarayıcı tabanlı 3D oyunlar geliştiriyorum.";
        profile.ShortBioEn = "I build enterprise .NET & SQL systems, AI-driven automation platforms, and browser-based 3D games.";
        profile.AboutText = "Bartın Üniversitesi Yönetim Bilişim Sistemleri mezunuyum ve Bilgisayar Mühendisliği yandal eğitimi aldım. Acme Holding bünyesinde Logo Netsis ERP, River BPM entegrasyonları, Microsoft SQL Server veri yönetimi, raporlama ve süreç otomasyonları üzerine çalıştım.\n\nKurumsal backend geliştirmenin yanında üretken yapay zekâ ve sosyal medya otomasyon araçları geliştiriyor; Three.js ve TypeScript kullanarak tarayıcı tabanlı 3D aksiyon RPG oyunu Son Yeniçeri'yi inşa ediyorum.";
        profile.AboutTextEn = "I hold a bachelor's degree in Management Information Systems with a minor in Computer Engineering from Bartın University. At Acme Holding, I worked across Logo Netsis ERP, River BPM integrations, Microsoft SQL Server engineering, automated reporting, and internal workflow applications.\n\nAlongside enterprise backend development, I build AI-powered content and automation platforms and develop Son Yeniçeri, a browser-based 3D action RPG built with Three.js and TypeScript.";
        profile.Email = "a_muzafferr@hotmail.com";
        profile.GitHubUrl = "https://github.com/atsymuzaffer";
        profile.LinkedInUrl = "https://linkedin.com/in/atsymuzaffer";
        profile.WebsiteUrl = "https://muzafferatasoy.com";
        profile.ProfileImagePath = "/uploads/profiles/muzaffer-portrait.jpg";
        profile.CvFilePath = "/uploads/cv/muzaffer-atasoy-cv-tr.pdf";
        profile.CvFilePathEn = "/uploads/cv/muzaffer-atasoy-cv-en.pdf";
        profile.Location = "İstanbul, Türkiye";
        profile.LocationEn = "Istanbul, Türkiye";
        profile.SpecializationLabel = "Odak";
        profile.SpecializationLabelEn = "Focus";
        profile.Specialization = ".NET · AI · 3D Web";
        profile.SpecializationEn = ".NET · AI · 3D Web";
        profile.FocusAreaLabel = "Ana Alanlar";
        profile.FocusAreaLabelEn = "Core Disciplines";
        profile.FocusArea = "Kurumsal Backend, Süreç Otomasyonu ve Oyun Geliştirme";
        profile.FocusAreaEn = "Enterprise Backend, Process Automation & Game Development";
        profile.PrimaryTechsLabel = "Çekirdek Yığın";
        profile.PrimaryTechsLabelEn = "Core Stack";
        profile.PrimaryTechs = "C#, .NET, ASP.NET Core, SQL Server, TypeScript, Three.js";
        profile.PrimaryTechsEn = "C#, .NET, ASP.NET Core, SQL Server, TypeScript, Three.js";
        profile.DatabaseSkillsLabel = "Veritabanı & ERP";
        profile.DatabaseSkillsLabelEn = "Data & ERP";
        profile.DatabaseSkills = "T-SQL, Stored Procedure, Trigger, Logo Netsis, River BPM";
        profile.DatabaseSkillsEn = "T-SQL, Stored Procedures, Triggers, Logo Netsis, River BPM";
        profile.BusinessProcessesLabel = "Altyapı & Otomasyon";
        profile.BusinessProcessesLabelEn = "Infra & Automation";
        profile.BusinessProcesses = "Docker, Linux VDS, REST API, Meta API, AI Workflows";
        profile.BusinessProcessesEn = "Docker, Linux VDS, REST API, Meta API, AI Workflows";
        profile.IsAvailableForWork = true;
        profile.HeroBadgeText = "İstanbul, Türkiye · Yeni projelere açık";
        profile.HeroBadgeTextEn = "Istanbul, Türkiye · Open to opportunities";
        profile.MetaDescription = "Muzaffer Atasoy — Software Developer, AI & Automation, Game Developer portföyü.";
        profile.MetaDescriptionEn = "Muzaffer Atasoy — Portfolio of a Software Developer, AI & Automation builder, and Game Developer.";
        profile.UpdatedAt = DateTime.UtcNow;

        // 3. Skill Categories & Skills (replace placeholder seed cleanly only in dev DB)
        var oldSkills = await db.Skills.IgnoreQueryFilters().ToListAsync();
        db.Skills.RemoveRange(oldSkills);
        var oldCats = await db.SkillCategories.IgnoreQueryFilters().ToListAsync();
        db.SkillCategories.RemoveRange(oldCats);
        await db.SaveChangesAsync();

        var catBackend = new SkillCategory { Name = "Backend & API", NameEn = "Backend & API", SortOrder = 1, IsActive = true };
        var catData = new SkillCategory { Name = "Veritabanı & Raporlama", NameEn = "Database & Reporting", SortOrder = 2, IsActive = true };
        var catErp = new SkillCategory { Name = "ERP, BPM & İş Süreçleri", NameEn = "ERP, BPM & Processes", SortOrder = 3, IsActive = true };
        var catAi = new SkillCategory { Name = "Yapay Zekâ & Otomasyon", NameEn = "AI & Automation", SortOrder = 4, IsActive = true };
        var catWeb = new SkillCategory { Name = "Web & Oyun Geliştirme", NameEn = "Web & Game Dev", SortOrder = 5, IsActive = true };
        var catOps = new SkillCategory { Name = "Altyapı & Araçlar", NameEn = "Infrastructure & Tooling", SortOrder = 6, IsActive = true };
        db.SkillCategories.AddRange(catBackend, catData, catErp, catAi, catWeb, catOps);
        await db.SaveChangesAsync();

        Skill MakeSkill(SkillCategory cat, string name, string? nameEn, int order, bool featured = false)
            => new() { SkillCategoryId = cat.Id, Name = name, NameEn = nameEn ?? name, SortOrder = order, IsFeatured = featured, IsActive = true };

        db.Skills.AddRange(
            MakeSkill(catBackend, "C# & .NET", "C# & .NET", 1, true),
            MakeSkill(catBackend, "ASP.NET Core MVC", "ASP.NET Core MVC", 2, true),
            MakeSkill(catBackend, "Entity Framework Core", "Entity Framework Core", 3, true),
            MakeSkill(catBackend, "REST API", "REST API", 4, true),
            MakeSkill(catBackend, "NestJS / Node.js", "NestJS / Node.js", 5),

            MakeSkill(catData, "Microsoft SQL Server", "Microsoft SQL Server", 1, true),
            MakeSkill(catData, "T-SQL, Stored Procedure & Trigger", "T-SQL, Stored Procedures & Triggers", 2, true),
            MakeSkill(catData, "SQL Server Agent Jobs", "SQL Server Agent Jobs", 3),
            MakeSkill(catData, "PostgreSQL & Prisma ORM", "PostgreSQL & Prisma ORM", 4),
            MakeSkill(catData, "Dinamik Excel Raporlama", "Automated Excel Reporting", 5),

            MakeSkill(catErp, "Logo Netsis ERP", "Logo Netsis ERP", 1, true),
            MakeSkill(catErp, "River BPM", "River BPM", 2, true),
            MakeSkill(catErp, "İş Akışı & Onay Otomasyonu", "Workflow & Approval Automation", 3),
            MakeSkill(catErp, "Gereksinim Analizi & Sistem Entegrasyonu", "Requirements Analysis & Integration", 4),

            MakeSkill(catAi, "Yapay Zekâ İçerik & Araç Platformları", "AI Content & Tool Platforms", 1, true),
            MakeSkill(catAi, "Instagram & Meta API Otomasyonu", "Instagram & Meta API Automation", 2, true),
            MakeSkill(catAi, "Otomatik Yorum & DM Akışları", "Automated Comment & DM Flows", 3),
            MakeSkill(catAi, "Agentic AI Geliştirme Akışları", "Agentic AI Development Workflows", 4),

            MakeSkill(catWeb, "JavaScript & TypeScript", "JavaScript & TypeScript", 1, true),
            MakeSkill(catWeb, "Three.js & WebGL", "Three.js & WebGL", 2, true),
            MakeSkill(catWeb, "Oyun Mimarisi (3D Aksiyon RPG)", "Game Architecture (3D Action RPG)", 3, true),
            MakeSkill(catWeb, "React & Next.js", "React & Next.js", 4),

            MakeSkill(catOps, "Docker & Linux VDS", "Docker & Linux VDS", 1, true),
            MakeSkill(catOps, "Caddy & Cloudflare", "Caddy & Cloudflare", 2),
            MakeSkill(catOps, "Git & GitHub", "Git & GitHub", 3),
            MakeSkill(catOps, "Siber Güvenlik Temelleri (Fortinet NSE 1–2)", "Cybersecurity Fundamentals (Fortinet NSE 1–2)", 4)
        );

        // 4. Experiences
        var oldExp = await db.Experiences.IgnoreQueryFilters().ToListAsync();
        db.Experiences.RemoveRange(oldExp);
        await db.SaveChangesAsync();

        db.Experiences.AddRange(
            new Experience
            {
                Position = "Software Developer / ERP & İş Süreçleri Geliştirme Uzmanı",
                PositionEn = "Software Developer / ERP & Business Process Specialist",
                Company = "Acme Holding",
                Location = "İstanbul, Türkiye",
                LocationEn = "Istanbul, Türkiye",
                EmploymentType = "Tam Zamanlı",
                EmploymentTypeEn = "Full-time",
                StartDate = new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Kurumsal iş süreçlerini dijitalleştiren uygulamalar ve otomasyon çözümleri geliştirdim. Logo Netsis ERP ile River BPM entegrasyonu kurarak özel iş akışları, dinamik formlar ve onay süreçleri tasarladım. SQL Server üzerinde Stored Procedure, View, Trigger ve SQL Server Agent Job yapılarıyla yönetim raporları ve e-posta dağıtımlarını otomatikleştirdim.",
                DescriptionEn = "Built internal business applications and process automation across multiple Logo Netsis ERP modules integrated with River BPM. Engineered dynamic forms, multi-stage approvals, and automated SQL/Excel management reports delivered via SQL Server Agent jobs. Contributed to .NET, JavaScript, React, and Docker-based delivery workflows.",
                Technologies = "C#, .NET, ASP.NET Core, SQL Server, T-SQL, Logo Netsis, River BPM, JavaScript, React, Docker, Git",
                SortOrder = 1,
                IsActive = true
            },
            new Experience
            {
                Position = "Yedek Subay — Muhabere (Takım Komutanı)",
                PositionEn = "Reserve Officer — Communications (Platoon Leader)",
                Company = "Türk Silahlı Kuvvetleri",
                Location = "Türkiye",
                LocationEn = "Türkiye",
                EmploymentType = "Zorunlu Askerlik",
                EmploymentTypeEn = "Mandatory Service",
                StartDate = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Muhabere sınıfında takım komutanı olarak görev yaptım. Personel yönetimi, görev planlama, eğitim organizasyonu ve operasyonel koordinasyon süreçlerini yürüttüm.",
                DescriptionEn = "Served as a platoon leader in the communications corps, overseeing personnel management, task planning, training delivery, and operational coordination.",
                Technologies = "Liderlik, Kriz Yönetimi, Operasyon Planlama, Ekip Koordinasyonu",
                SortOrder = 2,
                IsActive = true
            },
            new Experience
            {
                Position = "Software Developer / ERP & İş Süreçleri Uzmanı",
                PositionEn = "Software Developer / ERP & Business Process Specialist",
                Company = "Acme Holding",
                Location = "İstanbul, Türkiye",
                LocationEn = "Istanbul, Türkiye",
                EmploymentType = "Tam Zamanlı",
                EmploymentTypeEn = "Full-time",
                StartDate = new DateTime(2023, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Şirket içi iş akışları ve raporlama sistemleri için SQL tabanlı sorgular, veri işleme yapıları ve uygulama iyileştirmeleri geliştirdim. Son kullanıcı eğitimleri, dokümantasyon ve kurum içi teknik destek süreçlerini üstlendim.",
                DescriptionEn = "Developed SQL queries, workflow enhancements, and reporting tools supporting internal business units. Delivered hands-on end-user training, onboarding support, and process documentation.",
                Technologies = "C#, .NET, ASP.NET MVC, SQL Server, T-SQL, Logo Netsis, River BPM, JavaScript, HTML, CSS",
                SortOrder = 3,
                IsActive = true
            },
            new Experience
            {
                Position = "Yazılım Geliştirme Stajyeri",
                PositionEn = "Software Development Intern",
                Company = "IND Bilişim",
                Location = "İstanbul, Türkiye",
                LocationEn = "Istanbul, Türkiye",
                EmploymentType = "Staj",
                EmploymentTypeEn = "Internship",
                StartDate = new DateTime(2022, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2022, 11, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Java, Spring Boot ve Vue.js teknolojileriyle geliştirilen OMIS projesinde backend ve frontend geliştirme süreçlerine katkı sundum.",
                DescriptionEn = "Contributed to the OMIS web platform using Java, Spring Boot, and Vue.js, gaining hands-on experience across backend APIs and frontend workflows.",
                Technologies = "Java, Spring Boot, Vue.js",
                SortOrder = 4,
                IsActive = true
            },
            new Experience
            {
                Position = "Yazılım Geliştirme Stajyeri",
                PositionEn = "Software Development Intern",
                Company = "UBİT Bilgi Teknolojileri",
                Location = "İstanbul, Türkiye",
                LocationEn = "Istanbul, Türkiye",
                EmploymentType = "Staj",
                EmploymentTypeEn = "Internship",
                StartDate = new DateTime(2020, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2020, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "PHP ve Laravel tabanlı web uygulamalarının geliştirilmesi ve mevcut backend akışlarının incelenmesi süreçlerinde görev aldım.",
                DescriptionEn = "Assisted in developing and analyzing PHP and Laravel web applications within an MVC architecture.",
                Technologies = "PHP, Laravel, MVC",
                SortOrder = 5,
                IsActive = true
            }
        );

        // 5. Educations (ShowGpa = false by default per user rule!)
        var oldEdu = await db.Educations.IgnoreQueryFilters().ToListAsync();
        db.Educations.RemoveRange(oldEdu);
        await db.SaveChangesAsync();

        db.Educations.AddRange(
            new Education
            {
                School = "Bartın Üniversitesi",
                SchoolEn = "Bartın University",
                Department = "Yönetim Bilişim Sistemleri",
                DepartmentEn = "Management Information Systems",
                Degree = "Lisans",
                DegreeEn = "Bachelor's Degree",
                StartDate = new DateTime(2017, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2022, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Bir yıllık İngilizce hazırlık programını tamamladım. Öğrenci Konseyi Yönetim Kurulu'nda 2 yıl görev aldım ve Portekiz'de Erasmus+ Avrupa gönüllülük projesine katıldım.",
                DescriptionEn = "Completed a one-year English preparatory program. Served on the Student Council Board for two years and participated in an Erasmus+ volunteering project in Portugal.",
                Gpa = null,
                ShowGpa = false,
                SortOrder = 1,
                IsActive = true
            },
            new Education
            {
                School = "Bartın Üniversitesi",
                SchoolEn = "Bartın University",
                Department = "Bilgisayar Mühendisliği",
                DepartmentEn = "Computer Engineering",
                Degree = "Yandal (Yüksek Onur)",
                DegreeEn = "Minor (High Honors)",
                StartDate = new DateTime(2020, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2022, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "Programlama, veri yapıları ve bilgisayar bilimleri temelleri üzerine yüksek onur derecesiyle yandal eğitimi tamamladım.",
                DescriptionEn = "Completed a Computer Engineering minor with High Honors, strengthening foundations in programming and software engineering.",
                Gpa = null,
                ShowGpa = false,
                SortOrder = 2,
                IsActive = true
            },
            new Education
            {
                School = "Üsküdar Üniversitesi",
                SchoolEn = "Üsküdar University",
                Department = "Web ve Mobil Programlama",
                DepartmentEn = "Web and Mobile Programming",
                Degree = "Nitelikli Bilişim Uzmanı",
                DegreeEn = "IT Specialist Training",
                StartDate = new DateTime(2022, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                EndDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Description = "C#, SQL, JavaScript, .NET, .NET Core, ASP.NET MVC, OOP, N-Tier Architecture, HTML, CSS ve Bootstrap üzerine uygulamalı uzmanlık eğitimi.",
                DescriptionEn = "Hands-on specialization covering C#, SQL, JavaScript, .NET Core, ASP.NET MVC, OOP, N-Tier Architecture, HTML, CSS, and Bootstrap.",
                ShowGpa = false,
                SortOrder = 3,
                IsActive = true
            }
        );

        // 6. Certificates (All 8 verified live certificates)
        var oldCerts = await db.Certificates.IgnoreQueryFilters().ToListAsync();
        db.Certificates.RemoveRange(oldCerts);
        await db.SaveChangesAsync();

        db.Certificates.AddRange(
            new Certificate
            {
                Name = "Fortinet NSE 1 Certified in Cybersecurity",
                NameEn = "Fortinet NSE 1 Certified in Cybersecurity",
                IssuingOrganization = "Fortinet Training Institute",
                IssuingOrganizationEn = "Fortinet Training Institute",
                IssuedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ExpiryDate = new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://www.credly.com/earner/earned/badge/12eb6a66-0281-45cb-b23d-3ba436fbb175",
                ImagePath = "/uploads/certificates/fortinet-nse1.png",
                IsFeatured = true, SortOrder = 1, IsActive = true
            },
            new Certificate
            {
                Name = "Fortinet NSE 2 Certified in Cybersecurity",
                NameEn = "Fortinet NSE 2 Certified in Cybersecurity",
                IssuingOrganization = "Fortinet",
                IssuingOrganizationEn = "Fortinet",
                IssuedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ExpiryDate = new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://www.credly.com/earner/earned/badge/81e9027a-74d2-477c-ac39-22aa5dd35fea",
                ImagePath = "/uploads/certificates/fortinet-nse2.png",
                IsFeatured = true, SortOrder = 2, IsActive = true
            },
            new Certificate
            {
                Name = "Cybersecurity and Cloud Fundamentals 1.0",
                NameEn = "Cybersecurity and Cloud Fundamentals 1.0",
                IssuingOrganization = "Fortinet Training Institute",
                IssuingOrganizationEn = "Fortinet Training Institute",
                IssuedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ExpiryDate = new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://www.credly.com/earner/earned/badge/fb470954-c9fe-46f3-92f6-446b78d5a12b",
                ImagePath = "/uploads/certificates/fortinet-cloud.png",
                IsFeatured = true, SortOrder = 3, IsActive = true
            },
            new Certificate
            {
                Name = "Introduction to the Next Generation Firewall 1.0",
                NameEn = "Introduction to the Next Generation Firewall 1.0",
                IssuingOrganization = "Fortinet",
                IssuingOrganizationEn = "Fortinet",
                IssuedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                ExpiryDate = new DateTime(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://www.credly.com/earner/earned/badge/fb470954-c9fe-46f3-92f6-446b78d5a12b",
                ImagePath = "/uploads/certificates/fortinet-ngfw.png",
                IsFeatured = false, SortOrder = 4, IsActive = true
            },
            new Certificate
            {
                Name = "BTK Akademi C# Eğitimi",
                NameEn = "BTK Academy C# Certification",
                IssuingOrganization = "BTK Akademi",
                IssuingOrganizationEn = "BTK Academy",
                IssuedDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://drive.google.com/file/d/1oprA8cw2QRqflPvrbGtvKcuvVpwk2858/view",
                ImagePath = "/uploads/certificates/btk-csharp.png",
                IsFeatured = true, SortOrder = 5, IsActive = true
            },
            new Certificate
            {
                Name = "BTK Akademi SQL Eğitimi",
                NameEn = "BTK Academy SQL Certification",
                IssuingOrganization = "BTK Akademi",
                IssuingOrganizationEn = "BTK Academy",
                IssuedDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://drive.google.com/file/d/1oaFzCJCrbHmFXFm_gCdUIaA2wmMMe-ku/view",
                ImagePath = "/uploads/certificates/btk-sql.png",
                IsFeatured = true, SortOrder = 6, IsActive = true
            },
            new Certificate
            {
                Name = "Erasmus+ Youthpass Certificate",
                NameEn = "Erasmus+ Youthpass Certificate",
                IssuingOrganization = "European Solidarity Corps for Youth (ESC4Y)",
                IssuingOrganizationEn = "European Solidarity Corps for Youth (ESC4Y)",
                IssuedDate = new DateTime(2021, 8, 1, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://youth.europa.eu/solidarity/validate/7ec32363db_en",
                ImagePath = "/uploads/certificates/erasmus-youthpass.png",
                IsFeatured = true, SortOrder = 7, IsActive = true
            },
            new Certificate
            {
                Name = "Bilgisayar Mühendisliği Yüksek Onur Belgesi",
                NameEn = "Computer Engineering Minor High Honors Certificate",
                IssuingOrganization = "Bartın Üniversitesi",
                IssuingOrganizationEn = "Bartın University",
                IssuedDate = new DateTime(2020, 7, 20, 0, 0, 0, DateTimeKind.Utc),
                VerificationUrl = "https://www.turkiye.gov.tr/ebd?eD=HPT3TF4&eS=2000052168&eT=20.07.2020&eK=8119",
                ImagePath = "/uploads/certificates/bartin-high-honors.png",
                IsFeatured = true, SortOrder = 8, IsActive = true
            }
        );

        // 7. Community Events (Verified real events only — no fabricated Codex/Claude Build Day!)
        if (!await db.CommunityEvents.IgnoreQueryFilters().AnyAsync())
        {
            db.CommunityEvents.AddRange(
                new CommunityEvent
                {
                    Title = "Agentic AI Development Weekend Bootcamp",
                    TitleEn = "Agentic AI Development Weekend Bootcamp",
                    Organization = "ALT+TAB Kuluçka Merkezi",
                    OrganizationEn = "ALT+TAB Incubation Center",
                    Category = "Bootcamp",
                    CategoryEn = "Bootcamp",
                    Location = "İstanbul, Türkiye",
                    LocationEn = "Istanbul, Türkiye",
                    EventDate = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc),
                    Summary = "Planlama, kodlama, test, inceleme ve yayın döngülerini kapsayan yoğun Agentic AI yazılım geliştirme etkinliği.",
                    SummaryEn = "Intensive weekend bootcamp focused on end-to-end agentic AI software engineering workflows from planning to testing and shipping.",
                    ImagePath = "/uploads/events/alttab-agentic-ai-bootcamp.jpg",
                    IsFeatured = true, SortOrder = 1, IsActive = true
                },
                new CommunityEvent
                {
                    Title = "Erasmus+ Avrupa Gönüllülük Projesi",
                    TitleEn = "Erasmus+ International Volunteering Project",
                    Organization = "European Solidarity Corps (ESC4Y)",
                    OrganizationEn = "European Solidarity Corps (ESC4Y)",
                    Category = "Gönüllülük",
                    CategoryEn = "Volunteering",
                    Location = "Barcelos, Portekiz",
                    LocationEn = "Barcelos, Portugal",
                    EventDate = new DateTime(2021, 7, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2021, 8, 15, 0, 0, 0, DateTimeKind.Utc),
                    Summary = "1,5 aylık uluslararası çevre sürdürülebilirliği projesi kapsamında çok kültürlü ekip çalışması ve Youthpass sertifikası.",
                    SummaryEn = "1.5-month environmental sustainability volunteering program fostering multicultural collaboration, certified with Erasmus+ Youthpass.",
                    ExternalUrl = "https://youth.europa.eu/solidarity/validate/7ec32363db_en",
                    IsFeatured = true, SortOrder = 2, IsActive = true
                },
                new CommunityEvent
                {
                    Title = "Öğrenci Konseyi Yönetim Kurulu Üyeliği",
                    TitleEn = "Student Council Board Member",
                    Organization = "Bartın Üniversitesi",
                    OrganizationEn = "Bartın University",
                    Category = "Topluluk & Liderlik",
                    CategoryEn = "Leadership & Community",
                    Location = "Bartın, Türkiye",
                    LocationEn = "Bartın, Türkiye",
                    EventDate = new DateTime(2020, 10, 1, 0, 0, 0, DateTimeKind.Utc),
                    EndDate = new DateTime(2022, 6, 1, 0, 0, 0, DateTimeKind.Utc),
                    Summary = "Öğrenci temsiliyeti, rektörlük ve idari birimlerle koordinasyon ile üniversite konser ve festivallerinin organizasyonu.",
                    SummaryEn = "Represented students, coordinated with university administration, and helped organize campus festivals, concerts, and club activities.",
                    IsFeatured = true, SortOrder = 3, IsActive = true
                }
            );
        }

        // 8. Projects (preserve all 5 existing live slugs + add 3 flagship projects!)
        var oldImages = await db.ProjectImages.ToListAsync();
        db.ProjectImages.RemoveRange(oldImages);
        var oldProjects = await db.Projects.IgnoreQueryFilters().ToListAsync();
        db.Projects.RemoveRange(oldProjects);
        await db.SaveChangesAsync();

        var sonYeniceri = new Project
        {
            Name = "Son Yeniçeri",
            NameEn = "Son Yeniçeri",
            Slug = "son-yeniceri",
            Category = "3D Oyun",
            CategoryEn = "3D Game",
            Year = 2026,
            Summary = "Osmanlı atmosferinde Three.js ve TypeScript ile geliştirdiğim tarayıcı tabanlı 3D aksiyon RPG oyunu.",
            SummaryEn = "A browser-based 3D action RPG set in Ottoman Istanbul, built from scratch with Three.js and TypeScript.",
            Description = "Son Yeniçeri, saray avlusundan başlayıp Yedikule zindanlarına, Gülhane'ye, Kapalıçarşı'ya ve Galata'ya uzanan 9 hikâye bölümüne sahip tarayıcı tabanlı bir 3D aksiyon RPG oyunudur.\n\nKurulum gerektirmeden doğrudan masaüstü tarayıcıda klavye ve fare ile oynanır. Her bölüm arasında Yeniçeri Ocağı'na dönüp ekipman geliştirebilir, boss savaşlarına hazırlanabilir ve ilerlemeni kayıt sistemiyle koruyabilirsin.",
            DescriptionEn = "Son Yeniçeri is a browser-based 3D action RPG featuring 9 story chapters spanning the palace courtyard, Yedikule dungeons, Gülhane, the Grand Bazaar, and Galata.\n\nBuilt to run directly in desktop browsers without installation, it features dynamic dungeons, boss encounters, full Turkish and English voice acting, save persistence, and a hub camp between chapters.",
            ProblemStatement = "İndirme ve kurulum gerektirmeden doğrudan web tarayıcısında atmosferik bir 3D aksiyon RPG deneyimi sunmak.",
            ProblemStatementEn = "Delivering an atmospheric 3D action RPG experience directly inside a web browser with zero downloads or plugins.",
            Solution = "Three.js ve TypeScript üzerine özel sahne yönetimi, dalga/zindan akışı, boss yapay zekâsı, yerel kayıt sistemi ve Türkçe/İngilizce seslendirme mimarisi geliştirdim.",
            SolutionEn = "Engineered custom Three.js and TypeScript scene streaming, wave and dungeon progression, boss encounters, save persistence, and dual-language voiceover playback.",
            MyRole = "Tek geliştirici ve yapımcı — oyun tasarımı, 3D sahne/oynanış programlama, seslendirme entegrasyonu, web sitesi ve yayın altyapısı.",
            MyRoleEn = "Solo developer and creator — game design, 3D gameplay engineering, voiceover integration, launch website, and deployment.",
            TechDetails = "Three.js, TypeScript, Vite, Web Audio API, Local Save System, Bilingual Voiceover (TR/EN)",
            TechDetailsEn = "Three.js, TypeScript, Vite, Web Audio API, Local Save System, Bilingual Voiceover (TR/EN)",
            Technologies = "Three.js, TypeScript, WebGL, Vite, HTML5 Audio, CSS",
            CoverImagePath = "/uploads/projects/son-yeniceri/hero.webp",
            VideoUrl = "https://youtu.be/2RX0O8_Gkz8",
            VideoPosterPath = "/uploads/projects/son-yeniceri/fragman.webp",
            LiveUrl = "https://sonyeniceri.com",
            LiveUrlLabel = "Web Sitesi",
            LiveUrlLabelEn = "Visit Website",
            SecondaryUrl = "https://oyna.sonyeniceri.com",
            SecondaryUrlLabel = "Oyunu Oyna",
            SecondaryUrlLabelEn = "Play Game",
            Status = ProjectStatus.Geliştiriliyor,
            IsFeatured = true,
            IsDraft = false,
            SortOrder = 1,
            IsActive = true
        };

        var muzafferAi = new Project
        {
            Name = "Muzaffer AI",
            NameEn = "Muzaffer AI",
            Slug = "muzaffer-ai",
            Category = "AI Platformu",
            CategoryEn = "AI Platform",
            Year = 2026,
            Summary = "Yapay zekâ rehberleri, Instagram otomasyonları, Meta API entegrasyonu ve yönetim/analitik paneli içeren içerik platformu.",
            SummaryEn = "An AI content platform combining public guides, Meta API Instagram automations, dynamic workflows, and an analytics console.",
            Description = "Muzaffer AI, ürettiğim yapay zekâ videolarındaki ücretsiz dosyaları, promptları, araç notlarını ve etkileşimli rehberleri tek noktada toplayan canlı içerik platformudur.\n\nZiyaretçi arayüzünün arkasında Meta API ile çalışan otomatik yorum ve DM yanıtlama akışları, dinamik rehber yönetimi, etkileşimli oda dünyası ve gizli yönetim/analitik paneli yer alır. Portföyde yalnızca herkese açık ziyaretçi görselleri paylaşılmaktadır.",
            DescriptionEn = "Muzaffer AI is a live platform hosting free resources, prompts, tool notes, and structured guides accompanying my AI videos.\n\nBehind the public experience runs a Meta API automation engine for Instagram comments and DMs, a dynamic guide CMS, an interactive themed environment, and a private operations/analytics console. Only public visitor visuals are showcased here.",
            ProblemStatement = "Video içeriklerinden gelen takipçi sorularını, rehber paylaşımlarını ve Instagram yorum/DM akışlarını manuel efor olmadan sürdürülebilir şekilde yönetmek.",
            ProblemStatementEn = "Managing recurring audience questions, guide deliveries, and Instagram comment/DM workflows reliably without manual overhead.",
            Solution = "ASP.NET Core ve SQL Server tabanlı otomasyon ve içerik merkezi kurarak Meta API webhook'larını, rehber dağıtımını ve ziyaretçi deneyimini tek sistemde birleştirdim.",
            SolutionEn = "Built an automation and publishing platform integrating Meta API webhooks, dynamic guide management, and a responsive public library.",
            MyRole = "Uçtan uca tasarım, backend ve frontend geliştirme, Meta API entegrasyonu, otomasyon kurgusu ve sunucu yönetimi.",
            MyRoleEn = "End-to-end architecture, backend and frontend engineering, Meta API integration, automation workflows, and server operations.",
            TechDetails = "ASP.NET Core, C#, SQL Server, Meta Graph API, Webhooks, Docker, Caddy, Cloudflare",
            TechDetailsEn = "ASP.NET Core, C#, SQL Server, Meta Graph API, Webhooks, Docker, Caddy, Cloudflare",
            Technologies = "C#, ASP.NET Core, SQL Server, Meta API, JavaScript, Docker, Caddy",
            CoverImagePath = "/uploads/projects/muzaffer-ai/muzaffer-ai-studyo.webp",
            LiveUrl = "https://ai.muzafferatasoy.com",
            LiveUrlLabel = "Platformu Aç",
            LiveUrlLabelEn = "Visit Platform",
            Status = ProjectStatus.Tamamlandı,
            IsFeatured = true,
            IsDraft = false,
            SortOrder = 2,
            IsActive = true
        };

        var ticora = new Project
        {
            Name = "TICORA",
            NameEn = "TICORA",
            Slug = "ticora",
            Category = "E-Ticaret Altyapısı",
            CategoryEn = "E-Commerce Platform",
            Year = 2026,
            Summary = "Sanayi ve teknik ürün satışına yönelik modüler B2C/B2B e-ticaret, stok bütünlüğü, sipariş ve çoklu kanal altyapısı.",
            SummaryEn = "A modular industrial e-commerce platform featuring strict stock integrity, variant catalogs, order lifecycles, and multi-channel integrations.",
            Description = "TICORA, teknik ve endüstriyel ürün katalogları için tasarladığım modüler bir e-ticaret altyapısıdır.\n\nÖlçü ve SKU duyarlı arama motoru, varyantlı katalog yönetimi, eşzamanlı stok rezervasyonu, kampanya ve fiyatlandırma modülleri, üyelik sistemi, kargo yönetimi ve kapsamlı sahip paneli içerir. Şu anda yerel ve parolalı test ortamında doğrulanmaktadır.",
            DescriptionEn = "TICORA is a modular commerce architecture designed for technical and industrial catalogs.\n\nIt includes dimension- and SKU-aware search, variant management, transactional stock reservation, campaign and pricing engines, customer accounts, shipping management, and a full operations console. Currently deployed in a password-protected staging environment.",
            ProblemStatement = "Standart e-ticaret şablonlarının ölçü bazlı arama, çoklu varyant ve eşzamanlı stok bütünlüğü ihtiyaçlarını karşılayamaması.",
            ProblemStatementEn = "Generic e-commerce templates falling short on technical unit search, complex variant catalogs, and strict stock consistency.",
            Solution = "NestJS API, Next.js mağaza vitrini, Prisma ORM ve PostgreSQL üzerinde rezervasyon tabanlı stok defteri, rol bazlı panel, test ödeme/kargo akışları ve yedekleme/sürüm dönüş mimarisi geliştirdim.",
            SolutionEn = "Architected a NestJS API, Next.js storefront, Prisma ORM, and PostgreSQL stack with transactional inventory ledgers, RBAC admin console, staging payment/shipping flows, and encrypted rollback support.",
            MyRole = "Ürün mimarisi, API ve veritabanı tasarımı, vitrin/panel geliştirme, otomatik E2E testler ve Docker dağıtım paketlemesi.",
            MyRoleEn = "Product architecture, API and database design, storefront/admin development, automated E2E testing, and Docker packaging.",
            TechDetails = "NestJS, Next.js, TypeScript, Prisma ORM, PostgreSQL, Docker, Playwright E2E",
            TechDetailsEn = "NestJS, Next.js, TypeScript, Prisma ORM, PostgreSQL, Docker, Playwright E2E",
            Technologies = "TypeScript, NestJS, Next.js, PostgreSQL, Prisma ORM, Docker, Playwright",
            CoverImagePath = "/uploads/projects/ticora/cnc.webp",
            Status = ProjectStatus.Geliştiriliyor,
            IsFeatured = true,
            IsDraft = false,
            SortOrder = 3,
            IsActive = true
        };

        var portfolioProj = new Project
        {
            Name = "Kişisel Portföy & Yönetim Paneli",
            NameEn = "Personal Portfolio & CMS Platform",
            Slug = "is-akisi-onay-yonetim-portali",
            Category = "Web Uygulaması",
            CategoryEn = "Web Application",
            Year = 2026,
            Summary = "Dinamik içerik yönetimi, TR/EN destekli editoryal vitrin, gizlilik odaklı analitik ve modern admin paneli.",
            SummaryEn = "A full-stack ASP.NET Core portfolio featuring bilingual CMS management, privacy-first analytics, and a modern admin console.",
            Description = "Tüm portföy içeriklerinin kod değiştirmeden yönetilebilmesi amacıyla geliştirdiğim ASP.NET Core 8 MVC uygulamasıdır. V2 sürümüyle birlikte TR/EN çok dilli yapı, proje galerileri, topluluk etkinlikleri, WebP medya kütüphanesi ve yerel ziyaretçi analitiği eklenmiştir.",
            DescriptionEn = "An ASP.NET Core 8 MVC application built to manage every portfolio section without code changes. Version 2 introduces full TR/EN localization, project galleries, community events, WebP media library protection, and local privacy-first analytics.",
            ProblemStatement = "Statik portföy sayfalarının güncellenmesinin zor olması ve proje/içerik yönetiminin tek merkezden yapılamaması.",
            ProblemStatementEn = "Keeping a personal portfolio fresh without redeploying code, while maintaining performance, security, and bilingual SEO.",
            Solution = "Entity Framework Core, SQL Server, ASP.NET Core Identity ve SixLabors.ImageSharp WebP optimizasyonu ile hızlı, güvenli ve tamamen yönetilebilir bir CMS geliştirdim.",
            SolutionEn = "Delivered a fast, hardened CMS with EF Core, SQL Server, ASP.NET Core Identity, self-hosted fonts, SEO schemas, and ImageSharp WebP processing.",
            MyRole = "Tasarım, geliştirme, güvenlik sertleştirme, Docker dağıtımı.",
            MyRoleEn = "Design, engineering, security hardening, and Docker deployment.",
            Technologies = "C#, .NET 8, ASP.NET Core MVC, EF Core, SQL Server, Identity, Docker, Caddy",
            CoverImagePath = "/uploads/projects/portfolio-v1-cover.png",
            GitHubUrl = "https://github.com/atsymuzaffer/My-Personel-Web-Site",
            LiveUrl = "https://muzafferatasoy.com",
            LiveUrlLabel = "Canlı Site",
            LiveUrlLabelEn = "Live Site",
            Status = ProjectStatus.Tamamlandı,
            IsFeatured = true,
            IsDraft = false,
            SortOrder = 4,
            IsActive = true
        };

        var floristProj = new Project
        {
            Name = "Florist E-Commerce Platform",
            NameEn = "Florist E-Commerce Platform",
            Slug = "florist-e-commerce-platform",
            Category = "E-Ticaret",
            CategoryEn = "E-Commerce",
            Year = 2025,
            Summary = "Modern, full-stack çiçek ve hediye e-ticaret platformu ve yönetim paneli.",
            SummaryEn = "A modern full-stack flower and gift e-commerce storefront with an integrated admin console.",
            Description = "Müşteri vitrini, ürün ve kategori yönetimi, sepet, favoriler, kupon sistemi, teslimat planlama, sipariş yönetimi, rol tabanlı yetkilendirme ve kapsamlı admin paneli içeren full-stack e-ticaret projesidir. İyzico 3D Secure ödeme entegrasyonu, CMS yapısı, medya yönetimi ve canlı arama modülleri geliştirilmiştir.",
            DescriptionEn = "A full-stack e-commerce application offering storefront browsing, cart, favorites, coupons, delivery scheduling, RBAC administration, Iyzico 3D Secure payment integration, CMS blocks, and live search.",
            MyRole = "Full-stack geliştirme, veritabanı şeması ve ödeme/admin entegrasyonu.",
            MyRoleEn = "Full-stack engineering, database schema design, payment and admin integration.",
            Technologies = "Next.js, React, TypeScript, Tailwind CSS, Prisma ORM, PostgreSQL, Zustand, NextAuth.js, Cloudinary, Resend, İyzico",
            CoverImagePath = "/uploads/projects/florist-ecommerce-cover.png",
            GitHubUrl = "https://github.com/atsymuzaffer/florist-ecommerce-demo",
            Status = ProjectStatus.Tamamlandı,
            IsFeatured = true,
            IsDraft = false,
            SortOrder = 5,
            IsActive = true
        };

        var preProdProj = new Project
        {
            Name = "Üretim Öncesi Süreç Takip Sistemi",
            NameEn = "Pre-Production Process Tracking System",
            Slug = "uretim-oncesi-surec-takip-sistemi",
            Category = "Kurumsal",
            CategoryEn = "Enterprise",
            Year = 2023,
            Summary = "Sipariş ve üretim öncesi operasyonların süreç ve durum bazlı takip edilmesi için geliştirilen katmanlı .NET uygulaması.",
            SummaryEn = "An N-Tier .NET application tracking pre-production orders, workflow categories, and status transitions.",
            Description = "Üretim öncesi operasyonlarda siparişlerin, süreçlerin, süreç kategorilerinin ve durum bilgilerinin merkezi olarak takip edilmesi amacıyla geliştirilen bir yazılım projesidir. İş mantığı, veri erişimi ve entity katmanları ayrılarak Repository Pattern uygulanmıştır.",
            DescriptionEn = "Centralized operational tracking system modeling orders, process stages, and user workflows across clean N-Tier layers and the Repository Pattern.",
            MyRole = "Katmanlı mimari tasarımı ve backend geliştirme.",
            MyRoleEn = "Layered architecture design and backend implementation.",
            Technologies = "C#, .NET 5, Entity Framework, SQL Server, N-Tier Architecture, Repository Pattern",
            GitHubUrl = "https://github.com/atsymuzaffer/Pre-Production-Process-Tracking",
            Status = ProjectStatus.Arşivlendi,
            IsFeatured = false,
            IsDraft = false,
            SortOrder = 6,
            IsActive = true
        };

        var traversalProj = new Project
        {
            Name = "Traversal – Seyahat & Tur Yönetim Uygulaması",
            NameEn = "Traversal – Travel & Tour Management",
            Slug = "traversal-seyahat-tur-yonetim-uygulamasi",
            Category = "Web Uygulaması",
            CategoryEn = "Web Application",
            Year = 2023,
            Summary = "Tur destinasyonları, rehberler ve ziyaretçi içeriklerinin yönetildiği katmanlı ASP.NET Core seyahat uygulaması.",
            SummaryEn = "A layered ASP.NET Core travel application managing tour destinations, guides, and visitor reviews.",
            Description = "Tur ve seyahat içeriklerinin dinamik olarak yönetilebilmesi amacıyla geliştirilen ASP.NET Core tabanlı web uygulamasıdır. Generic Service ve Repository yaklaşımıyla iş mantığı ayrıştırılmış; FluentValidation ile doğrulama süreçleri uygulanmıştır.",
            DescriptionEn = "Dynamic travel management web app built with ASP.NET Core, Entity Framework Core, Generic Repository/Service layers, and FluentValidation rules.",
            Technologies = "C#, .NET 6, ASP.NET Core, Entity Framework Core 6, SQL Server, FluentValidation, Repository Pattern",
            GitHubUrl = "https://github.com/atsymuzaffer/TraversalCoreProject-AspNet-Core5.0",
            Status = ProjectStatus.Arşivlendi,
            IsFeatured = false,
            IsDraft = false,
            SortOrder = 7,
            IsActive = true
        };

        var blogProj = new Project
        {
            Name = "ASP.NET Core Blog Platformu",
            NameEn = "ASP.NET Core Blog Platform",
            Slug = "aspnet-core-blog-platformu",
            Category = "Web Uygulaması",
            CategoryEn = "Web Application",
            Year = 2022,
            Summary = "Yazar, kategori, blog yazısı ve yorum yönetimini içeren katmanlı ASP.NET Core blog uygulaması.",
            SummaryEn = "A layered ASP.NET Core blog system supporting authors, categories, posts, and comment moderation.",
            Description = "Blog içeriklerinin yazar ve kategori bazında yönetilmesini sağlayan ASP.NET Core tabanlı web uygulamasıdır. FluentValidation ile doğrulama kuralları uygulanmış, servis ve repository katmanları ayrıştırılmıştır.",
            DescriptionEn = "Layered blogging platform implementing separate service and data access layers for posts, authors, categories, and comments with FluentValidation.",
            Technologies = "C#, ASP.NET Core 5, SQL Server, FluentValidation, Entity Framework, Repository Pattern",
            GitHubUrl = "https://github.com/atsymuzaffer/Asp.Net-Core-5.0-Blog-Project",
            Status = ProjectStatus.Arşivlendi,
            IsFeatured = false,
            IsDraft = false,
            SortOrder = 8,
            IsActive = true
        };

        db.Projects.AddRange(sonYeniceri, muzafferAi, ticora, portfolioProj, floristProj, preProdProj, traversalProj, blogProj);
        await db.SaveChangesAsync();

        // Gallery images for flagship projects
        db.ProjectImages.AddRange(
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/hero.webp", Caption = "Son Yeniçeri — Ana sahne", CaptionEn = "Son Yeniçeri — Key art", IsCover = true, SortOrder = 1, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-avlu.webp", Caption = "Bölüm 1 — Saray Avlusu", CaptionEn = "Chapter 1 — Palace Courtyard", SortOrder = 2, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-zindan.webp", Caption = "Bölüm 2 — Zindanlar", CaptionEn = "Chapter 2 — Dungeons", SortOrder = 3, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-kapalicarsi.webp", Caption = "Bölüm 4 — Kapalıçarşı", CaptionEn = "Chapter 4 — Grand Bazaar", SortOrder = 4, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-galata.webp", Caption = "Bölüm 6 — Galata", CaptionEn = "Chapter 6 — Galata", SortOrder = 5, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-yedikule.webp", Caption = "Bölüm 7 — Yedikule", CaptionEn = "Chapter 7 — Yedikule", SortOrder = 6, IsActive = true },
            new ProjectImage { ProjectId = sonYeniceri.Id, ImagePath = "/uploads/projects/son-yeniceri/bolum-surlar.webp", Caption = "Bölüm 8 — Surlar", CaptionEn = "Chapter 8 — City Walls", SortOrder = 7, IsActive = true },

            new ProjectImage { ProjectId = muzafferAi.Id, ImagePath = "/uploads/projects/muzaffer-ai/muzaffer-ai-studyo.webp", Caption = "Muzaffer AI — Stüdyo ortamı (herkese açık)", CaptionEn = "Muzaffer AI — Public studio scene", IsCover = true, SortOrder = 1, IsActive = true },
            new ProjectImage { ProjectId = muzafferAi.Id, ImagePath = "/uploads/projects/muzaffer-ai/muzaffer-ai-atolye.webp", Caption = "Muzaffer AI — Atölye ortamı", CaptionEn = "Muzaffer AI — Workshop scene", SortOrder = 2, IsActive = true },
            new ProjectImage { ProjectId = muzafferAi.Id, ImagePath = "/uploads/projects/muzaffer-ai/muzaffer-ai-kitaplik.webp", Caption = "Muzaffer AI — Rehber kitaplığı", CaptionEn = "Muzaffer AI — Guides library", SortOrder = 3, IsActive = true },
            new ProjectImage { ProjectId = muzafferAi.Id, ImagePath = "/uploads/projects/muzaffer-ai/muzaffer-ai-oyun-odasi.webp", Caption = "Muzaffer AI — Oyun odası", CaptionEn = "Muzaffer AI — Game room", SortOrder = 4, IsActive = true },

            new ProjectImage { ProjectId = ticora.Id, ImagePath = "/uploads/projects/ticora/cnc.webp", Caption = "TICORA — Teknik katalog vitrin görseli", CaptionEn = "TICORA — Industrial catalog showcase", IsCover = true, SortOrder = 1, IsActive = true },
            new ProjectImage { ProjectId = ticora.Id, ImagePath = "/uploads/projects/ticora/slide1.webp", Caption = "TICORA — Kampanya slayt görseli 1", CaptionEn = "TICORA — Storefront slide 1", SortOrder = 2, IsActive = true },
            new ProjectImage { ProjectId = ticora.Id, ImagePath = "/uploads/projects/ticora/slide2.webp", Caption = "TICORA — Kampanya slayt görseli 2", CaptionEn = "TICORA — Storefront slide 2", SortOrder = 3, IsActive = true }
        );

        // 9. Social Links
        var oldSocials = await db.SocialLinks.IgnoreQueryFilters().ToListAsync();
        db.SocialLinks.RemoveRange(oldSocials);
        await db.SaveChangesAsync();

        db.SocialLinks.AddRange(
            new SocialLink { Platform = SocialPlatform.GitHub, DisplayName = "GitHub", Url = "https://github.com/atsymuzaffer", SortOrder = 1, IsActive = true },
            new SocialLink { Platform = SocialPlatform.LinkedIn, DisplayName = "LinkedIn", Url = "https://linkedin.com/in/atsymuzaffer", SortOrder = 2, IsActive = true },
            new SocialLink { Platform = SocialPlatform.Email, DisplayName = "Email", Url = "mailto:a_muzafferr@hotmail.com", OpenInNewTab = false, SortOrder = 3, IsActive = true },
            new SocialLink { Platform = SocialPlatform.YouTube, DisplayName = "YouTube", Url = "https://youtu.be/2RX0O8_Gkz8", SortOrder = 4, IsActive = true }
        );

        await db.SaveChangesAsync();
    }
}
