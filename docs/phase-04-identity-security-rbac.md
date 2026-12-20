# Phase 04 — Identity, Authentication, RBAC, and Audit Foundation

## Architecture

The existing modular monolith remains in place. Identity contracts are in
`GCTL.Core`; use cases, permission policies, and audit queries are in
`GCTL.Service`; ASP.NET Core Identity, EF Core persistence, and audit capture
are in `GCTL.Data`; HTTP endpoints and cookie composition are in `GCTL.Api`;
MVC identity and administration pages are in `GCTL.Web`.

```text
GCTL.Api ───────> GCTL.Service ───────> GCTL.Core
    │                   ▲
    └──> GCTL.Data ─────┘
             │
             └────────────────────────> GCTL.Core

GCTL.Web ───────> GCTL.Service
    └───────────> GCTL.Data
```

Core remains independent of Data, API, and Web. API and Web are composition
roots; neither endpoint handlers nor MVC controllers access the identity
stores directly for routine use cases.

## Identity and account lifecycle

`GCTLUser` extends `IdentityUser` with display/profile fields, an explicit
`UserAccountStatus`, and audit metadata. `GCTLRole` extends `IdentityRole`
with active, system, protected, and audit metadata. ASP.NET Core Identity
provides password hashing, normalized names, security stamps, lockout,
confirmation tokens, and multiple user-to-role assignments.

New users are created as `PendingActivation` and with unconfirmed email.
They cannot sign in until an authorized administrator activates the account
and the email is confirmed. Sign-in rejects inactive and pending accounts,
unconfirmed email, invalid credentials, and locked accounts. Responses use a
generic credential/account-unavailable message. Password hashes and security
stamps are not included in API DTOs.

The first-account setup page remains available only in Development and only
when the connection is loopback. It creates a user-selected password, assigns
the seeded Super Admin role, and does not create default credentials.
Deployment environments must create the initial privileged account through
an approved operational process; do not expose this Development-only setup.

## Authentication flow

The MVC application and API use ASP.NET Core Identity application cookies.
The API had no pre-existing token clients or token authentication scheme, so
this phase does not introduce a parallel JWT system.

```text
Client             API/Web            Identity service          Identity store
  |                   |                       |                       |
  |-- login + CSRF --->|                       |                       |
  |                   |-- authenticate ------>|-- verify/hash ------>|
  |                   |                       |<-- user + roles ------|
  |<-- secure cookie --|                       |                       |
  |                   |                       |                       |
  |-- request + cookie + permission ---------->|-- resolve grants --->|
  |<-- 200 / 401 / 403 ------------------------|                       |
```

Cookies are `HttpOnly`, `Secure`, `SameSite=Strict`, and have a 30-minute
sliding lifetime. Security stamps are revalidated every five minutes.
State-changing API requests require an antiforgery cookie and the
`X-CSRF-TOKEN` header; MVC uses global antiforgery validation for unsafe
methods. API authentication failures are 401 and authorization failures are
403 rather than login redirects. Production deployments must terminate TLS.

## Roles and permissions

The deterministic system-role catalog contains Super Admin, Administrator,
Management, Department Manager, Supervisor, Employee, and Auditor. Super
Admin and Administrator are protected from deletion/deactivation. No user or
password is seeded. The Super Admin role receives the built-in permission
catalog; other roles receive no implicit grants.

Permission identifiers have the `Module.Action` shape and are registered by
`IPermissionDefinitionProvider`. `IPermissionCatalog` merges module providers
and rejects duplicate identifiers. Dynamic `Permission:` authorization
policies resolve grants from active users, active roles, and explicit
role-permission rows. A permission definition alone never grants access.
Future modules can register a provider without changing authorization
handlers; new persisted permission definitions must also be included in a
reviewed migration.

The API exposes user and role operations behind permission policies. Role
assignment and permission changes reject self-elevation. Protected role
operations are restricted to Super Admins, and users cannot change the
permissions of a role they hold. The application prevents deactivation,
deletion, or removal of the final active Super Admin assignment. The
persistence layer repeats those checks inside a serializable SQL transaction
to protect against concurrent updates.

MVC views can use `<gctl-authorize permission="User.View">...</gctl-authorize>`
to hide controls from users without the requested permission. This is only a
presentation aid: server-side authorization remains mandatory.

The Web application uses the existing `IUserManagementService`,
`IRoleManagementService`, `IPermissionCatalog`, and `IPermissionResolver` for
its user, role, and permission screens. The Roles permission matrix contains
only registered permission definitions; granting or removing a permission
uses the service-layer protected-role and self-privilege checks. User creation
starts in pending activation and assigns no role automatically. User role
assignment and account lifecycle operations use the existing management
services and retain their administrator-protection checks.

