# Response envelope

Every Forge endpoint returns the same shape:

```jsonc
{
  "success": true,            // bool — true when data is populated, false when errors[] is populated
  "data": { /* T */ },        // T? — the payload on success, null on failure
  "errors": [],               // ApiError[] — one entry per error, empty on success
  "meta": {
    "correlationId": "01J9...",
    "timestamp": "2026-05-14T10:30:00Z",
    "version": "v1"           // optional API version, set via ResponseEnvelopeOptions.Version
  }
}
```

## Enabling

`AddForge()` registers the filter; you apply it per endpoint with `WithApiResponseEnvelope()`:

```csharp
builder.Services.AddForge(opt => opt.UseStandardResponseEnvelope(o => o.Version = "v1"));

app.MapGet("/users/{id:int}", GetUser).WithApiResponseEnvelope();
```

To advertise the response shape in OpenAPI, chain `ProducesApiResponse<T>()`:

```csharp
app.MapGet("/users/{id:int}", GetUser)
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>();
```

## What the filter does

For a handler that returns:

| Return value           | Filter behaviour |
|------------------------|------------------|
| `T` (any payload)      | Wraps in `ApiResponse<T>.Ok(value, meta)` → 200 |
| `null`                 | Wraps as `ApiResponse<object?>.Ok(null, meta)` → 200 |
| `Result<T>` success    | Unwraps → `ApiResponse<T>.Ok(value, meta)` → 200 |
| `Result<T>` failure    | Unwraps → `ApiResponse<object?>.Fail(error, meta)` → status mapped from `ErrorType` (see [result-pattern.md](./result-pattern.md)) |
| `IResult`              | Pass-through, unchanged |

## Disabling

If you want the framework to leave a specific endpoint alone, just don't add `WithApiResponseEnvelope()`. Or disable the filter globally:

```csharp
builder.Services.AddForge(opt =>
    opt.UseStandardResponseEnvelope(o => o.Enabled = false));
```

## JSON serialization

`ApiResponse<T>` uses camelCase by default. Override globally:

```csharp
builder.Services.AddForge(opt => opt
    .UseStandardResponseEnvelope()
    .ConfigureJson(json =>
    {
        json.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        json.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    }));
```
