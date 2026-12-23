# Backend architecture

Ye file har module ke liye structure ka rule hai. Naya module isi ko follow karega.

## Layers and dependency direction

```
Api  ->  Application  ->  Domain
Infrastructure  ->  Application
```

- **Api**: HTTP ki duniya. Controller, Program.cs, middleware, JWT wiring.
- **Application**: use case. Service, DTO, repository interface, validation.
- **Domain**: core rules. Enum, business exception. Kisi aur layer ko reference nahi karta.
- **Infrastructure**: bahar ki duniya. Repository (Dapper), SP call, JWT token, password encoder, DB connection.

Inner layer kabhi outer layer ko reference nahi karegi.

## Folder layout (har project mein same pattern)

**Main rule:** har layer mein module-specific code uske module folder ke andar rehta hai (jaise `Auth/`). Sirf shared cheezein layer ke root par rehti hain. Module folder tabhi banega jab module migrate ho.

- Shared (root par): `ICurrentUser`, `IDateTimeProvider`, `Exceptions/`, `Data/`, `Common/`, `Errors/`, `Extensions/`
- Module-specific: `<Category>/<Module>/` (jaise `Interfaces/Auth/`, `Security/Auth/`, `Repositories/Auth/`, `Controllers/Auth/`, `Integration/Auth/`)

### InsurerPortal.Api
```
Controllers/<Module>/<Name>Controller.cs  thin: request lo, use case call karo, response do
Auth/                               cross-cutting auth (CurrentUser)
Errors/                             GlobalExceptionHandler
Extensions/                         ApiServices (DI aur middleware wiring)
Program.cs
```

### InsurerPortal.Application
```
<Module>/                           command aur result records (jaise Auth/)
    <Use case>Command.cs
    <Something>Record.cs            repository se aane wala data
Services/<Module>/                  use case services (jaise Services/Auth/LicHoLoginService.cs)
Dtos/<Module>/                      request aur response (HTTP shape)
Interfaces/<Module>/                 repository aur service abstractions (shared: ICurrentUser, IDateTimeProvider)
Exceptions/                         AppException aur derived types
```

### InsurerPortal.Domain
```
Users/                              enum aur business concept
Exceptions/                         DomainException
```

### InsurerPortal.Infrastructure
```
Common/                             StoredProcedures (SP names ke constants)
Data/                               DB plumbing (connection factory, StoredProcedureRunner)
Repositories/<Module>/              interface ka implementation
Security/<Module>/                   JWT token, password encoder, options
Services/                           SystemDateTimeProvider jaise chhote implementations
InfrastructureServices.cs           DI registration
```

### InsurerPortal.Tests
```
Unit/<Layer>/<Module>/              source ka mirror
Integration/<Module>/                endpoint tests (WebApplicationFactory)
Support/                            fakes aur test settings
```

## Rules

1. SQL sirf Infrastructure mein. SP ke naam `Common/StoredProcedures.cs` mein constants hain.
2. Parameters hamesha named aur typed hon. String concatenation nahi.
3. Repository interface Application mein, implementation Infrastructure mein.
4. Controller mein try/catch nahi. Error exception se aata hai, `GlobalExceptionHandler` ProblemDetails banata hai.
5. 500 par generic message. Internal details client ko nahi.
6. Claim names `Application/Auth/ClaimNames.cs` mein hain. Token banane wala aur padhne wala dono yahin se lete hain.
7. Koi password, connection string ya key repo mein nahi. Local ke liye `dotnet user-secrets`.
8. Har change ke baad `dotnet build` aur `dotnet test` chalao.

## Adding a new module (checklist)

1. Application: `Services/<Module>/` mein service, `<Module>/` mein command aur records. `Dtos/<Module>/` mein request/response.
2. Application: `Interfaces/<Module>/` mein repository interface.
3. Infrastructure: `Common/StoredProcedures.cs` mein SP constant (module ke hisaab se nested class).
4. Infrastructure: `Repositories/<Module>/` aur `Security/<Module>/` mein implementation, aur `InfrastructureServices.cs` mein DI.
5. Api: `Controllers/<Module>/<Module>Controller.cs`, aur `ApiServices` / `Program.cs` mein zaroori wiring.
6. Tests: unit tests `Unit/<Layer>/<Module>/`, endpoint test `Integration/<Module>/`.
7. Build aur test pass hone ke baad hi "ho gaya" kahein.
