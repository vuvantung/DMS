# DMS - Document Management System

Enterprise Document Management System designed for multi-company deployments.

## Authentication

Browser authentication uses **ASP.NET Core Cookie Authentication** (not JWT):

- HttpOnly auth cookie (`dms_auth`)
- SameSite=Lax
- Secure policy: SameAsRequest (works with Vite HTTP proxy in development)
- Revocable `UserSessions` in SQL Server
- CSRF via antiforgery cookie (`dms_xsrf`) + `X-XSRF-TOKEN` header
- Password hashing via ASP.NET Core Identity `PasswordHasher`
- Failed login lockout (configurable)

Endpoints:

```text
GET  /api/auth/csrf
POST /api/auth/login
POST /api/auth/logout
GET  /api/auth/me
PUT  /api/users/{id}/password
GET  /api/navigation/authorized   (authenticated user)
```

## Run

```bash
# Apply migrations
dotnet ef database update --project src/Backend/DMS.Persistence --startup-project src/Backend/DMS.Api

# Backend
cd src/Backend/DMS.Api && dotnet run

# Frontend (proxies /api → https://localhost:7119)
cd src/Frontend/dms-web && npm run dev
```

Create a user with a password (Users UI or API), assign roles/permissions, then login at `/login`.

## Migrations

1. `InitialOrganizationAndIdentity`
2. `AddRolePermissionDataScope`
3. `AddFunctionGroupMenuNavigation`
4. `AddAuthenticationSession`

## Test / Build

```bash
dotnet test DMS.sln
cd src/Frontend/dms-web && npm run build
```

## Implemented

- Organization, Users, Roles, Permissions, Data Scope
- Function Groups, Menus, Dynamic navigation
- Login / Logout / Session (cookie)

## Not implemented yet

- Register (self-service)
- JWT (not used for browser app by design)
- Refresh-token rotation (single session cookie with sliding expiration)
- Permission middleware on every business operation beyond authenticated session
- Data Scope query filtering on business data
- Document Management / AI
