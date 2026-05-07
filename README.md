# EventTicketSystem

>A simple ASP.NET Core (MVC + Identity) event & ticket management system with QR-code ticketing.

## Summary

- Framework: .NET 8 (TargetFramework: `net8.0`).
- Auth: ASP.NET Core Identity with roles (`Admin`, `User`).
- ORM: Entity Framework Core (SQL Server by default). Migrations are included.
- Ticketing: QR-code generation using `QRCoder` and QR images stored in the database (`byte[]`).
- Features: event CRUD (authorized where required), ticket purchase, user ticket list, admin dashboard with basic stats.

## Important files

- [EventTicketSystem.sln](EventTicketSystem.sln)
- [EventTicketSystem.csproj](EventTicketSystem/EventTicketSystem.csproj)
- `Program.cs` — app startup and automatic migration/seed trigger: [EventTicketSystem/Program.cs](EventTicketSystem/EventTicketSystem/Program.cs#L1)
- `ApplicationDbContext` — EF models & configuration: [EventTicketSystem/Data/ApplicationDbContext.cs](EventTicketSystem/EventTicketSystem/Data/ApplicationDbContext.cs#L1)
- `SeedData` — creates roles and a default admin user: [EventTicketSystem/Data/SeedDatacs.cs](EventTicketSystem/EventTicketSystem/Data/SeedDatacs.cs#L1)
- Controllers: [Controllers/EventsController.cs](EventTicketSystem/EventTicketSystem/Controllers/EventsController.cs#L1), [Controllers/BiletController.cs](EventTicketSystem/EventTicketSystem/Controllers/BiletController.cs#L1), [Controllers/HomeController.cs](EventTicketSystem/EventTicketSystem/Controllers/HomeController.cs#L1)

## Requirements

- .NET 8 SDK
- A SQL Server instance accessible by the connection in `appsettings.json` (Default is `Server=localhost\\SQLEXPRESS;...`).

Note: the project references `Microsoft.EntityFrameworkCore.Sqlite` as well, but `Program.cs` configures SQL Server by default.

## Setup & Run (quick)

1. Restore packages:

```bash
dotnet restore
```

2. Configure the connection string in `appsettings.json` (or use user-secrets / environment variables) to point to your SQL Server or change to SQLite if preferred.

3. (Optional) Apply migrations manually (the app will also run migrations on startup):

```bash
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef database update --project EventTicketSystem/EventTicketSystem.csproj
```

4. Run the app:

```bash
dotnet run --project EventTicketSystem/EventTicketSystem.csproj
```

The app listens on the configured ports; open the homepage and register/login to use features.

## Seeded credentials & roles

The seed creates roles `Admin` and `User`, and a default admin user:

- Email: `ece@gmail.com`
- Password: `Ece.24107`

Change or remove these values in `SeedDatacs.cs` if you need different defaults.

## Database & Migrations

- Migrations exist in `EventTicketSystem/Data/Migrations`.
- `Program.cs` checks pending migrations and runs `context.Database.Migrate()` on startup.
- If you prefer explicit control, run `dotnet ef database update` as shown above.

## Notes for maintainers / developers

- Events: `Event` model includes `Category` (nullable) and `Price` is configured as `decimal(18,2)` in `OnModelCreating`.
- Tickets: `Ticket.QrCodeImage` stores PNG bytes generated in `BiletController.SatinAl` using `QRCoder`.
- Identity: Roles are enabled via `.AddRoles<IdentityRole>()` in `Program.cs`.
- UI: Razor views are in `EventTicketSystem/Views` (Events, Bilet, Home, Identity pages).

## Extending / Troubleshooting

- To switch to SQLite: update `Program.cs` DbContext registration to `UseSqlite(...)` and change connection string accordingly.
- If you get EF decimal/store-type warnings, review the `OnModelCreating` configuration in `ApplicationDbContext`.
- Logs are configured in `appsettings.json` — enable detailed logging in Development if needed.

## License

This repository doesn't include a license file. Add one if you intend to publish or share widely.

---

If you want, I can also:

- Add a short CONTRIBUTING.md and a Pull Request checklist.
- Add a sample `docker-compose` using SQL Server or SQLite for local development.
