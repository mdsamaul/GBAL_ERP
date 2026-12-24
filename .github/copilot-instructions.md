# Copilot & Coding Instructions

Follow all rules in `AGENTS.md` at the repository root:
1. Keep the `Libraries/` (`GCTL.Core`, `GCTL.Data`, `GCTL.Service`) and `UIs/` (`GCTL.UI.Core`, `GCTL.Api`) architecture.
2. Reuse `_Layout.cshtml`, `_Toolbars.cshtml`, `_CustomGrid.cshtml`, `_Auditing.cshtml`, `DeleteModal.cshtml`, `custom-select-2.js`, `custom-datatable.js`, and `flatpickerauto.js` for 100% consistent UI design.
3. Use server-side pagination (`pageLength: 10`) for grids and `LookupController` (`data-ajax-url="/Lookup/..." data-page-size="10"`) for large single/multi dropdowns so pages load in milliseconds.
4. Never hardcode `VirtualPath` prefixes or personal usernames; inherit `BaseController` and use `IPermissionService` / `[ModulePermission]`.
5. Keep `GCTL_ERP_DBContext` + `GCTL_ERP_DBContext.Partial.cs` compatible with EF Core reverse engineering.
