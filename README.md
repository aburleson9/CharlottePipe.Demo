# Charlotte Pipe Demo

A portfolio-style sample application demonstrating a layered .NET 10 solution for managing products, distribution locations, and multi-item orders.

The application is intentionally small enough to understand quickly, while showing the core practices used in production-oriented .NET applications:

- Blazor WebAssembly UI
- ASP.NET Core Web API
- Entity Framework Core data access
- SQL Server LocalDB
- Shared API contracts
- Multi-item order creation
- Automated unit testing
- GitHub Actions pull-request validation
- OpenAPI and Scalar API documentation

> **Portfolio note:** This project is designed to make the separation between the UI, API, data, contracts, testing, and pipeline layers visible to reviewers.

## Application Preview

<!-- Replace these placeholders with screenshots committed under docs/images/. -->

| Dashboard | New Order Dialog |
| --- | --- |
| ![Dashboard screenshot](docs/images/dashboard.png) | ![New order dialog screenshot](docs/images/new-order-dialog.png) |

| Scalar API Documentation | GitHub Actions Build |
| --- | --- |
| ![API documentation screenshot](docs/images/api-documentation.png) | ![Pipeline screenshot](docs/images/pipeline.png) |

If the images are not available yet, the links above act as a screenshot checklist. Recommended captures are the dashboard, the multi-item order dialog, the Scalar endpoint page, and a successful pull-request workflow.

## Layered Design

### 1. UI layer — `CharlottePipe.Demo.Client`

**Technology:** Blazor WebAssembly, MudBlazor, typed `HttpClient`

The UI layer is responsible for presentation and user interaction. It does not access Entity Framework or SQL Server directly.

Key responsibilities:

- Render the operations dashboard.
- Display product cards and recent orders.
- Display the seven-day cost-by-product-type bar chart.
- Open the MudBlazor new-order dialog.
- Load product and location selector data through `OrdersApiClient`.
- Allow multiple product/quantity lines on a new order.
- Show loading, validation, API-error, and success states.

Important files:

- `CharlottePipe.Demo.Client/Pages/Home.razor`
- `CharlottePipe.Demo.Client/Pages/NewOrderDialog.razor`
- `CharlottePipe.Demo.Client/Services/OrdersApiClient.cs`
- `CharlottePipe.Demo.Client/wwwroot/index.html`

The client is configured with the server URL from `wwwroot/appsettings.json` and uses MudBlazor providers in `App.razor`.

### 2. API layer — `CharlottePipe.Demo.Server/Program.cs`

**Technology:** ASP.NET Core Minimal APIs on .NET 10

The API layer exposes HTTP endpoints and coordinates validation, persistence, and response mapping.

