# NetFolio — Self-Hosted Developer Portfolio & Admin CMS (ASP.NET Core 8)

NetFolio gives you a public portfolio and a private admin panel in one ASP.NET Core application. Clone it, connect your own SQL Server database, and replace the example content from the dashboard without editing templates.

[See a live portfolio built with NetFolio](https://www.muzafferatasoy.com/)

## Features

- **Public portfolio:** Showcase projects, work experience, skills, education, and certificates. Credly-style certificate cards display a badge image and expiration status.
- **Admin CMS:** Edit your profile and branding and add, edit, or remove projects, skills, experience, education, and certificates. Upload images and review contact messages from the dashboard.
- **Language and theme:** Visitors can switch between light and dark themes. The public site is written in Turkish and offers an English option through Google Translate.
- **First-run setup:** ASP.NET Core Identity protects the admin area. On a fresh database, the initial admin must change the starter credentials before accessing the dashboard.

## Run locally

You’ll need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), Git, and a reachable [SQL Server](https://www.microsoft.com/sql-server/) instance. SQL Server Express or LocalDB works for local development on Windows.

1. Clone the project:

   ```bash
   git clone https://github.com/atsymuzaffer/netfolio.git
   cd netfolio/PortfolioSite
   ```

2. Set your SQL Server connection string in .NET user secrets. For example, for Windows LocalDB:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=NetFolio;Trusted_Connection=True'
   ```

3. Set the initial admin password and start the app. In Bash (or Git Bash on Windows), enter the password without displaying it or saving it in the shell history:

   ```bash
   read -rsp 'Initial admin password: ' INITIAL_ADMIN_PASSWORD
   printf '\n'
   export INITIAL_ADMIN_PASSWORD
   dotnet run --launch-profile http
   ```

   Startup applies EF Core migrations. The app reads `INITIAL_ADMIN_PASSWORD` only if no users are in the `Admin` role. If the variable is unset or blank, the app logs a warning and starts without creating an admin. If the password does not meet the requirements (at least eight characters, including uppercase and lowercase letters and a digit) or contains a line break, startup fails. Set a valid value and restart the app to create the initial admin.

   Open [the local portfolio](http://localhost:5145/) and go to [/Admin](http://localhost:5145/Admin). Sign in as `admin@example.com` with the password you set. You must complete **Initial Setup** with your own email and a unique password before you can access the dashboard. Sign in again with your new credentials, then update the example profile, projects, and contact links in the admin panel.

   You can remove `INITIAL_ADMIN_PASSWORD` after the initial admin is created. Changing or removing it does not change any existing account's password.

## Self-hosting

The included [Dockerfile](Dockerfile) builds the app with .NET 8. Supply the SQL Server connection string through the `ConnectionStrings__DefaultConnection` environment variable via your deployment platform's secret store. For first-time admin setup, supply `INITIAL_ADMIN_PASSWORD` through the same secret store as an environment variable for the running app. Persist the database and `wwwroot/uploads` so they survive redeployments.

> [!IMPORTANT]
> Bootstrap a fresh installation on a private network or behind access restrictions. Finish Initial Setup and verify that the starter credentials no longer work before exposing the site publicly over HTTPS.

## Stack and source layout

NetFolio uses C# 12, ASP.NET Core 8 MVC and Identity, Razor views, EF Core 8, and SQL Server.

| Path | What it contains |
| --- | --- |
| [`PortfolioSite/Areas/Admin/`](PortfolioSite/Areas/Admin/) | Dashboard and content management |
| [`PortfolioSite/Controllers/`](PortfolioSite/Controllers/) and [`PortfolioSite/Views/`](PortfolioSite/Views/) | Public portfolio and contact form |
| [`PortfolioSite/Data/`](PortfolioSite/Data/) and [`PortfolioSite/Services/`](PortfolioSite/Services/) | Database migrations, content services, and local file storage |

Created by [Muzaffer Atasoy (@atsymuzaffer)](https://github.com/atsymuzaffer).