The shared sidebar resolves the signed-in user's current permissions on each
request. It shows Users for `User.View`, Roles for `Role.View`, and Audit for
`Audit.View`. These links are only a navigation aid; each MVC action enforces
the matching server-side permission independently.

Web administration routes:

| Page | Route | Permission |
|---|---|---|
| Users | `/Users` | `User.View` |
| Create user | `/Users/Create` | `User.Create` |
| User details and role assignments | `/Users/Details/{id}` | `User.View` |
| Edit user | `/Users/Edit/{id}` | `User.Update` |
| Delete user | `/Users/Delete/{id}` | `User.Delete` |
| Roles | `/Roles` | `Role.View` |
| Role details | `/Roles/Details/{id}` | `Role.View` |
| Create role | `/Roles/Create` | `Role.Create` |
| Edit role / active state | `/Roles/Edit/{id}` and role POST actions | `Role.Update` |
| Role permission matrix | `/Roles/Permissions/{id}` | `Role.View` |
| Grant/remove role permission | role permission POST actions | `Role.AssignPermission` |
| Audit search/details | `/Audit` and `/Audit/Details/{id}` | `Audit.View` |

The dashboard displays user, role, and audit summaries only when the current
user has the corresponding view permission. User statistics are grouped and
counted in the data layer; the dashboard does not use sample business data.

## Audit architecture

`ApplicationDbContext.SaveChanges` and `SaveChangesAsync` capture create,
update, delete, role-assignment, permission, and password-change events for
Identity users and roles. Events contain the actor ID when available, action,
module, entity name/ID, UTC timestamp, correlation ID, and remote IP when
available. Search is paginated and supports actor, action, module, entity,
and UTC time filters.

Audit change metadata stores only an explicit whitelist of changed property
names; it does not store values. Password hashes, tokens, security stamps,
email addresses, usernames, and other personal data are not included. Audit
events are append-only through the EF persistence path and are not linked to
cascading user deletion.

Audit records are available through the permission-protected API search
endpoint `GET /api/audit` and read-only event endpoint `GET /api/audit/{id}`.
The Web audit page supports server-side filtering, pagination, and event
details; it does not expose mutation actions.

## Database model and migration

The existing database name remains
`GCTL_ERP_DB_GoodBagsAndAccessories_26`. Existing Identity tables are
extended in place; the migration adds user/role metadata and status, the
permission catalog and role-permission tables, and indexed audit events.
It does not drop existing tables. Legacy users receive the safe
`PendingActivation` default until explicitly reviewed and activated.

The reviewed migration is
`20261220092559_IdentityRbacAuditFoundation`. It was scaffolded with EF Core
10 and inserts only deterministic system-role and permission catalog
definitions plus Super Admin permission assignments. After a later, explicit
user request to run the migration, the approved
`GCTL_ERP_DB_GoodBagsAndAccessories_26` database was created if absent and
both `20261220072255_InitialIdentitySchema` and
`20261220092559_IdentityRbacAuditFoundation` were applied. The migration
history, added user metadata column, and RBAC/audit tables were verified.
No existing business tables were dropped. The database had zero Identity
users at the last verification; create the first local development account
through `/Account/Setup`.

The local `dotnet-ef` tool is 10.0.9 while runtime packages are 10.0.16; the
migration command completed with a tooling-version warning.

`ApplicationDbContextDesignTimeFactory` reads
`ConnectionStrings__DefaultConnection` from the process environment for EF
Core commands. Runtime hosts read the same setting through standard
configuration. Local development uses a Windows user environment variable;
production connection details must come from hosting environment secrets or
an approved secret provider. Do not commit credentials.

## Email confirmation and deployment integration

The application can generate and validate ASP.NET Core Identity confirmation
tokens through `IEmailConfirmationService`. The API accepts a confirmation
token through a protected-purpose confirmation endpoint but does not expose
token generation. No email sender/provider is implemented in this phase;
before production onboarding, connect token generation to an approved email
delivery service, protect links against disclosure, and configure its
credentials outside source control.

Deployments must configure HTTPS, the SQL Server connection secret, data
protection key persistence across instances, and an operational process to
review/activate existing identities. Apply the migration only through the
deployment approval process. Do not call `EnsureCreated`, run migrations
automatically at startup, or seed a default administrator.

## Validation strategy

Integration tests use a unique EF Core InMemory database and cover Identity
password hashing, pending-user defaults, sensitive audit-field exclusion,
append-only audit behavior, invalid/locked/inactive login, multi-role
assignment, permission resolution and authorization, self-elevation
rejection, and last-Super-Admin protection. The test provider is test-only;
production persistence remains SQL Server.

The phase also retains the Phase 03 Core tests and existing Web integration
tests. Repository validation includes restore, full solution build, full
solution tests, project/reference resolution, naming and secret review, and
`git diff --check`. Tests use an isolated in-memory provider and do not apply
database migrations.