Available endpoints:

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` | `/api/products` | Returns active products. |
| `GET` | `/api/locations` | Returns distribution locations. |
| `GET` | `/api/orders` | Returns orders with items, location, and totals. |
| `GET` | `/api/orders/cost-by-product-type?days=7` | Returns daily cost grouped by product category. |
| `POST` | `/api/orders` | Creates a multi-item order. |
| `GET` | `/openapi/v1.json` | Returns the generated OpenAPI document. |
| `GET` | `/swagger` | Opens the Scalar interactive API documentation. |

The order endpoint validates:

- A valid location is supplied.
- At least one order item is included.
- Quantities are greater than zero.
- Products exist and are active.

Prices are read from the database when the order is created. This prevents the client from being trusted to determine the final unit price.

Example request:

```json
{
  "locationId": 1,
  "items": [
    { "productId": 1, "quantity": 120 },
    { "productId": 3, "quantity": 45 }
  ]
}
```

### 3. Data layer — `CharlottePipe.Demo.Server/Data`

**Technology:** Entity Framework Core 10, SQL Server LocalDB

The data layer owns the persistence model and database configuration.

Primary data sets:

- `Products`
- `Locations`
- `Orders`
- `OrderItems`

`AppDbContext` configures:

- Required properties and maximum lengths.
- Decimal precision for product and order-item prices.
- A unique order-number index.
- Restricted product and location deletes.
- Cascade delete from orders to order items.

```mermaid
erDiagram
    LOCATION ||--o{ ORDER : receives
    ORDER ||--|{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : included_in

    LOCATION {
        int Id PK
        string Name
        string City
        string State
    }

    ORDER {
        int Id PK
        string OrderNumber UK
        datetime OrderedAtUtc
        string Status
        int LocationId FK
    }

    ORDER_ITEM {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }

    PRODUCT {
        int Id PK
        string Name
        string Category
        decimal UnitPrice
        bool IsActive
    }
```

Database responsibilities are kept out of the client and contracts projects. The server applies migrations at startup and invokes `DatabaseSeeder` to create demo data.

### 4. Contracts layer — `CharlottePipe.Demo.Contracts`

The contracts project contains persistence-independent records shared by the client and server.

Examples:

- `ProductDto`
- `LocationDto`
- `CreateOrderRequestDto`
- `CreateOrderItemDto`
- `OrderDto`
- `OrderItemDto`
- `DailyProductCostDto`

This prevents the client from depending on server entity classes and gives both sides a clear API boundary.

The contracts layer is deliberately lightweight: it does not contain EF Core references, database logic, UI code, or HTTP behavior.

### 5. Client API service layer — `OrdersApiClient`

`OrdersApiClient` is the client-side gateway for HTTP calls. Components use this service instead of constructing request URLs throughout the UI.

Responsibilities:

- Call product, location, order, and chart endpoints.
- Deserialize JSON into shared DTOs.
- Submit create-order requests.
- Throw on unsuccessful order creation responses.

This keeps Razor components focused on UI state and user interaction.

### 6. Testing layer — `CharlottePipe.Demo.Tests`

**Technology:** xUnit and Microsoft.NET.Test.Sdk

The test project targets .NET 10 and references the contracts project.

Current tests verify:

- A create-order request can contain multiple order items.
- Product DTO values are preserved.
- Location DTO values are preserved.

Run the tests locally:

```powershell
dotnet test CharlottePipe.Demo.slnx --configuration Release
```

The tests are intentionally small, but they establish the test layer and provide a place to add API, validation, and data-layer tests as the application grows.

### 7. Pipeline layer — GitHub Actions

The workflow is located at:

```text
.github/workflows/build.yml
```

It runs for pull requests targeting `master` and performs:

1. Repository checkout.
2. .NET 10 setup.
3. Solution restore.
4. Release build.
5. Solution test execution.

```mermaid
flowchart TD
    PR[Pull request to master] --> Checkout[Checkout source]
    Checkout --> SDK[Install .NET 10]
    SDK --> Restore[dotnet restore]
    Restore --> Build[dotnet build --configuration Release]
    Build --> Tests[dotnet test --no-build]
    Tests --> Result{All checks pass?}
    Result -->|Yes| Ready[Ready for review]
    Result -->|No| Fix[Fix branch and push again]
```

The pipeline gives reviewers confidence that every pull request is at least restored, compiled, and tested before merge.

### 8. Documentation layer — OpenAPI and Scalar

The server uses the native .NET 10 OpenAPI support and Scalar for interactive documentation.

When the server is running:

- Scalar UI: `https://localhost:7040/swagger`
- OpenAPI JSON: `https://localhost:7040/openapi/v1.json`

This makes the API contract discoverable without requiring a separate Postman collection.

## Project Map

```text
CharlottePipe.Demo/
├── .github/
│   └── workflows/
│       └── build.yml                         # Pull-request CI pipeline
├── CharlottePipe.Demo.Client/                # Blazor WebAssembly UI
│   ├── Pages/
│   │   ├── Home.razor                        # Dashboard
│   │   └── NewOrderDialog.razor              # Multi-item order form
│   ├── Services/
│   │   └── OrdersApiClient.cs                 # Typed HTTP client
│   └── wwwroot/                               # Browser host and static assets
├── CharlottePipe.Demo.Contracts/             # Shared DTOs
│   └── OrderDtos.cs
├── CharlottePipe.Demo.Server/                 # ASP.NET Core API
│   ├── Data/
│   │   ├── AppDbContext.cs                    # EF Core model configuration
│   │   ├── DatabaseSeeder.cs                  # Demo data generation
│   │   └── Migrations/                        # Database schema history
│   ├── Models/                                # Persistence entities
│   └── Program.cs                             # API endpoints and startup
├── CharlottePipe.Demo.Tests/                  # xUnit test project
│   └── OrderDtosTests.cs
├── CharlottePipe.Demo.slnx                    # Solution definition
└── README.md                                  # Architecture and setup guide
```

## Local Development

### Prerequisites

- Visual Studio 2026 or .NET 10 SDK.
- SQL Server LocalDB, or a SQL Server instance configured with an equivalent connection string.
- Git.

### Start the application

1. Open `CharlottePipe.Demo.slnx`.
2. Set the server and client projects as the startup projects, or start them separately.
3. Confirm the API is available at `https://localhost:7040`.
4. Run the client at its configured HTTPS URL.
5. Open the dashboard and select **New order**.

The server applies pending EF Core migrations and seeds products, locations, sample orders, and historical orders on startup.

### Build and test from the command line

```powershell
dotnet restore CharlottePipe.Demo.slnx
dotnet build CharlottePipe.Demo.slnx --configuration Release --no-restore
dotnet test CharlottePipe.Demo.slnx --configuration Release --no-build
```

### Database

The default LocalDB database is:

```text
CharlottePipeDemo
```

The connection string is configured in:

```text
CharlottePipe.Demo.Server/appsettings.json
```

Do not use the demo connection string as a production secret-management pattern. A production deployment should use environment variables, user secrets, Azure Key Vault, or another managed secret provider.

## Skills Demonstrated

This sample application demonstrates:

- Layered application design.
- REST API design with Minimal APIs.
- EF Core relationship and constraint configuration.
- SQL Server schema migrations.
- Shared contracts between frontend and backend.
- Typed client-side HTTP access.
- Multi-item transactional order creation.
- UI state management for loading and errors.
- Component-based UI development with MudBlazor.
- OpenAPI documentation.
- Unit testing with xUnit.
- Pull-request build and test automation.
- Git branching and review-oriented development.

## Suggested Portfolio Enhancements

Potential next steps that would make the sample even stronger:

- TBD
