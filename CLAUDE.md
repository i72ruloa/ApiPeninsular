# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is **Agsw.Peninsular.Api** — a warehouse/logistics management API built by Avant-Garde Software, S.L. It is a proprietary ASP.NET Core 2.2 application (C# 7.3, `netcoreapp2.2`) using the internal **TWCore** framework. The solution file is `PeninsularApi.sln`.

## Build Commands

```bash
# Build the entire solution
dotnet build PeninsularApi.sln

# Build only the API project
dotnet build "src/01 - Api/Agsw.Peninsular.Api/Agsw.Peninsular.Api.csproj"

# Run the API (from the project directory)
dotnet run --project "src/01 - Api/Agsw.Peninsular.Api/Agsw.Peninsular.Api.csproj"
```

There are no automated test projects or lint commands configured in this repository.

## Solution Structure

The solution uses a numbered-layer convention:

| Folder | Purpose |
|---|---|
| `src/01 - Api/` | HTTP layer: startup, controllers, filters, mappers, configuration |
| `src/02 - Business/` | Business logic classes (no HTTP dependencies) |
| `src/03 - Models/` | Shared DTOs, enums, request/response models |
| `src/04 - Data/` | DAL interfaces and SQL Server / Movex (DB2/AS400) implementations |
| `src/05 - Storages/` | Storage service abstraction |
| `src/06 - App/` | WPF desktop client (separate from API) |
| `src/98 - Tools/` | Test utilities, AS400 tools, command-line utilities |
| `settings/` | XML configuration files loaded at runtime |

Key projects within `01 - Api/`:

- **`Agsw.Peninsular.Api`** — entry point (`Program.cs`, `Startup.cs`)
- **`Agsw.Peninsular.Api.Common.Server`** — base classes: `ApiController`, `ApiControllerContainer<TRQ,TRS>`, `ApiResponse<T>`, `IApiRequest`
- **`Agsw.Peninsular.Api.Common`** — shared error handling, mappers, token helpers
- **`Agsw.Peninsular.Api.Controllers`** — concrete MVC controllers
- **`Agsw.Peninsular.Api.Mappers`** — Swagger/model mapper document filters
- **`Agsw.Peninsular.Api.Configuration`** — configuration loading helpers

## Architecture

### Request Lifecycle

1. **`Startup.cs`** wires up CORS (allow all), `ApiFilterAttribute`, `OperationCancelledExceptionFilter`, response compression, and Swagger.
2. **`ApiRequest`** middleware (`UseApiRequest`) extracts per-request metadata from HTTP headers (company, division, culture, currency, trace flags, mapping group).
3. Controllers inherit from **`ApiController`** which exposes `ApiRequest`, `FillWebClientInfo()`, and grouped logging/tracing helpers.
4. All controller action methods return a typed `RS` object directly; `ApiFilterAttribute` wraps the return value into `ApiResponse<T>` with `Status = Ok` or catches exceptions and returns `Status = Error`.

### Async Queue + Cache Pattern (`ApiControllerContainer<TRQ,TRS>`)

Several controllers delegate to a **business service** via RabbitMQ queues rather than calling business logic in-process. The flow:

1. Controller creates an `ApiControllerContainer<TRQ,TRS>` configured with a `QueueName` and `CacheName`.
2. `SendAndReceiveAsync` sends the request to the queue and simultaneously stores it in the TWCore cache, then awaits the response (timeout configured via `WaitForResponseTimeoutInSec`).
3. `ApiQueueServerListener` subscribes to the response queue; when a response arrives it stores it in cache and signals the waiting task.
4. Async variants (`SendInternalRequestAsync` / `GetInternalResponseAsync`) allow polling — the client polls until the engine places the response in cache.

### Business Layer

Business classes in `src/02 - Business/` resolve their DAL dependencies directly from the TWCore injector:
```csharp
private readonly IDalCustomer _dalCustomer = Core.Injector.New<IDalCustomer>();
```
They return typed RS objects and use `Watch.Create(...)` for performance tracing at `LogLevel.Stats`.

### Dependency Injection

DI is handled entirely by **TWCore Injector**, not the ASP.NET Core DI container (except for `IApiRequest` and MVC services). Bindings are declared in `settings/injector.xml`, which maps:
- `IDalRegister` → `BackendDbDalRegister`, `RawMaterialsDbDalRegister`, `ErpPeninsularDbDalRegister`
- `IApiConfigurationLoader` → `FileApiConfigurationLoader` (singleton)
- `IStorage` → `Storage` (singleton)

### Configuration

Runtime configuration is layered:
- `Agsw.Peninsular.Api.config.json` — sets environment name, app name, and paths to `settings/settings.api.xml` and `settings/injector.xml`
- `settings/settings.api.xml` — database connection strings, cache addresses, log paths, ports
- `settings/injector.xml` — all TWCore DI bindings
- `settings/queues.xml` / `settings/queues.redis.xml` — RabbitMQ and Redis queue definitions
- `settings/caches.clients.xml` / `settings/caches.servers.xml` — TWCore cache topology
- `Core.GetSettings<T>()` — used in controllers/business to bind a settings XML node to a strongly-typed POCO at startup

### API Response Convention

Every endpoint returns `ApiResponse<T>`:
```csharp
public class ApiResponse<T> {
    public ApiResponseStatus Status { get; set; }  // Ok | Error
    public T Response { get; set; }                // on success
    public ErrorInfo Error { get; set; }           // on failure
}
```
Controllers return the raw RS type; `ApiFilterAttribute` wraps it. Errors are surfaced via `ErrorInfoWrapperException`.

### Ports

- **50124** — HTTP (Kestrel)
- **50457** — HTTPS with HTTP/1.1 + HTTP/2 (certificate: `pilato.es.pfx`)

### Data Modules

Three DAL registers are initialised at startup:
- **Backend** (`Agsw.Peninsular.Data.SqlServer`) — core warehouse data (REQ, PKG, INV, QRY schemas)
- **RawMaterials** (`Agsw.RawMaterials.Data.SqlServer`) — raw materials data
- **ErpPeninsular** (`Agsw.ErpPeninsular.Data.SqlServer`) — ERP / Movex (AS400/DB2) integration

Domain modules: Requirements (`REQ`), Pickings/Packaging (`PKG`), Inventories (`INV`), QueryAnalyzer (`QRY`), BatchOrders, Masters, Zebra device integration, Utils.

## Adding a New Endpoint

1. Add request/response model classes in the appropriate `src/03 - Models/` module.
2. Add a DAL interface method in `src/04 - Data/` and implement it in the SQL Server project.
3. Add or extend a business class in `src/02 - Business/` using `Core.Injector.New<IDal...>()`.
4. In the controller (`src/01 - Api/Agsw.Peninsular.Api.Controllers/`), add an action method that calls the business class and returns the RS type directly.
5. Decorate with `[HttpPost("route")]`, `[ApiExplorerSettings(GroupName = "v1")]`, `[FormatFilter]`, and `[ProducesResponseType(typeof(ApiResponse<MyRS>), 200)]`.
