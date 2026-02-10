# GA.TroutStocking.API

## Overview

`GA.TroutStocking.API` is a .NET 8 Web API that exposes trout stocking report data for Georgia. The API provides endpoints to retrieve all weekly stocking records, fetch records for the latest stocking date, search by date, county, or water body, and query distinct values used for filtering.

The solution follows a layered architecture (API → Application → Infrastructure → Domain) to keep HTTP concerns, business logic, and data access separated, ensuring maintainability and scalability.

## Solution Structure

- `src/GA.TroutStocking.Api`
  - ASP.NET Core Web API host.
  - Controllers (e.g., `WeeklyTroutStockingController`) define HTTP endpoints under `/api/...`.
  - Configuration is managed via `appsettings.json`. Use `appsettings.example.json` as a template for your configuration.

- `src/GA.TroutStocking.Application`
  - Application layer services and contracts.
  - Contains the main use-case service `WeeklyTroutStockingService` and abstractions such as `IWeeklyTroutStockingReadRepository`.

- `src/GA.TroutStocking.Infrastructure`
  - Data access and external concerns.
  - Implements Entity Framework Core `DbContext` (`GaTroutDbContext`) and persistence configuration.

- `src/GA.TroutStocking.Domain`
  - Domain entities and core models (e.g., `WeeklyTroutStocking`).

- `tests/GA.TroutStocking.Api.Tests`
  - Integration tests for HTTP endpoints (e.g., `WeeklyTroutStockingEndpointsTests`) using a custom host factory (`CustomWebApplicationFactory`).

## Configuration

To configure the application, create or update `src/GA.TroutStocking.Api/appsettings.json` using `src/GA.TroutStocking.Api/appsettings.example.json` as a starting point.

### Required Settings

- `ConnectionStrings:GaTrout` — SQL Server connection string for the `GA_Trout` database.

### Example Configuration

```json
{
  "ConnectionStrings": {
    "GaTrout": "Server=YOUR_SERVER;Database=GA_Trout;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## API Endpoints (high level)

Base route: `/api/weeklytroutstocking`

- `GET /api/weeklytroutstocking` — returns all records.
- `GET /api/weeklytroutstocking/latest-date` — returns records for the most recent stocking date.
- `GET /api/weeklytroutstocking/search?date=yyyy-MM-dd&county=...&waterBody=...` — searches by optional filters.
- `GET /api/weeklytroutstocking/dates` — returns distinct stocking dates (for filtering).

Notes:
- The `date` query parameter must be formatted as `yyyy-MM-dd`.

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that users can easily understand the purpose and functionality of the `GA.TroutStocking.API`.