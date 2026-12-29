# EnergyManagement

ASP.NET Core 8 MVC web application for industrial energy monitoring — assets, energy consumption and Grafana dashboards.

## Overview

- **Framework:** ASP.NET Core 8 MVC (`net8.0`)
- **Authentication:** ASP.NET Core Identity (EF Core stores, account confirmation and login pages under `Areas/Identity`)
- **Data access:** Entity Framework Core 8 + SQL Server (`ApplicationDbContext`, migrations in `Migrations/`)
- **Dashboards:** Grafana API integration (`Grafana.Api.Client`) to register datasources, panels and dashboards, plus an asset dashboard view
- **UI components:** DevExpress Data / QuickGrid adapters
- **Features in code:** assets and parent assets, datasources and datasource items, system parameters, table controls, Grafana dashboards and panels

## Project structure

| Path | Contents |
| --- | --- |
| `Areas/Identity/Pages` | Login, registration and account management pages |
| `Controllers` | MVC controllers (Assets, AssetDashboard, Dashboards, Grafanas, PanelsGrafanas, DataSource, SystemParameters, ...) |
| `Data` | `ApplicationDbContext` |
| `Migrations` | EF Core migrations |
| `Models` | Entity and view models |
| `Views` / `wwwroot` | Razor views and static assets |

## Getting started

Prerequisites: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and SQL Server.

```bash
git clone https://github.com/igormcr/EnergyManagement.git
cd EnergyManagement
```

Set the SQL Server connection string (`ConnectionStrings:DefaultConnection`) in `appsettings.Development.json` or via user-secrets, then apply the migrations and run:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=TsaEnergy;Trusted_Connection=True;TrustServerCertificate=True"
dotnet ef database update
dotnet run
```

> DevExpress packages are referenced by the project; restore may require the DevExpress NuGet feed configured on your machine.
