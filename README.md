# InsurerPortal Backend

ASP.NET Core Web API (.NET 10) for the InsurerPortal migration. It replaces the old WebForms site and is
consumed by the React app in `../Frontend`.

## Solution layout

```
InsurerPortal.sln
├── InsurerPortal.Api                 HTTP layer
│   ├── Controllers/                  one controller per module
│   ├── Contracts/                    request and response models, per module
│   ├── Auth/                         JWT claim names, CurrentUser
│   ├── Errors/                       exception -> ProblemDetails
│   ├── Extensions/                   service registration for this layer
│   └── Program.cs                    startup only
├── InsurerPortal.Application         use cases and rules
│   ├── Features/<Module>/            use cases and their interfaces, added per module
│   ├── Interfaces/                   ICurrentUser, IDateTimeProvider
│   ├── Exceptions/                   NotFound, Validation, Forbidden, ...
│   └── Models/                       PagedResult
├── InsurerPortal.Domain              business concepts, no dependencies
│   ├── Users/                        UserGroup, PortalType, legacy code mapping
│   └── Exceptions/                   DomainException
├── InsurerPortal.Infrastructure      technical details
│   ├── Data/                         SQL connection, stored procedure runner, SP names
│   ├── Repositories/<Module>/        implementations of Application interfaces, per module
│   └── Services/                     clock, and later SMS, mail, S3, file storage
└── InsurerPortal.Tests
    ├── Unit/
    └── Integration/
```

Folders for a module are created only when that module is migrated, so there are no empty placeholders.

### Dependency rule

```
Api ─────► Application ─────► Domain
 │                ▲
 └─► Infrastructure ┘     (Infrastructure implements the interfaces Application defines)
```

Inner projects never reference outer ones. `Domain` references nothing.

## Naming conventions

| Thing | Convention | Example |
|---|---|---|
| Module folder | PascalCase, one per legacy module | `Claims`, `PreAuth`, `DirectOffice` |
| Use case | Verb + noun | `GetClaimStatus` |
| Repository | `<Module>Repository` | `ClaimRepository.GetInsurerClaimStatusAsync` |
| Controller | `<Module>Controller` | `ClaimsController` |
| Route | `api/v1/<module>/<action>`, kebab-case | `api/v1/claims/status` |
| Stored procedure name | Constant in `Data/StoredProcedures.cs`, grouped by module | `StoredProcedures.Claims.InsurerClaimStatus` |
| JSON | camelCase | `claimNo` |

Legacy folders map to modules: `InsurerPages` → Claims, PreAuth, Policies, Documents, Hospitals;
`AgentPages` → Agents; `DOPages` → DirectOffice; `MPPOWER` → MpPower; `LIC*` → Lic.

## Run it

Needs the .NET SDK 10.0.116 (pinned in `global.json`). Visual Studio 2022 (17.14) only supports the 10.0.1xx SDK band.

```powershell
cd Backend
dotnet build
dotnet test
dotnet run --project InsurerPortal.Api --launch-profile http
```

- `POST http://localhost:5043/api/v1/auth/lic-ho/login`: LIC HO login (returns a JWT)
- `GET http://localhost:5043/swagger`: Swagger UI, opens automatically on run (Development only)
- `GET http://localhost:5043/swagger/v1/swagger.json`: OpenAPI document (Development only)

## Configuration and secrets

Never put passwords in `appsettings*.json` or in git. For local work use user-secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:MimsConnection" "Server=...;Database=MIMSNEW;User Id=...;Password=...;TrustServerCertificate=True" --project InsurerPortal.Api
```

On servers use the environment variable `ConnectionStrings__MimsConnection` (or a key vault).

## Adding a migrated page

1. Add the stored procedure name(s) to `Infrastructure/Data/StoredProcedures.cs`.
2. Add the request and response models to `Api/Contracts/<Module>/`.
3. Add the use case and the repository interface under `Application/Features/<Module>/`.
4. Implement the repository under `Infrastructure/Repositories/<Module>/` using `IStoredProcedureRunner`.
5. Add the controller action under `Api/Controllers/`.
6. Add tests under `Tests/Unit` or `Tests/Integration`, then compare the output with the old page for the same login.
