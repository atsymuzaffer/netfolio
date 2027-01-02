using System.IO.Compression;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using PortfolioSite.Data;
using PortfolioSite.Interfaces;
using PortfolioSite.Middleware;
using PortfolioSite.Services;

var builder = WebApplication.CreateBuilder(args);

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity
builder.Services.AddDefaultIdentity<PortfolioSite.Entities.ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.LogoutPath = "/Admin/Account/Logout";
    options.AccessDeniedPath = "/Admin/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});

// Response compression (Brotli + Gzip)
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);

builder.Services.AddMemoryCache();

// Services
builder.Services.AddScoped<IPortfolioService, PortfolioService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ILocalizationService, LocalizationService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IContentTransferService, ContentTransferService>();

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<PortfolioSite.Filters.MustChangeCredentialsFilter>();
});
builder.Services.AddRazorPages();

// Anti-forgery
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "XSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();

// Auto-migrate and seed admin user on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<PortfolioSite.Entities.ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    // Seed the initial admin only if no users are in the Admin role
    if (!(await userManager.GetUsersInRoleAsync("Admin")).Any())
    {
        var initialAdminPassword = Environment.GetEnvironmentVariable("INITIAL_ADMIN_PASSWORD");
        if (initialAdminPassword is not null &&
            (initialAdminPassword.Contains('\r') || initialAdminPassword.Contains('\n')))
            throw new InvalidOperationException("Initial admin could not be created. INITIAL_ADMIN_PASSWORD must not contain line breaks.");

        if (string.IsNullOrWhiteSpace(initialAdminPassword))
        {
            app.Logger.LogWarning("Initial admin was not created because INITIAL_ADMIN_PASSWORD is not set.");
        }
        else
        {
            var adminEmail = "admin@example.com";
            var adminUser = new PortfolioSite.Entities.ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                MustChangeCredentials = true
            };
            var result = await userManager.CreateAsync(adminUser, initialAdminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Initial admin could not be created. Check INITIAL_ADMIN_PASSWORD and the Identity errors: {string.Join(", ", result.Errors.Select(error => error.Code))}.");

            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }

    // Development-only authentic data seed (guarded by EnableDevSeed=true)
    if (app.Environment.IsDevelopment())
    {
        await DevDataSeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
    }

    // Optional one-shot non-destructive content sync CLI mode (never starts Kestrel)
    var syncIdx = Array.IndexOf(args, "--sync-content");
    if (syncIdx >= 0 && syncIdx + 1 < args.Length)
    {
        var bundlePath = args[syncIdx + 1];
        var isDryRun = args.Contains("--dry-run", StringComparer.OrdinalIgnoreCase);
        var json = await File.ReadAllTextAsync(bundlePath);
        var jsonOpts = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
        };
        var bundle = System.Text.Json.JsonSerializer.Deserialize<ContentTransferBundle>(json, jsonOpts)
            ?? throw new InvalidOperationException("Failed to deserialize content transfer bundle.");

        var transfer = scope.ServiceProvider.GetRequiredService<IContentTransferService>();
        var report = await transfer.ImportBundleAsync(bundle, isDryRun);
        Console.WriteLine($"CONTENT_SYNC mode={(isDryRun ? "DRY_RUN" : "APPLY")} inserted={report.InsertedCount} enriched={report.EnrichedCount} skipped={report.SkippedCount} missingMedia={report.MissingMediaFiles.Count}");
        foreach (var act in report.Actions) Console.WriteLine($"  ACTION: {act}");
        foreach (var m in report.MissingMediaFiles) Console.WriteLine($"  MISSING_MEDIA: {m}");
        return;
    }
}

app.UseResponseCompression();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/500");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Security headers
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
    ctx.Response.Headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
    ctx.Response.Headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
    ctx.Response.Headers.TryAdd("Permissions-Policy", "camera=(), microphone=(), geolocation=()");
    await next();
});

app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        var path = ctx.Context.Request.Path.Value ?? string.Empty;
        if (path.StartsWith("/fonts/", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/images/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public,max-age=31536000,immutable";
        }
        else if (path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            ctx.Context.Response.Headers.CacheControl = "public,max-age=2592000";
        }
    }
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AnalyticsMiddleware>();

// 1. Admin area route
app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" },
    constraints: new { area = "Admin" });

// 2. Default MVC route (legacy /projeler/{slug} and /Home/* routes handled by 301 RedirectPermanent attribute routes)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
