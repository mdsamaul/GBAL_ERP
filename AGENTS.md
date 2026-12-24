# GoodBagsAndAccessories (GCTL ERP .NET 10) — Project Standards & Design Rules

Anyone (developer or AI agent) writing or modifying code in this repository **MUST** follow these exact conventions so every module has 100% consistent architecture, UI design, performance, and security.

## 1. Solution Structure
- `Libraries/GCTL.Core`: Shared contracts (`IRepository<T>`, `AppService<T>`), `BaseViewModel`, `DataTables`, `Helpers`, `Configurations`, `ViewModels/<Module>/`.
- `Libraries/GCTL.Data`: EF Core (`GCTL_ERP_DBContext` + `GCTL_ERP_DBContext.Partial.cs` + `GctlHrmContext` for Reverse Engineering into `Models/`, and `ApplicationDbContext` for ASP.NET Core Identity), `GenericRepository<T>`, `DapperContext`.
- `Libraries/GCTL.Service`: Business services (`<Module>Service` inheriting `AppService<TEntity>` and implementing `I<Module>Service`), registered in `UIs/GCTL.UI.Core/Extensions/ServiceCollectionExtensions.cs`.
- `UIs/GCTL.UI.Core`: ASP.NET Core MVC UI (`BaseController`, module controllers, `Views/<Module>/`, `wwwroot/js/pages/<module>.js`).
- `UIs/GCTL.Api`: ASP.NET Core Web API sharing `Libraries/` for mobile apps and external integrations.

## 2. Mandatory UI Design & Shared Components
- **Layout:** All pages use `UIs/GCTL.UI.Core/Views/Shared/_Layout.cshtml`. Never create separate custom layouts.
- **Module Views (`Views/<Module>/`):** Follow the exact partial structure:
  - `Index.cshtml`, `_Setup.cshtml` (or `Setup.cshtml`), `_Grid.cshtml`, `DeleteModal.cshtml`.
  - Reuse shared partials in `Views/Shared/`: `_Toolbars.cshtml` (rendered at **both top and bottom** for Save/Edit/Clear/Delete/Print), `_BottomNavigation.cshtml`, `_PageHeader.cshtml`, `_CustomGrid.cshtml`, `_DynamicFieldColumn.cshtml`, `_Auditing.cshtml`, `DeleteModal.cshtml`, `_ConfirmDelete.cshtml`, `_CustomButton.cshtml`.
- **Styles:** Use the existing shared CSS (`layout.css`, `toolbars.css`, `custom-datatable.css`, `site.css`, `gctl-shell.css`, `selectCSS.css`, `Loading.css`). Do not introduce conflicting UI frameworks or custom themes.

## 3. Performance, Pagination & Controls (Zero Buffering)
- **Grids:** Always use server-side DataTables pagination via `$.baseGrid.init({ serverSide: true, pageLength: 10, order: [[1, "desc"]], ... })` (`custom-datatable.js`) and backend `PaginationService` / `Skip`/`Take`, defaulting to **newest-created first (`OrderByDescending`)** so newly created items always appear at the top.
- **Dropdowns (Single & Multiple):** Always use `.custom-select-single` or `.custom-select-multi` (`custom-select-2.js`). For large tables (Employees, Customers, Users, etc.), **never** dump all rows into `ViewBag` on `Index()`; use `data-ajax-url="/Lookup/<Endpoint>"` and `data-page-size="10"` so dropdowns load **10 items per page** on demand.
- **Date Pickers:** Always use the shared `flatpickr` / `flatpickrHelper` (`flatpickerauto.js`).

## 4. Dynamic VirtualPath, Permissions & Security
- **VirtualPath:** Never hardcode sub-directory prefixes in URLs or JS. Use `~/...` in Razor and root-relative `/Controller/Action` in JS (automatically rewritten by `window.resolveUrl` and `UseAppVirtualPath`).
- **Controllers & Permissions:** Module controllers inherit `BaseController`, use `[ModulePermission]` / `[ActionPermission]` or `IPermissionService`, and support `SuperAdmin`/`Admin` roles. Never hardcode personal usernames (e.g., no hardcoded developer names).
- **Connection Strings & Git Encryption:** Connection strings are decrypted at runtime via `ConnectionEncryptor.DecryptConnectionString`. Plain-text passwords in `appsettings*.json` are automatically encrypted to `ENC(...)` by `.git/hooks/pre-commit` and `EncryptPublishSettings.ps1`.
- **Database Reverse Engineering:** Add new EF Core entities to `Libraries/GCTL.Data/Models/` and `GCTL_ERP_DBContext` (custom overrides in `GCTL_ERP_DBContext.Partial.cs`) so EF Core Power Tools / `dotnet ef dbcontext scaffold` continues to work cleanly.
