# Global Logistics Management System (GLMS)

## Project Overview

The Global Logistics Management System (GLMS) is an enterprise-grade, cloud-native application for TechMove Logistics. Built across three phases, Part 3 decouples the system into a **Service-Oriented Architecture (SOA)**, containerises it with Docker, and adds automated integration testing.

---

## What's New in Part 3

- **GLMS.Api** — Dedicated ASP.NET Core Web API (backend service layer)
- **GLMS.Web** — Refactored MVC frontend (zero direct database access)
- **Firebase Authentication** — Secure login before accessing any page
- **Automated Integration Tests** — 17 tests across Clients, Contracts, Service Requests
- **Docker Compose** — Full containerisation of DB, API, and Web App

---

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | ASP.NET Core MVC (.NET 10.0) |
| Backend API | ASP.NET Core Web API (.NET 10.0) |
| Authentication | Firebase Auth (JWT) |
| Database | SQL Server 2022 (Docker) |
| ORM | Entity Framework Core 10 |
| UI | Bootstrap 5 |
| Testing | xUnit + WebApplicationFactory |
| Containerisation | Docker & Docker Compose |
| API Docs | Swagger / OpenAPI |
| Currency | ExchangeRate API |

---

## System Architecture

```
[Browser]
    │
    ▼
[GLMS.Web — MVC Frontend]  ← Firebase JWT auth
    │  HttpClient calls
    ▼
[GLMS.Api — Web API]       ← Swagger UI
    │  EF Core
    ▼
[SQL Server — Docker Container]
```

---

## Project Structure

```
PoePartTwo/
├── GLMS.Web/               # MVC Frontend
│   ├── Controllers/
│   ├── Views/
│   ├── Services/           # ApiService (HttpClient wrapper)
│   └── Dockerfile
├── GLMS.Api/               # Web API Backend
│   ├── Controllers/
│   ├── Repositories/
│   ├── Models/
│   ├── Data/
│   └── Dockerfile
├── GLMS.Tests/             # Integration Tests
│   ├── ClientsIntegrationTests.cs
│   ├── ContractsIntegrationTests.cs
│   ├── ServiceRequestsIntegrationTests.cs
│   └── CustomWebApplicationFactory.cs
├── docker-compose.yml
└── PoePartTwo.sln
```

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/clients` | Get all clients |
| GET | `/api/clients/{id}` | Get client by ID |
| POST | `/api/clients` | Create client |
| GET | `/api/contracts` | Get all contracts (`?status=`) |
| GET | `/api/contracts/{id}` | Get contract by ID |
| POST | `/api/contracts` | Create contract |
| PATCH | `/api/contracts/{id}/status` | Update status |
| GET | `/api/servicerequests` | Get all requests (`?contractId=`) |
| GET | `/api/servicerequests/{id}` | Get request by ID |
| POST | `/api/servicerequests` | Create request |

Swagger UI: `http://localhost:5110/swagger`

---

## How to Run (Docker — Recommended)

```bash
# 1. Clone the repo
git clone https://github.com/EMKNDW/prog7311-g1-2026-part2-ST10266958.git

# 2. Navigate to solution root
cd PoePartTwo

# 3. Build and start all containers
docker compose up --build

# 4. Access
#    Web App:  http://localhost:5202
#    Swagger:  http://localhost:5110/swagger
```

> **Note:** SQL Server takes ~60 seconds to initialise on first boot. The API will retry automatically. If the web app shows an error on first login, wait 30 seconds and refresh.

---

## How to Run (Local Development)

```bash
# Terminal 1 — API
cd GLMS.Api
dotnet run --environment Development

# Terminal 2 — Web App
cd GLMS.Web
dotnet run
```

---

## Running Tests

```bash
dotnet test GLMS.Tests
```

Tests use an **in-memory database** — no SQL Server required.

| Test Class | Tests |
|---|---|
| ClientsIntegrationTests | 5 |
| ContractsIntegrationTests | 7 |
| ServiceRequestsIntegrationTests | 5 |

---

## Docker Containers

| Container | Role | Port |
|---|---|---|
| `sql-server-db` | SQL Server 2022 | 1433 |
| `glms-backend-api` | Web API | 5110 → 8080 |
| `glms-frontend-web` | MVC App | 5202 → 8080 |

---

## Environment Variables (docker-compose.yml)

| Key | Used By |
|---|---|
| `ConnectionStrings__GLMSDb` | API — SQL Server connection |
| `ApiBaseUrl` | Web — API base URL |
| `Firebase__ApiKey` | Web — Firebase login |
| `CurrencyApi__ApiKey` | Web — ExchangeRate API |

---

## Design Patterns

| Pattern | Where |
|---|---|
| Repository | GLMS.Api — all data access |
| Service Layer | GLMS.Api — business logic |
| Factory | Contract creation |
| Observer | Contract validation before service requests |
| Strategy | Currency conversion (live / fallback) |

---

## Author

| | |
|---|---|
| Name | Andisa Mzobe |
| Student Number | ST10266958 |
| Module | PROG7311 |

---

## References

- Microsoft Docs — ASP.NET Core, EF Core, HttpClient
- Firebase Authentication Docs
- ExchangeRate API Documentation
- https://refactoring.guru/design-patterns/observer/csharp/example
- https://medium.com/@lakstutor/strategy-pattern-in-c-from-basics-to-advanced-1091d6e2d9b4
