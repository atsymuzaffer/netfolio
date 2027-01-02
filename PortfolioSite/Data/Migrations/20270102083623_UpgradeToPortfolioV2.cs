using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortfolioSite.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpgradeToPortfolioV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Skills",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "Skills",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "SkillCategories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AboutTextEn",
                table: "SiteProfiles",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessProcessesEn",
                table: "SiteProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessProcessesLabelEn",
                table: "SiteProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CvFilePathEn",
                table: "SiteProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DatabaseSkillsEn",
                table: "SiteProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DatabaseSkillsLabelEn",
                table: "SiteProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FocusAreaEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FocusAreaLabelEn",
                table: "SiteProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeroBadgeTextEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetaDescriptionEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryTechsEn",
                table: "SiteProfiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryTechsLabelEn",
                table: "SiteProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RolesEn",
                table: "SiteProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RolesTr",
                table: "SiteProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortBioEn",
                table: "SiteProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecializationEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecializationLabelEn",
                table: "SiteProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleEn",
                table: "SiteProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Projects",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryEn",
                table: "Projects",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Projects",
                type: "nvarchar(max)",
                maxLength: 5000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDraft",
                table: "Projects",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LiveUrlLabel",
                table: "Projects",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LiveUrlLabelEn",
                table: "Projects",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MyRoleEn",
                table: "Projects",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "Projects",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProblemStatementEn",
                table: "Projects",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryUrl",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryUrlLabel",
                table: "Projects",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryUrlLabelEn",
                table: "Projects",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SolutionEn",
                table: "Projects",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SummaryEn",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TechDetailsEn",
                table: "Projects",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoPosterPath",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VideoUrl",
                table: "Projects",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                table: "Projects",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CaptionEn",
                table: "ProjectImages",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Experiences",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentType",
                table: "Experiences",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmploymentTypeEn",
                table: "Experiences",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationEn",
                table: "Experiences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PositionEn",
                table: "Experiences",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DegreeEn",
                table: "Educations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentEn",
                table: "Educations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionEn",
                table: "Educations",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gpa",
                table: "Educations",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolEn",
                table: "Educations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowGpa",
                table: "Educations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IssuingOrganizationEn",
                table: "Certificates",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameEn",
                table: "Certificates",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnalyticsEvents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TargetSlug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Language = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ReferrerHost = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DeviceType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VisitorHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IsBot = table.Column<bool>(type: "bit", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnalyticsEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CommunityEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Organization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OrganizationEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CategoryEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LocationEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Summary = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    SummaryEn = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DescriptionEn = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ExternalUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommunityEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TitleSuffixTr = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    TitleSuffixEn = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    DefaultMetaDescriptionTr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DefaultMetaDescriptionEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CanonicalBaseUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OgImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FooterNoteTr = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FooterNoteEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    RobotsExtraRules = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AnalyticsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AnalyticsRetentionDays = table.Column<int>(type: "int", nullable: false),
                    RequireAnalyticsConsent = table.Column<bool>(type: "bit", nullable: false),
                    ContactRateLimitEnabled = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Certificates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IssuingOrganizationEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Certificates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IssuingOrganizationEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Experiences",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DescriptionEn", "EmploymentType", "EmploymentTypeEn", "LocationEn", "PositionEn" },
                values: new object[] { null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "CategoryEn", "DescriptionEn", "IsDraft", "LiveUrlLabel", "LiveUrlLabelEn", "MyRoleEn", "NameEn", "ProblemStatementEn", "SecondaryUrl", "SecondaryUrlLabel", "SecondaryUrlLabelEn", "SolutionEn", "SummaryEn", "TechDetailsEn", "VideoPosterPath", "VideoUrl", "Year" },
                values: new object[] { null, null, null, false, null, null, null, null, null, null, null, null, null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Projects",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "CategoryEn", "DescriptionEn", "IsDraft", "LiveUrlLabel", "LiveUrlLabelEn", "MyRoleEn", "NameEn", "ProblemStatementEn", "SecondaryUrl", "SecondaryUrlLabel", "SecondaryUrlLabelEn", "SolutionEn", "SummaryEn", "TechDetailsEn", "VideoPosterPath", "VideoUrl", "Year" },
                values: new object[] { null, null, null, false, null, null, null, null, null, null, null, null, null, null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "SiteProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AboutTextEn", "BusinessProcessesEn", "BusinessProcessesLabelEn", "CvFilePathEn", "DatabaseSkillsEn", "DatabaseSkillsLabelEn", "FocusAreaEn", "FocusAreaLabelEn", "HeroBadgeTextEn", "LocationEn", "MetaDescriptionEn", "PrimaryTechsEn", "PrimaryTechsLabelEn", "RolesEn", "RolesTr", "ShortBioEn", "SpecializationEn", "SpecializationLabelEn", "TitleEn" },
                values: new object[] { null, null, null, null, null, null, null, null, null, null, null, null, null, "Software Developer|AI & Automation|Game Developer", "Software Developer|AI & Automation|Game Developer", null, null, null, null });

            migrationBuilder.UpdateData(
                table: "SkillCategories",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameEn",
                value: null);

            migrationBuilder.UpdateData(
                table: "SkillCategories",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameEn",
                value: null);

            migrationBuilder.UpdateData(
                table: "SkillCategories",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameEn",
                value: null);

            migrationBuilder.UpdateData(
                table: "SkillCategories",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameEn",
                value: null);

            migrationBuilder.UpdateData(
                table: "SkillCategories",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameEn",
                value: null);

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "DescriptionEn", "NameEn" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsEvents_EventType_OccurredAt",
                table: "AnalyticsEvents",
                columns: new[] { "EventType", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsEvents_IsBot",
                table: "AnalyticsEvents",
                column: "IsBot");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsEvents_OccurredAt",
                table: "AnalyticsEvents",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_AnalyticsEvents_TargetSlug_EventType",
                table: "AnalyticsEvents",
                columns: new[] { "TargetSlug", "EventType" });

            migrationBuilder.CreateIndex(
                name: "IX_CommunityEvents_IsActive_IsDeleted_SortOrder",
                table: "CommunityEvents",
                columns: new[] { "IsActive", "IsDeleted", "SortOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnalyticsEvents");

            migrationBuilder.DropTable(
                name: "CommunityEvents");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "Skills");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "SkillCategories");

            migrationBuilder.DropColumn(
                name: "AboutTextEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "BusinessProcessesEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "BusinessProcessesLabelEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "CvFilePathEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "DatabaseSkillsEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "DatabaseSkillsLabelEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "FocusAreaEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "FocusAreaLabelEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "HeroBadgeTextEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "MetaDescriptionEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "PrimaryTechsEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "PrimaryTechsLabelEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "RolesEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "RolesTr",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "ShortBioEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "SpecializationEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "SpecializationLabelEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "TitleEn",
                table: "SiteProfiles");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CategoryEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsDraft",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "LiveUrlLabel",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "LiveUrlLabelEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "MyRoleEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProblemStatementEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SecondaryUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SecondaryUrlLabel",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SecondaryUrlLabelEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SolutionEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "SummaryEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "TechDetailsEn",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "VideoPosterPath",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "VideoUrl",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Year",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "CaptionEn",
                table: "ProjectImages");

            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "EmploymentType",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "EmploymentTypeEn",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "LocationEn",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "PositionEn",
                table: "Experiences");

            migrationBuilder.DropColumn(
                name: "DegreeEn",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "DepartmentEn",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "DescriptionEn",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "Gpa",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "SchoolEn",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "ShowGpa",
                table: "Educations");

            migrationBuilder.DropColumn(
                name: "IssuingOrganizationEn",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "NameEn",
                table: "Certificates");
        }
    }
}
