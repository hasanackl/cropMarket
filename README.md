# CropTrader – Farmer-to-Consumer Marketplace

A web application where farmers publish their products and consumers order them directly, without an intermediary.
Payment is cash on delivery; the platform records the order, keeps the stock correct and lets both sides follow the order status.

> Graduation project, Software Engineering, Altınbaş University (2026–2027).
> The project is called **CropTrader** in the report. The repository and the code use the name **CropMarket**
> (`CropMarket.slnx`, `CropMarket.API`, `CropMarket.Web`).
>
> **Final version:** tag [`v1.0.0`](https://github.com/hasanackl/cropMarket/releases/tag/v1.0.0), verified from a fresh clone
> (build, 42/42 tests, main use case) – see [final verification](docs/testing/test-results.md#8-week-9-final-verification).

![Listing detail with the order form](docs/screenshots/04-order.jpg)

## Project Overview

CropTrader consists of a React + TypeScript single-page client, an ASP.NET Core Web API (.NET 10) and a SQL Server
database. A farmer registers, creates listings with price, stock, city and an optional photo, and manages the orders
that arrive. A consumer searches the listings, places an order with a delivery address and follows its status
(Pending → Preparing → Delivered, or Cancelled). The API enforces every rule – roles, ownership, quantity limits and
stock – so the data stays correct even if a request does not come from the web client.

## Problem

Agricultural products usually pass through several intermediaries before they reach the consumer. Across 61 countries,
farmers receive only about 27% of what consumers spend on food eaten at home (Yi et al., 2021). Small farmers have few
low-cost ways to sell directly, and consumers who want to buy from producers have no simple place to find them.
Short food supply chains – few or no intermediaries – are one answer to this (Renting et al., 2003), and for small
farmers the main barriers to digital tools are cost and digital skills (Gumbi et al., 2023).

## Objectives

1. Let users register and log in as a **farmer** or a **consumer**.
2. Let farmers create, edit and photograph product listings with price, available quantity and location.
3. Let consumers browse and search listings and place orders directly.
4. Update the available stock automatically and safely, also when two orders arrive at the same time.
5. Let farmers see incoming orders and update their status; notify them of new orders.
6. Let consumers change or cancel pending orders.
7. Record cash on delivery as the payment method of every order.

## Main Features

| ID | Feature | Status | Evidence |
|---|---|---|---|
| FR-01 | Registration and login as farmer or consumer (JWT) | Pass | TC01–TC03, TC24, TC34, UI-01 |
| FR-02 | Create a listing (price, unit, stock, city, category) | Pass | TC08, TC26, TC35, UI-02 |
| FR-03 | Browse, search and filter listings (server-side) | Pass | TC06, TC07, TC29, UI-03 |
| FR-04 | Place an order, cash on delivery | Pass | TC11, TC16, TC29, UI-05 |
| FR-05 | Stock reduced in the same transaction, protected by a concurrency token | Pass | TC11, TC14, TC17, TC21, TC31 |
| FR-06 | Farmer sees received orders and moves their status forward | Pass | TC19, TC20, TC29, UI-06, UI-07 |
| FR-07 | Consumer edits a pending order | Pass | TC22 |
| FR-08 | Consumer cancels a pending order; the stock is returned | Pass | TC21 |
| FR-09 | New-order notification bell for the farmer | Pass | TC23, UI-06 |
| FR-10 | Farmer views and edits own listings | Pass | TC09, TC10, TC36 |
| FR-11 | 81 provinces of Türkiye stored in the database | Pass | TC07, TC08, UI-09 |
| FR-12 | One listing photo (JPG, PNG or WebP, max. 2 MB) | Partial – size limit checked in the browser; file type only checked by extension | UI-02, UI-10 |
| FR-13 | Change password | Pass | TC04, TC05 |
| FR-14 | Automatic logout when the token expires | Pass | UI-12 |
| NFR-01 | Search answers in under 2 s with 1,000+ listings | Pass (API level, p95 ≤ 32.1 ms) | TC32 |
| NFR-02 | Invalid quantities are rejected and the stock does not change | Pass | TC12–TC15, TC30, TC33, TC35, TC36 |
| NFR-03 | Only farmers create listings; users only change their own data | Pass | TC09, TC18, TC25–TC28 |

TC = automated test, UI = manual browser test. Full list: [docs/testing/test-results.md](docs/testing/test-results.md).
The interface is available in English and Turkish.

## Architecture

![Final architecture](docs/design/architecture.png)

The browser talks only to the Web API (HTTP + JSON, `Authorization: Bearer <JWT>`); everything on the right of the trust
boundary is checked again on the server. Controllers call the application services through interfaces (dependency
injection). The services hold the business rules and reach the database only through `IAppDbContext`, which the
Persistence project implements with Entity Framework Core. An order and its stock change are saved in one transaction,
and the `RowVersion` column on `Listing` makes a conflicting order fail instead of overselling the stock.
Every error leaves the API as a `ProblemDetails` response. Photos are saved under `wwwroot/uploads` and served as
static files. There are no external services.

![Final data model](docs/design/er-diagram.png)

Compared with the Week 3 design, the services moved from next to EF Core into the Application layer, and a City table,
listing photos, order cancelling, notifications and a global error handler were added. Design decisions:
[docs/design/design-decisions.md](docs/design/design-decisions.md) · endpoints: [docs/design/component-interfaces.md](docs/design/component-interfaces.md).

## Technology Stack

| Layer | Technology | Used for |
|---|---|---|
| Backend | ASP.NET Core Web API, .NET 10 (C#) | REST endpoints, validation, ProblemDetails |
| Security | JWT bearer authentication, BCrypt | Login tokens with role, password hashing |
| Data | Entity Framework Core 10, SQL Server Express LocalDB | Migrations, transactions, optimistic concurrency |
| Frontend | React 19, TypeScript, Vite, React Router, Tailwind CSS, Font Awesome, i18next | Single-page client, EN/TR |
| Tests | xUnit, `WebApplicationFactory`, SQL Server LocalDB test database | Service, API, concurrency, boundary and timing tests |
| Tooling | `global.json`, local `dotnet-ef` tool, `.nvmrc`, Swagger, GitHub Issues and pull requests | Reproducible setup, API exploration, tracking |

## Installation

Tested on Windows 11 with .NET SDK 10.0.401, SQL Server 2025 Express LocalDB, Node.js 22.20.0 and npm 10.9.3.
LocalDB is Windows-only. Full guide with expected output and common problems:
[docs/installation/installation-guide.md](docs/installation/installation-guide.md) · tested versions:
[docs/installation/dependencies.md](docs/installation/dependencies.md).

```cmd
git clone https://github.com/hasanackl/cropMarket.git
cd cropMarket
dotnet tool restore
cd Presentation\CropMarket.Web
npm ci
cd ..\..
```

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `Jwt:Key` | .NET user secrets (never committed) | `dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>" --project Presentation/CropMarket.API`. Without it the API stops with “Jwt:Key is missing”. |
| Connection string | `Presentation/CropMarket.API/appsettings.json` | `(localdb)\MSSQLLocalDB`, database `CropMarketDb`, Windows authentication |
| JWT issuer, audience, lifetime | `appsettings.json` (`Jwt:*`) | Token lifetime 60 minutes |
| Allowed web origin | `appsettings.json` (`Cors:AllowedOrigins`) | `http://localhost:5173` |
| API address for the web client | `Presentation/CropMarket.Web/.env.development` | Template: `.env.example` (`VITE_API_URL`) |

## Running the Project

```cmd
dotnet ef database update --project Infrastructure/CropMarket.Persistence --startup-project Presentation/CropMarket.API
dotnet run --project Presentation/CropMarket.API --launch-profile http
```

The migrations create the database and the 81 provinces. The API listens on http://localhost:5045
(Swagger: http://localhost:5045/swagger; example requests: `Presentation/CropMarket.API/CropMarket.API.http`).

In a second Command Prompt:

```cmd
cd Presentation\CropMarket.Web
npm run dev
```

Open http://localhost:5173.

## Running Tests

```cmd
dotnet test Tests/CropMarket.Tests
```

The tests create their own LocalDB database `CropMarketTestDb` from the migrations. Latest run: **42 passed, 0 failed**
(36 test methods). They cover the service rules, the API (401/403/ProblemDetails, complete order flow), concurrent
orders, search time with 1,000 extra listings and boundary cases. Boundary tests found three real defects
(three-decimal order quantities, a 500 error on a double sign-up, three-decimal listing stock); each was fixed and retested.
Test plan: [docs/testing/test-plan.md](docs/testing/test-plan.md) · results: [docs/testing/test-results.md](docs/testing/test-results.md) ·
fresh-clone check: [docs/testing/reproducibility-results.md](docs/testing/reproducibility-results.md).

## Usage

A typical session with two browsers (or one normal and one private window):

1. **Farmer:** Register → choose “I'm a farmer” → **+ New Listing**: “Onion”, Vegetables, 30 TL/kg, 80 kg, Ankara, add a photo → **Publish listing**.
2. **Consumer:** Register as a consumer → search “onion” or choose Ankara → open the listing → quantity 10, delivery address → **Place order**. The page shows “You will pay ₺300.00 on delivery” and the stock drops to 70 kg.
3. **Farmer:** the bell shows “Steve ordered 10 kg of Onion” → **Received Orders** → set the status to Preparing, then Delivered.
4. **Consumer:** **My Orders** shows the order as Delivered. A pending order can still be changed or cancelled here.

## Screenshots / Demo

| | |
|---|---|
| ![Register](docs/screenshots/01-register.jpg) Register with a role | ![New listing](docs/screenshots/02-new-listing.jpg) New listing with live preview |
| ![Search](docs/screenshots/03-search.jpg) Search by city | ![Order](docs/screenshots/04-order.jpg) Order form, cash on delivery |
| ![Notification](docs/screenshots/05-farmer-notification.jpg) Farmer's notification bell | ![Received orders](docs/screenshots/06-received-orders.jpg) Received orders |
| ![My orders](docs/screenshots/07-my-orders.jpg) Consumer's order status | ![Turkish](docs/screenshots/08-turkish.jpg) Turkish interface |
| ![Session expired](docs/screenshots/09-session-expired.jpg) Automatic logout | ![Swagger](docs/screenshots/10-swagger.jpg) API in Swagger |

Personal data in the screenshots is blurred. More evidence per week: [`evidence/`](evidence/).
The 8-minute demonstration plan is in [docs/presentation/demo-plan.md](docs/presentation/demo-plan.md).

## Repository Structure

```text
CropMarket.slnx                 solution
global.json, dotnet-tools.json  pinned .NET SDK and local dotnet-ef tool
Core/
  CropMarket.Domain/            entities (User, Listing, Order, City) and enums
  CropMarket.Application/       Features/ (Auth, Listings, Orders, Cities): services, requests, DTOs, results
                                Common/Interfaces (IAppDbContext, IPasswordHasher, ITokenService), Common/Rules (QuantityRules)
Infrastructure/
  CropMarket.Persistence/       AppDbContext, entity configurations, migrations, 81-city seed
  CropMarket.Infrastructure/    BCrypt password hashing, JWT token service
Presentation/
  CropMarket.API/               controllers, error handling, image storage, Program.cs, .http examples
  CropMarket.Web/               React + TypeScript client (.nvmrc, .env.example)
Tests/
  CropMarket.Tests/             Services/, Api/, Performance/, Robustness/
docs/                           requirements, design, installation, testing, development stages, weekly progress, presentation, screenshots
evidence/                       screenshots and logs collected each week (week-04 … week-09)
```

A guide to the documents is in [docs/README.md](docs/README.md).

## Known Limitations

* Tested on Windows only (SQL Server Express LocalDB) and installed from a fresh clone by the developer, not by a second person.
* The React client has no automated tests; its screens were checked manually.
* Search time (NFR-01) was measured inside the API test process, without network and browser time.
* A photo is accepted by file extension and size; its content is not inspected.
* Notifications are loaded when a page opens; they are not pushed in real time.
* Photos are stored on the API's local disk, not in cloud storage.
* An order contains one listing only (no shopping cart); payment is cash on delivery and is not processed by the platform.
* The system was evaluated with sample data, not with real farmers and consumers.

## Future Improvements

* Online payment through a payment provider, and delivery tracking.
* A mobile application that reuses the existing REST API.
* A shopping cart with several listings per order.
* Real-time notifications (for example with SignalR) and e-mail confirmations.
* Cloud storage for photos and a portable database setup (Docker or PostgreSQL) for Linux and macOS.
* Automated tests for the React client and a CI pipeline on GitHub Actions.
* Price suggestions based on past listings and orders.

## Authors

**Hasan Açıkel** – Software Engineering, Altınbaş University. Requirements, design, implementation, tests and documentation.
Supervisor: Dr. F. Kuzey Edes Huyal.

## References

* Yi, J., Meemken, E.-M., Mazariegos-Anastassiou, V., et al. (2021). Post-farmgate food value chains make up most of consumer food expenditures globally. *Nature Food, 2*(6), 417–425. https://doi.org/10.1038/s43016-021-00279-9
* Renting, H., Marsden, T. K., & Banks, J. (2003). Understanding alternative food networks: Exploring the role of short food supply chains in rural development. *Environment and Planning A, 35*(3), 393–411. https://doi.org/10.1068/a3510
* Gumbi, N., Gumbi, L., & Twinomurinzi, H. (2023). Towards sustainable digital agriculture for smallholder farmers: A systematic literature review. *Sustainability, 15*(16), 12530. https://doi.org/10.3390/su151612530
* Nottingham, M., Wilde, E., & Hollenbeck, S. (2023). *Problem details for HTTP APIs* (RFC 9457). IETF. https://www.rfc-editor.org/rfc/rfc9457
* Microsoft. (n.d.). *Handling concurrency conflicts – EF Core*. https://learn.microsoft.com/en-us/ef/core/saving/concurrency
* Microsoft. (n.d.). *Safe storage of app secrets in development in ASP.NET Core*. https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets
* Microsoft. (n.d.). *Integration tests in ASP.NET Core*. https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests

All sources used in the project: [docs/references.md](docs/references.md).
