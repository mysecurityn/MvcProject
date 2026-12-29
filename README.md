# GymPro (MVCProject)

A **.NET 9 ASP.NET Core MVC** gym management application using Entity Framework Core, SQL Server, ASP.NET Core Identity, AutoMapper, and MailKit.

## Features

- **Dashboard & Analytics** — overview metrics powered by `AnalyticsService`
- **Members Management** — full CRUD, profile photo upload (`MembersPictures/`), details with current membership status, and safe deletion that:
  - requires the `SuperAdmin` or `Admin` role
  - blocks deletion while an active or upcoming membership exists (`EndDate > DateTime.Now`)
  - atomically removes expired/cancelled membership history along with the member record and photo
- **Trainers Management** — full CRUD with specialty tracking
- **Plans Management** — create, edit, and activate/deactivate gym plans (seeded from `wwwroot/Files/plans.json`)
- **Memberships Management** — assign memberships and cancel active/upcoming ones
- **Sessions Management** — schedule, edit, view, and delete sessions with overlap and ongoing-session validation
- **Authentication & Authorization** — ASP.NET Core Identity (`ApplicationUser`) with `SuperAdmin` and `Admin` roles, lockout protection, cookie auth, and a dedicated Access Denied view
- **Password Reset via Email** — token-based reset flow using MailKit SMTP with redacted protocol logging
- **Automatic Migrations & Seeding** — pending EF Core migrations and seed data run automatically on startup

## Tech Stack

- .NET 9 / ASP.NET Core MVC
- Entity Framework Core 9 (`Microsoft.EntityFrameworkCore.SqlServer`)
- ASP.NET Core Identity 9 (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)
- AutoMapper 17
- MailKit 5

## Requirements

- .NET 9 SDK
- SQL Server or SQL Server Express
- Visual Studio 2022/2026 or the `dotnet` CLI

## Configuration

### Database Connection

Configure `ConnectionStrings:DefaultConnection` in `MVCProject/appsettings.Development.json` (or via User Secrets / environment variables):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

### Email (Password Reset)

The `MailSettings` section supports SMTP password reset emails. Store your SMTP password in .NET User Secrets rather than committing it:

```bash
cd MVCProject
dotnet user-secrets set "MailSettings:Password" "<your-smtp-app-password>"
```

## Run Locally

1. Open `MVCProject.slnx` in Visual Studio (or work from the `MVCProject/` folder).
2. Restore NuGet packages (`dotnet restore`).
3. Ensure SQL Server is running and matches your `DefaultConnection` string.
4. Run the application (`dotnet run --project MVCProject` or F5 in Visual Studio).
   - Pending migrations are applied automatically on startup via `MigrateAndSeedAsync`.
   - Initial plans and Identity roles/users (`SuperAdmin` and `Admin`) are seeded automatically when the database is empty (see `MVCProject/DataSeeding/IdentityDataSeeding.cs`).

Default development URLs (from `MVCProject/Properties/launchSettings.json`):

- HTTPS: `https://localhost:7042`
- HTTP: `http://localhost:5097`

## Project Structure

- `MVCProject/Controllers` — MVC controllers (`Account`, `Home`, `Member`, `Membership`, `Plan`, `Session`, `Trainer`)
- `MVCProject/Entities` — domain entities, enums, and `ApplicationUser`
- `MVCProject/Contexts` — `GymDbContext` (extends `IdentityDbContext<ApplicationUser>`)
- `MVCProject/Configurations` — EF Core Fluent API configurations
- `MVCProject/Migrations` — EF Core migrations
- `MVCProject/DataSeeding` — startup seeders for gym data and Identity roles/users
- `MVCProject/Extentions` — startup migration and seeding extension (`MigrateAndSeedAsync`)
- `MVCProject/Repositories` — generic and feature-specific repositories
- `MVCProject/Services` — business logic, analytics, file attachment, and MailKit email services
- `MVCProject/ViewModels` — strongly typed view models
- `MVCProject/Profiles` — AutoMapper mapping profile
- `MVCProject/MailHelper` — email models, settings, and HTML templates
- `MVCProject/Views` — Razor views and shared layouts (`_Layout`, `_AuthLayout`)
- `MVCProject/MembersPictures` — uploaded member photos
- `MVCProject/wwwroot` — static assets (`css/gym.css`, `css/Auth.css`, `js/site.js`, `Files/plans.json`)
