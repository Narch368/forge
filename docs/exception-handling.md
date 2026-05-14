# Exception handling

Forge installs an `IExceptionHandler` that catches every unhandled exception and writes a Forge `ApiResponse` failure body with an appropriate HTTP status.

## Enabling

```csharp
builder.Services.AddForge(opt => opt.UseGlobalExceptionHandler());

var app = builder.Build();
app.UseForge();   // wires the exception handler in the correct middleware slot
```

## Default mappings

| Thrown exception                                          | HTTP status | `ApiError.Code`         |
|-----------------------------------------------------------|-------------|-------------------------|
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.NotFoundException`   | 404 | `NOT_FOUND` |
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.ConflictException`   | 409 | `CONFLICT` |
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.ValidationException` | 422 | `VALIDATION_FAILED` |
| `UnauthorizedAccessException`                             | 401 | `UNAUTHORIZED` |
| `OperationCanceledException`                              | 499 | `CLIENT_CLOSED_REQUEST` |
| `TimeoutException`                                        | 504 | `GATEWAY_TIMEOUT` |
| `NotImplementedException`                                 | 501 | `NOT_IMPLEMENTED` |
| any other                                                 | 500 | `UNHANDLED` |

The handler walks the exception type hierarchy to find a match — a custom `class MyNotFoundException : NotFoundException` will still map to 404 / `NOT_FOUND` unless overridden.

## Known exceptions

The library ships three sealed exception types you should `throw` whenever the situation fits:

```csharp
throw new NotFoundException($"User {id} not found");
throw new ConflictException("Username already taken");
throw new ValidationException(new[]
{
    new ApiError("EMAIL_REQUIRED", "Email is required", "email"),
    new ApiError("PASSWORD_TOO_SHORT", "Password must be at least 12 characters", "password"),
});
```

For `ValidationException`, the supplied `ApiError` list is surfaced verbatim in the response envelope.

## Customizing mappings

```csharp
builder.Services.AddForge(opt => opt
    .UseGlobalExceptionHandler()
    .ConfigureExceptionMapping(map =>
    {
        map.Register<DbUpdateConcurrencyException>(409, "OPTIMISTIC_LOCK");
        map.Register<MyDomainException>(400, "DOMAIN_VIOLATION");
    }));
```

`Register<TException>` overrides any existing mapping for that type.

## Development vs production detail

In `Development`, the handler can include the exception type and message in `errors[0].message` to help diagnosis:

```csharp
builder.Services.AddForge(opt => opt
    .UseGlobalExceptionHandler()
    .UseProblemDetails(o => o.IncludeDetailInDevelopment = true));
```

Outside `Development`, the handler always emits a generic message; the original exception is logged at `Error` level via `ILogger<ForgeExceptionHandler>` with the correlation id attached.
