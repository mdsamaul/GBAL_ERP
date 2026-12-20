# GCTL ERP

A clean, reusable .NET 10 foundation for the GCTL ERP. It contains reusable application
building blocks, a generic MVC shell with ASP.NET Core Identity, and separate
API, MVC, service, and data projects. It does not contain the previous
logistics ERP's business code, database schema, seed data, documents, branding
assets, or workflows.

## Structure

```text
src/
  GCTL.Core                         Shared results and validation-safe primitives
  GCTL.Service                      Application services and registrations
  GCTL.Data                         EF Core SQL Server persistence foundation
  GCTL.Api                          ASP.NET Core Web API
  GCTL.Web                          ASP.NET Core MVC starter
tests/
  GCTL.Core.Tests
  GCTL.Service.Tests
  GCTL.IntegrationTests
```

Project directories, project files, assembly names, and namespaces use the
`GCTL.*` names. The existing `UserSecretsId` values are intentionally retained
so locally stored secrets remain available.

The Core and Service layers intentionally contain no company-specific entities
or workflows. Add those only when the new application's requirements are known.
The MVC project includes generic sign-in, sign-out, access-denied, and
change-password flows backed by ASP.NET Core Identity. It intentionally has no
public registration, default accounts, or business-specific roles and policies.
Existing users from the previous GCTL ERP are not migrated to this new Identity
database.

## Requirements

- .NET 10 SDK
- EF Core .NET CLI tools 10.0.x for database migrations
- SQL Server for persistence features

## Configure the database

The API and MVC projects use `ConnectionStrings:DefaultConnection` for
`ApplicationDbContext` (the MVC context also stores Identity data). For local
development on Windows, set a user environment variable through **Edit
environment variables for your account**:

- Variable name: `ConnectionStrings__DefaultConnection`
- Variable value:
  `Server=<your SQL Server host>,<port>;Database=GCTL_ERP_DB_GoodBagsAndAccessories_26;User Id=<your SQL login>;Password=<your SQL password>;TrustServerCertificate=True;MultipleActiveResultSets=true`

The launch profiles do not override this value. Restart Visual Studio after
adding or changing the variable. For deployments, configure the same variable
in the hosting environment's secret settings; do not put the password in
checked-in settings or the publish package.
The API liveness endpoint and MVC login page do not connect to the database
until an operation requires persistence. Identity schema migrations are
included. Apply pending migrations before deploying the MVC app:

```powershell
dotnet ef database update --project src\GCTL.Data\GCTL.Data.csproj --startup-project src\GCTL.Web\GCTL.Web.csproj
```

When changing the data model, create a new migration with
`dotnet ef migrations add <MigrationName>` using the same project arguments.

The base does not seed default users. For first-time local development, a
one-time setup page is available at `/Account/Setup` only in the Development
environment and from a loopback connection. It creates the first Identity
account and locks itself once any user exists. This route is not available in
Production; provision production users through a controlled administrative
workflow appropriate to the application.

## Shared MVC components

The shared layout includes a responsive, collapsible GCTL ERP sidebar, the
matching blue top navigation, breadcrumbs, account actions, and shared
client-side assets. The **Shared components** page demonstrates:

- Standard Select2 single- and multi-select inputs.
- Custom single- and multi-select controls, including their AJAX-capable
  initializer.
- The reusable DataTables-backed `_CustomGrid` with a generic example endpoint.
- Shared date/time, modal, validation, notification, and keyboard-navigation
  helpers. Replace the example data and configure each control for your app.

The component page is protected by authentication, like application pages.
Change the shared navigation and add application-specific pages as needed.

## Run

```powershell
dotnet restore GoodBagsAndAccessories.sln
dotnet run --project src\GCTL.Api\GCTL.Api.csproj
dotnet run --project src\GCTL.Web\GCTL.Web.csproj
```

The API exposes `/health` and a development-only OpenAPI document at
`/openapi/v1.json`. The MVC application is a separate, generic UI shell.
Run the MVC app locally and open `/Account/Setup` to create its first account.
After setup, sign in at `/Account/Login` with the username and password you
created; legacy GCTL ERP credentials will not work unless recreated in this
database.

## Git workflow

- `main` is the release branch; `dev` is the integration branch.
- Start each task from the latest `dev` and create a task branch named
  `feature/<task-name>` (for example, `feature/login-layout`):

  ```powershell
  git switch dev
  git pull --ff-only origin dev
  git switch -c feature/<task-name>
  ```

- Commit and push task work to its own branch, then open a pull request from
  `feature/<task-name>` into `dev`:

  ```powershell
  git add .
  git commit -m "<task summary>"
  git push -u origin feature/<task-name>
  ```

- Merge the task pull request into `dev`. Do not push task changes directly to
  `dev`. Keep the task branch until you have completed this post-merge sync:

  ```powershell
  git switch dev
  git pull --ff-only origin dev
  git switch feature/<task-name>
  git pull --no-rebase origin dev
  git push origin feature/<task-name>
  ```

- For the next task, always create a fresh branch from the latest `dev` and
  repeat this cycle. If `main` contains changes missing from `dev`, bring them
  into `dev` through a `main` → `dev` pull request before branching.
- Release from `dev` to `main` through a separate pull request. Never push
  task changes directly to `main` or `dev`.

## Test and build

```powershell
dotnet restore GoodBagsAndAccessories.sln
dotnet build GoodBagsAndAccessories.sln --no-restore
dotnet test GoodBagsAndAccessories.sln --no-build
```
"# GBAL_ERP" 
