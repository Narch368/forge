# Forge

> *Forge beautiful ASP.NET Core APIs.*

[![CI](https://github.com/Narch368/forge/actions/workflows/ci.yml/badge.svg)](https://github.com/Narch368/forge/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](./LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%208.0-512BD4)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13-239120)](https://learn.microsoft.com/dotnet/csharp/)

`Forge` is an opinionated foundation library family for ASP.NET Core Web APIs. Drop one NuGet, call `AddForge()`, and your API has consistent responses, RFC 7807 errors, validation, pagination, correlation IDs, and structured logging — with full IntelliSense and zero boilerplate.

## Packages (v1.0)

| Package | Version | Purpose |
|---|---|---|
| `Narch.Forge` | [![NuGet](https://img.shields.io/nuget/v/Narch.Forge.svg?label=)](https://www.nuget.org/packages/Narch.Forge) | Core types: `Result`, `Result<T>`, `Error`, `ApiResponse<T>`, `PagedResult<T>`. No ASP.NET dependency. |
| `Narch.Forge.Abstractions` | [![NuGet](https://img.shields.io/nuget/v/Narch.Forge.Abstractions.svg?label=)](https://www.nuget.org/packages/Narch.Forge.Abstractions) | Interfaces & contracts only (currently `IRequestContext`). |
| `Narch.Forge.AspNetCore` | [![NuGet](https://img.shields.io/nuget/v/Narch.Forge.AspNetCore.svg?label=)](https://www.nuget.org/packages/Narch.Forge.AspNetCore) | ASP.NET Core middleware, filters, ProblemDetails handler, builder, registration extensions. |
| `Narch.Forge.Validation` | [![NuGet](https://img.shields.io/nuget/v/Narch.Forge.Validation.svg?label=)](https://www.nuget.org/packages/Narch.Forge.Validation) | FluentValidation integration with automatic 422 envelopes. |

Namespaces and types remain under the `Forge.*` family — only the published NuGet IDs are prefixed with `Narch.`.

Target frameworks: `net10.0` (primary, LTS) and `net8.0` (compat, dropped in v2).

## Install

```pwsh
dotnet add package Narch.Forge.AspNetCore
dotnet add package Narch.Forge.Validation   # optional
```

Packages are published to [nuget.org](https://www.nuget.org/).

## Quick start

```csharp
using Forge.AspNetCore.EndpointConventions;
using Forge.AspNetCore.HealthChecks;
using Forge.AspNetCore.Registration;
using Forge.Results;
using Forge.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddForge(opt => opt
    .UseStandardResponseEnvelope(o => o.Version = "v1")
    .UseGlobalExceptionHandler()
    .UseCorrelationId()
    .UseRequestLogging()
    .UseProblemDetails());

builder.Services.AddForgeValidation(v =>
    v.AddValidatorsFromAssemblyContaining<Program>());

var app = builder.Build();
app.UseForge();
app.MapForgeHealthChecks();

app.MapGet("/users/{id:int}", (int id) =>
        id == 42
            ? Result<UserDto>.Success(new UserDto(42, "Ada", "ada@example.com"))
            : Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", $"User {id} not found")))
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>();

app.Run();

public sealed record UserDto(int Id, string Name, string Email);
```

A `GET /users/42` returns:

```json
{
  "success": true,
  "data": { "id": 42, "name": "Ada", "email": "ada@example.com" },
  "errors": [],
  "meta": { "correlationId": "01J9...", "timestamp": "2026-05-14T10:30:00Z", "version": "v1" }
}
```

A `GET /users/99` returns `404` with:

```json
{
  "success": false,
  "data": null,
  "errors": [{ "code": "USER_NOT_FOUND", "message": "User 99 not found", "field": null }],
  "meta": { "correlationId": "01J9...", "timestamp": "2026-05-14T10:30:00Z", "version": "v1" }
}
```

## Run the sample

The repository ships with a runnable demo at [`samples/Forge.Sample.Api`](./samples/Forge.Sample.Api) that exercises every feature.

```pwsh
dotnet run --project samples/Forge.Sample.Api
```

Then browse to `https://localhost:<port>/users/42`, `/users/99`, `/users?page=1&size=2`, `/explode/7`, `/health`, etc.

## Documentation

- [Getting started](./docs/getting-started.md)
- [Result pattern](./docs/result-pattern.md)
- [Response envelope](./docs/response-envelope.md)
- [Exception handling](./docs/exception-handling.md)
- [Validation](./docs/validation.md)
- [Pagination](./docs/pagination.md)
- [Request context](./docs/request-context.md)
- [Logging](./docs/logging.md)
- [Migration from vanilla ASP.NET Core](./docs/migration-from-vanilla.md)

## Quality bar

- `TreatWarningsAsErrors=true` everywhere
- 100% XML-doc coverage on public surface (CS1591 is a build error)
- StyleCop, Roslynator, Meziantou, and .NET Analyzers on
- xUnit + FluentAssertions; ≥85% line coverage in CI

## License

MIT. See [`LICENSE`](./LICENSE).

## Contributing

See [`CONTRIBUTING.md`](./CONTRIBUTING.md). Issues and PRs welcome.
