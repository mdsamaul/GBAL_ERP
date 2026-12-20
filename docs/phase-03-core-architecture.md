# Phase 03 — GCTL Core Architecture & Platform Foundation

## Architecture overview

The solution remains a modular monolith with the existing five projects:

- **GCTL.Core** owns domain contracts, shared primitives, metadata, designer
  definitions, connection-profile contracts, and module identifiers.
- **GCTL.Service** owns application use cases, orchestration, DTO mapping, and
  validation.
- **GCTL.Data** owns EF Core, persistence, SQL Server integration, and
  infrastructure implementations.
- **GCTL.Api** owns HTTP endpoints and API composition.
- **GCTL.Web** owns MVC presentation, views, and UI assets.

Phase 03 adds contracts only. It does not add business entities, database
tables, SQL execution, or implementations of future ERP modules.

## Dependency rules

```text
GCTL.Api ───────> GCTL.Service ───────> GCTL.Core
    │                   ▲
    └──> GCTL.Data ─────┘
             │
             └────────────────────────> GCTL.Core

GCTL.Web ───────> GCTL.Service
    └───────────> GCTL.Data

GCTL.Core.Tests ───────────────> GCTL.Core
GCTL.Service.Tests ────────────> GCTL.Service
GCTL.IntegrationTests ─────────> GCTL.Api, GCTL.Web
```

Core has no references to Data, Web, or API. Core contracts may describe
infrastructure ports, but provider and persistence implementations belong in
Data. Service coordinates those contracts; API and Web are composition and
presentation layers.

## Result and error contracts

`GCTL.Core.Results.Result` represents a successful or failed operation without
a value; `Result<T>` carries a value on success. Failures carry a categorized
`GCTL.Core.Errors.Error` with a stable code and safe message. Categories cover
general failure, validation, not-found, conflict, unauthorized, and forbidden
outcomes. Result factories enforce the success/error invariant.

## Pagination design

`PageRequest` remains the shared validated page/page-size primitive.
`PaginationRequest` extends it with normalized search and sort metadata,
without duplicating page-bound validation. Page sizes are bounded to 100.
`PaginationResponse<T>` carries a read-only item list, current page, page size,
64-bit total-record/page counts, and navigation flags. Response construction
validates totals and that a page does not exceed its requested size.

Legacy DataTables request models remain available for the existing grid path;
new application contracts should use `PaginationRequest` and
`PaginationResponse<T>`.

## Audit metadata

`IEntity` defines an entity identifier. `IAuditableEntity` standardizes
`CreatedAtUtc`, `UpdatedAtUtc`, `CreatedBy`, and `UpdatedBy`; the abstract
`Entity` base validates UTC timestamps and update ordering. `ISoftDeletable`
provides an opt-in soft-delete contract. These types do not configure EF Core
or alter the existing schema.

## Connection profile foundation

`ConnectionProfile` records an ID, display name, SQL Server provider,
environment, enabled state, and an opaque credential reference. It contains
no connection string or credential value. `IConnectionProfileStore` is the
metadata persistence port. Credential resolution and secret storage remain
infrastructure concerns; secret values must not be added to public DTOs,
responses, or logs.

## Designer foundation

`IDesignerDefinition` provides identity, name, and version for future designer
artifacts. `FieldDefinition` combines a field type, display configuration, and
validation metadata. `FormDefinition` and `FormSection` validate unique keys
and field references. This is metadata only; no form renderer, persistence,
arbitrary HTML, or executable expression support is introduced.

## Module boundaries

`ModuleId`, `ModuleDescriptor`, and `ModuleCatalog` declare boundaries for
Organization, Administration, Security, Product, Material, Supplier, Customer,
Purchase, Inventory, Production, Quality, Sales, Shipment, Finance, and
Reports. The catalog does not register services or implement business
behavior. Future modules should expose application contracts through Service
and keep persistence implementations in Data.

## Testing strategy

Core unit tests cover result/error invariants, pagination bounds and
calculations, UTC audit metadata, connection-profile credential references,
designer metadata validation, module catalog uniqueness, and Core assembly
dependency boundaries. Service and integration tests remain responsible for
use-case behavior and cross-project wiring in later phases.

## Future implementation roadmap

1. Identity permissions and audit persistence.
2. Connection manager and secret-provider adapters.
3. Database explorer and schema metadata.
4. Table and relationship designers.
5. Query/JOIN model, validation, and safe execution.
6. Server-side grids and pagination adapters.
7. Form and page designers.
8. Reports and API builder.
9. Workflow automation and index recommendations.
10. Deployment, security, and monitoring hardening.

Each phase must preserve the project boundaries and add database changes only
through separately reviewed migrations. The root solution remains
`GoodBagsAndAccessories.sln`.
