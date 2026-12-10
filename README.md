# Charlotte Pipe Demo

A small .NET 10 application for managing products, distribution locations, and multi-item orders.

The project demonstrates a layered application with:

- Blazor WebAssembly and MudBlazor
- ASP.NET Core MVC controllers
- Application services with dependency injection
- Entity Framework Core and SQL Server LocalDB
- Shared request and response contracts
- Swagger UI
- xUnit tests and GitHub Actions CI

## Application Preview

| Dashboard | GitHub Actions Pipeline |
| --- | --- |
| ![Dashboard screenshot](docs/images/dashboard.png) | ![Pipeline screenshot](docs/images/pipeline.png) |

These screenshots highlight the application experience and pull-request validation pipeline.

## Architecture

```mermaid
flowchart LR
    Client[Blazor WebAssembly<br/>MudBlazor] -->|HTTP/JSON| Controllers[ASP.NET Core<br/>Controllers]
    Controllers --> Services[Application Services]
    Services --> Data[EF Core / SQL Server LocalDB]
    Client --> Contracts[Shared Request/Response<br/>Contracts]
    Controllers --> Contracts
```

### Client

`CharlottePipe.Demo.Client` contains the dashboard, MudBlazor components, new-order dialog, and `OrdersApiClient`. The client communicates with the server over HTTP and does not access the database directly.

### Server

`CharlottePipe.Demo.Server` uses ASP.NET Core controllers. Controllers handle HTTP concerns while services contain querying, validation, order creation, and cost aggregation logic.

Services include:

- `CatalogService` — products and locations
- `OrderService` — order queries and creation
- `CostService` — daily cost aggregation

### Contracts

`CharlottePipe.Demo.Contracts` contains persistence-independent classes shared by the client and server:

```text
Request/
├── CreateOrderRequest.cs
└── CreateOrderItemRequest.cs

Response/
├── CreateOrderResponse.cs
├── DailyProductCostResponse.cs
├── LocationResponse.cs
├── OrderItemResponse.cs
├── OrderResponse.cs
└── ProductResponse.cs
```

Contracts use getter/init properties and XML documentation. Server entity models remain private to the server project.

## API

The server exposes the following routes:

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/products` | Returns active products. |
| `GET` | `/api/locations` | Returns distribution locations. |
| `GET` | `/api/orders` | Returns orders with items, locations, and totals. |
| `GET` | `/api/orders/cost-by-product-type?days=7` | Returns daily costs grouped by product category. |
| `POST` | `/api/orders` | Creates a multi-item order. |

Swagger UI is available at `/swagger` when the server is running.

Order creation validates the location, item list, quantities, and active products. Product prices are read from the database instead of being trusted from the client. Invalid requests throw a validation exception in the service layer and return `400 Bad Request` from the controller.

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

## Data

The server uses EF Core 10 with SQL Server LocalDB. On startup it applies pending migrations and seeds demo products, locations, sample orders, and historical order data.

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

The default database is `CharlottePipeDemo`. Its connection string is in:

```text
CharlottePipe.Demo.Server/appsettings.json
```

## Local Development

### Prerequisites

- Visual Studio 2026 or the .NET 10 SDK
- SQL Server LocalDB
- Git

### Run the application

1. Open `CharlottePipe.Demo.slnx`.
2. Start the server and client projects.
3. Confirm the API is available at `https://localhost:7040`.
4. Open the client dashboard.
5. Use **New order** to create a multi-item order.

The client API URL is configured in:

```text
CharlottePipe.Demo.Client/wwwroot/appsettings.json
```

### Build and test

```powershell
dotnet restore CharlottePipe.Demo.slnx
dotnet build CharlottePipe.Demo.slnx --configuration Release --no-restore
dotnet test CharlottePipe.Demo.slnx --configuration Release --no-build
```

## Repository Layout

```text
CharlottePipe.Demo/
├── .github/workflows/build.yml       # Pull-request build and test workflow
├── CharlottePipe.Demo.Client/        # Blazor WebAssembly UI
├── CharlottePipe.Demo.Contracts/     # Shared request/response contracts
├── CharlottePipe.Demo.Server/        # Controllers, services, data, and entities
├── CharlottePipe.Demo.Tests/         # xUnit tests
├── CharlottePipe.Demo.slnx
└── README.md
```

## CI

`.github/workflows/build.yml` runs for pull requests targeting `master` and performs restore, Release build, and test execution with .NET 10.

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
