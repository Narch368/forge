# Getting started

This guide walks you through adding Forge to an existing ASP.NET Core API in five minutes.

## 1. Install

```pwsh
dotnet add package Narch.Forge.AspNetCore
dotnet add package Narch.Forge.Validation   # if you want FluentValidation auto-wiring
```

Both packages require `net10.0` or `net8.0`.

## 2. Register Forge

In `Program.cs`:

```csharp
using Forge.AspNetCore.Registration;
using Forge.Validation;

builder.Services.AddForge(opt => opt
    .UseStandardResponseEnvelope(o => o.Version = "v1")
    .UseGlobalExceptionHandler()
    .UseCorrelationId()
    .UseRequestLogging()
    .UseProblemDetails());

builder.Services.AddForgeValidation(v =>
    v.AddValidatorsFromAssemblyContaining<Program>());
```

`AddForge()` with no arguments enables every feature with sensible defaults. The fluent overload lets you opt in feature-by-feature.

## 3. Wire the pipeline

```csharp
var app = builder.Build();

app.UseForge();          // CorrelationId → RequestContext → ExceptionHandler → RequestLogging
app.MapForgeHealthChecks(); // /health, /health/ready, /health/live
```

The order of middleware inside `UseForge()` is fixed; you don't choose it.

## 4. Use the envelope on endpoints

Add `WithApiResponseEnvelope()` to every endpoint that should be auto-wrapped:

```csharp
app.MapGet("/users/{id:int}", (int id) =>
        repository.Find(id) is User user
            ? Result<UserDto>.Success(MapDto(user))
            : Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", $"User {id} not found")))
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>();
```

If you return `Result<T>` from the handler, the filter translates the success/failure state into the right HTTP status and body shape. See [response-envelope.md](./response-envelope.md) and [result-pattern.md](./result-pattern.md) for details.

## 5. Validate inputs

Define validators next to your DTOs:

```csharp
public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithErrorCode("EMAIL_INVALID");
    }
}
```

Then opt the endpoint in:

```csharp
app.MapPost("/users", (CreateUserRequest req) => /* ... */)
    .WithForgeValidation()
    .WithApiResponseEnvelope();
```

Invalid input → `422 Unprocessable Entity` with a populated `errors[]` array. See [validation.md](./validation.md).

## Next steps

- [result-pattern.md](./result-pattern.md) — the success/failure type you'll use everywhere
- [response-envelope.md](./response-envelope.md) — wire format and customization
- [exception-handling.md](./exception-handling.md) — `KnownExceptions` and custom mappings
- [migration-from-vanilla.md](./migration-from-vanilla.md) — converting an existing controller
