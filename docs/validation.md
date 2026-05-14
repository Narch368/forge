# Validation

`Forge.Validation` integrates [FluentValidation](https://docs.fluentvalidation.net/) with the Forge response envelope. Failed validation produces a `422 Unprocessable Entity` with one `ApiError` per field error.

## Install

```pwsh
dotnet add package Narch.Forge.Validation
```

## Register validators

```csharp
using Forge.Validation;

builder.Services.AddForgeValidation(v =>
    v.AddValidatorsFromAssemblyContaining<Program>());
```

`AddValidatorsFromAssemblyContaining<T>()` scans the assembly that contains `T` and registers every concrete `AbstractValidator<TModel>` as a scoped `IValidator<TModel>`. There's also `AddValidatorsFromAssembly(Assembly)` for explicit cases.

## Define a validator

```csharp
public sealed record CreateUserRequest(string Name, string Email);

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithErrorCode("NAME_REQUIRED");

        RuleFor(x => x.Email)
            .NotEmpty().WithErrorCode("EMAIL_REQUIRED")
            .EmailAddress().WithErrorCode("EMAIL_INVALID");
    }
}
```

Use `.WithErrorCode("…")` to set stable, screaming-snake-case codes. They become `ApiError.Code` in the response envelope; clients can branch on them safely.

## Apply the filter

```csharp
app.MapPost("/users", (CreateUserRequest req) => /* ... */)
    .WithForgeValidation()        // run validators before the handler
    .WithApiResponseEnvelope();   // wrap the success result in ApiResponse<T>
```

`WithForgeValidation()` adds a per-endpoint filter that:

1. Walks every argument bound to the handler.
2. For each argument whose runtime type has a registered `IValidator<T>`, runs it.
3. If any failure is produced, short-circuits with a `422` envelope.
4. Otherwise calls the handler.

If multiple validators on the same type produce failures, they are aggregated into a single `errors[]` array.

## Wire format on failure

```json
{
  "success": false,
  "data": null,
  "errors": [
    { "code": "NAME_REQUIRED",  "message": "'Name' must not be empty.", "field": "Name" },
    { "code": "EMAIL_INVALID",  "message": "'Email' is not a valid email address.", "field": "Email" }
  ],
  "meta": { "correlationId": "01J9...", "timestamp": "…", "version": "v1" }
}
```

`field` carries the property name reported by FluentValidation (`x => x.Email` → `"Email"`).

## Manually throwing a validation error

When you need to fail validation from inside a handler (a cross-field rule, a database check), throw `ValidationException` with the per-field details:

```csharp
throw new ValidationException(new[]
{
    new ApiError("USERNAME_TAKEN", "Username is already in use", "username"),
});
```

The exception handler maps this to the same `422` envelope shape as the filter.
