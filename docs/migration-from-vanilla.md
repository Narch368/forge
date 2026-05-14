# Migration from vanilla ASP.NET Core

This guide shows how to convert an existing minimal API project to Forge. Each step is independent — adopt incrementally.

## Step 1 — Add the packages and `AddForge()`

```pwsh
dotnet add package Narch.Forge.AspNetCore
dotnet add package Narch.Forge.Validation
```

```diff
- builder.Services.AddControllers();
- builder.Services.AddProblemDetails();
+ builder.Services.AddForge(opt => opt
+     .UseStandardResponseEnvelope(o => o.Version = "v1")
+     .UseGlobalExceptionHandler()
+     .UseCorrelationId()
+     .UseRequestLogging()
+     .UseProblemDetails());
+ builder.Services.AddForgeValidation(v =>
+     v.AddValidatorsFromAssemblyContaining<Program>());

  var app = builder.Build();

- app.UseExceptionHandler();
+ app.UseForge();
+ app.MapForgeHealthChecks();
```

After this step:
- A correlation id is generated for every request and echoed back.
- Unhandled exceptions become Forge envelope responses.
- Health checks live at `/health`, `/health/ready`, `/health/live`.

## Step 2 — Replace ad-hoc result types with `Result<T>`

Before:

```csharp
app.MapGet("/users/{id:int}", (int id, IUserRepository repo) =>
{
    var user = repo.Find(id);
    if (user is null)
    {
        return Results.NotFound(new { code = "USER_NOT_FOUND", message = $"User {id} not found" });
    }
    return Results.Ok(user);
});
```

After:

```csharp
app.MapGet("/users/{id:int}", (int id, IUserRepository repo) =>
        repo.Find(id) is User user
            ? Result<UserDto>.Success(MapDto(user))
            : Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", $"User {id} not found")))
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>();
```

The envelope filter wraps both branches in `ApiResponse<UserDto>` and translates the failure into HTTP `404`.

## Step 3 — Replace manual model validation with FluentValidation

Before:

```csharp
app.MapPost("/users", (CreateUserRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Email))
    {
        return Results.UnprocessableEntity(new { error = "Email required" });
    }
    // ...
});
```

After:

```csharp
public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithErrorCode("EMAIL_INVALID");
    }
}

app.MapPost("/users", (CreateUserRequest req) => /* ... */)
    .WithForgeValidation()
    .WithApiResponseEnvelope();
```

## Step 4 — Replace ad-hoc exceptions with `KnownExceptions`

Before:

```csharp
if (record is null)
    throw new Exception($"Record {id} not found");
```

After:

```csharp
if (record is null)
    throw new NotFoundException($"Record {id} not found");
```

The handler maps this to `404 NOT_FOUND` automatically. The same pattern applies to `ConflictException` (409) and `ValidationException` (422 with field-level errors).

## Step 5 — Replace ad-hoc paging with `PageRequest` / `PagedResult<T>`

Before:

```csharp
app.MapGet("/users", (int? page, int? size) =>
{
    int skip = ((page ?? 1) - 1) * (size ?? 20);
    // ...
});
```

After:

```csharp
app.MapGet("/users", ([AsParameters] PageRequest request) =>
{
    return Result<PagedResult<UserDto>>.Success(users.ToPagedResult(request));
})
    .WithApiResponseEnvelope()
    .ProducesApiResponse<PagedResult<UserDto>>();
```

`PageRequest` clamps `Size` into `[1, 200]` for you.

## Step 6 — Replace `HttpContextAccessor` usage with `IRequestContext`

Services that previously did:

```csharp
public sealed class AuditService(IHttpContextAccessor accessor)
{
    public void Log(...) =>
        _logger.Log("...", accessor.HttpContext?.TraceIdentifier);
}
```

Switch to:

```csharp
public sealed class AuditService(IRequestContext context)
{
    public void Log(...) =>
        _logger.Log("...", context.CorrelationId);
}
```

You can drop `AddHttpContextAccessor()` if `IRequestContext` covers what you need.
