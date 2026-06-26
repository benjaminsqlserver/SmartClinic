# SmartClinic — Foundation Sprint

This README documents the work completed in the **Foundation** sprint of the SmartClinic Blazor application. This sprint establishes the technical and security baseline (project scaffolding, authentication, authorization, and multi-tenancy) that all future clinic-specific features will be built on top of.

## 1. Solution Overview

SmartClinic is a **Blazor Web App** built on **.NET 10**, using the modern Blazor "Auto" hosting model so the same components can render on the server (interactive server) or in the browser (WebAssembly).

| Project | Type | Purpose |
|---|---|---|
| `SmartClinic.Server` | ASP.NET Core host (`Microsoft.NET.Sdk.Web`) | Hosts the Blazor app, API controllers, OData endpoints, EF Core data access, and Identity services |
| `SmartClinic.Client` | Blazor WebAssembly project | Razor pages/components, client-side services, and auth state handling that can run in the browser |

Both projects target **net10.0** and share models via a direct file compile-link (`Client` includes `Server/Models/**/*.cs`).

### Key NuGet packages introduced
- `Radzen.Blazor` — UI component library used for forms, grids, and layout
- `Microsoft.EntityFrameworkCore` / `.SqlServer` / `.Design` — data access and migrations
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` — authentication/authorization store
- `Microsoft.AspNetCore.OData` — OData v4 query endpoints (filter, sort, expand, paging)
- `DocumentFormat.OpenXml` — used by the export/report controllers for Office document generation
- `Microsoft.AspNetCore.HeaderPropagation` — propagates the auth cookie from the Blazor circuit to internal HTTP calls
- `Microsoft.AspNetCore.Components.WebAssembly.Authentication` — client-side auth plumbing

## 2. Identity, Authentication & Multi-Tenancy

The core of this sprint is a full **ASP.NET Core Identity** implementation, customized for **multi-tenant** use:

- **`ApplicationUser`** extends `IdentityUser` with a `TenantId`, a navigable `ApplicationTenant`, and a `Roles` collection.
- **`ApplicationRole`** extends `IdentityRole`, also scoped to a `TenantId`/`ApplicationTenant`.
- **`ApplicationTenant`** (`AspNetTenants` table) represents a clinic/organization boundary, owning its own set of users and roles, and a `Hosts` field (for host-based tenant resolution).
- **`MultiTenancyUserStore`** is registered as the `IUserStore<ApplicationUser>` implementation so that user lookups/creation are tenant-aware.
- **`ApplicationIdentityDbContext`** (EF Core) maps the Identity schema (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`, plus the custom `AspNetTenants` table).
- On startup, the app automatically runs **`Database.Migrate()`** and seeds a default tenant/admin user via `SeedTenantsAdmin()`.

### Auth-related Razor pages delivered
- `Login.razor` — sign-in
- `RegisterApplicationUser.razor` — self/admin user registration
- `ResetPassword.razor` + `SecurityCode.razor` — forgot-password flow with an emailed security code (SMTP settings configured via Ethereal for dev/testing)
- `Profile.razor` — logged-in user's own profile
- `Unauthorized.razor` / `NotFound.razor` — error/redirect pages
- `RedirectToLogin.razor` — guards unauthenticated access

### Tenant & access-control management pages
- `ApplicationTenants.razor` (+ `AddApplicationTenant.razor`, `EditApplicationTenant.razor`) — CRUD for tenants
- `ApplicationUsers.razor` (+ `AddApplicationUser.razor`, `EditApplicationUser.razor`) — CRUD for users, including role assignment
- `ApplicationRoles.razor` (+ `AddApplicationRole.razor`) — CRUD for roles

### Supporting services
- `ApplicationAuthenticationStateProvider` (Client) — wires Blazor's `AuthenticationStateProvider` to the cookie-based identity so both render modes know who's logged in
- `SecurityService` (Client) — client-side helper for the security-code/reset flow
- `ApplicationAuthorizeFilter` (Server) — MVC filter enforcing authorization on API controllers
- Cookie propagation is configured end-to-end (`AddHeaderPropagation`) so server-rendered components, the WASM client, and outbound HTTP calls all share the same authenticated session.

## 3. API & Data Layer

- **`SmartClinicDBContext`** — EF Core context for application/business data (separate from the Identity context).
- **OData endpoints** exposed at:
  - `odata/Identity` — `ApplicationUsers`, `ApplicationRoles`, `ApplicationTenants` (supports `$filter`, `$orderby`, `$expand`, `$select`, `$count`, unbounded `$top`)
  - `odata/SmartClinicDB` — `HepzibenApps` (the first business entity scaffolded for this sprint, used as a working proof-of-concept table/CRUD flow)
- **Controllers** added:
  - `AccountController` — login/logout/registration/password-reset endpoints
  - `ApplicationUsersController`, `ApplicationRolesController` — user/role management APIs
  - `UploadController` — file upload endpoint
  - `ExportController`, `ExportSmartClinicDBController` — data export (CSV/XLS via custom `OutputFormatter`s)
  - `ReportController` — report generation (OpenXML-based)
  - `SmartClinicDB/HepzibenAppsController` — CRUD/OData controller for the sample `HepzibenApps` entity
- **Custom output formatters** (`CsvDataContractSerializerOutputFormatter`, `XlsDataContractSerializerOutputFormatter`) allow API responses to be returned as CSV or Excel in addition to JSON.
- **`EntityPatch`** and **`BlankTriggerAddingConvention`** — EF Core helpers for partial updates and for working around database triggers during migrations.

## 4. Database

- `StartingDb.sql` contains the baseline schema generated from the Identity + sample data model:
  - Identity tables: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens`, `AspNetRoleClaims`
  - Multi-tenancy table: `AspNetTenants`
  - Sample business table: `HepzibenApps` (`AppID`, `AppName`, `DeployedUrl`) — used to validate the end-to-end CRUD/OData/UI pipeline before real clinic entities are modeled
  - `__EFMigrationsHistory` for EF Core migration tracking
- The connection string and tenant/database naming conventions are configured in `appsettings.json` (`ConnectionStrings:SmartClinicDBConnection`, `Databases:SmartClinicDB`).

> **Note:** The committed `appsettings.json` contains development-only credentials (local SQL Server `sa` account and an Ethereal test SMTP inbox). These must be replaced with environment-specific secrets (e.g., via `appsettings.Development.json`, user secrets, or environment variables) before any non-local deployment.

## 5. UI / UX Foundation

- **`MainLayout.razor`** and **`LoginLayout.razor`** — the two top-level layouts (authenticated app shell vs. public/auth pages)
- **`ReconnectModal.razor`** (with companion CSS/JS) — handles the Blazor Server circuit-reconnect UX
- **Theming**: Radzen's cookie-based theme service is configured (`SmartClinicTheme`, 365-day persistence) plus a Material 3 base stylesheet (light and dark variants) and a custom `site.css`
- Branding assets (`logo.png`, `logo-login.png`, `login.jpg`, favicon, app icons) and a PWA `manifest.json` / service worker are in place, so the app is installable as a Progressive Web App
- Routing is centralized in `Routes.razor`, with `NotFound.razor` / `NotFoundLayout.razor` for 404 handling

## 6. What This Sprint Establishes (Summary)

By the end of the Foundation sprint, SmartClinic has:

1. A working **Blazor Auto** (Server + WebAssembly) solution skeleton on .NET 10
2. **Multi-tenant ASP.NET Core Identity** with users, roles, and tenants, including full CRUD UI
3. **Cookie-based authentication** shared correctly across server and WASM render modes
4. **Password reset via emailed security code**
5. **OData-enabled APIs** for both identity and business data, with CSV/Excel export support
6. **EF Core migrations** with automatic database creation/seeding on startup
7. A **sample CRUD vertical slice** (`HepzibenApps`) proving the model → DbContext → controller → OData → Razor page pipeline end-to-end
8. **PWA-ready branding and theming**, ready for real clinic modules (patients, appointments, billing, etc.) to be layered on in subsequent sprints

## 7. Next Steps (Not Part of This Sprint)

- Replace the `HepzibenApps` placeholder table/pages with real clinical domain entities (patients, appointments, staff, billing, etc.)
- Harden authentication (e.g., MFA, lockout policies, refresh-token strategy if needed)
- Move secrets out of `appsettings.json` into a secure secret store
- Add role-based authorization policies on the new clinical controllers/pages once those modules are designed
