# Logging

Forge's `RequestLoggingMiddleware` emits two structured log entries per request — one when the request starts, one when it finishes — carrying the correlation id, HTTP method, path, status, and duration.

## Enabling

```csharp
builder.Services.AddForge(opt => opt
    .UseRequestLogging(log =>
    {
        log.MinimumLevel = LogLevel.Information;
        log.RedactHeaders = ["Authorization", "Cookie", "X-Api-Key"];
        log.RedactJsonFields = ["password", "token", "secret"];
    }));
```

If the configured `ILogger<RequestLoggingMiddleware>` is not enabled at `MinimumLevel`, the middleware short-circuits — no overhead.

## Wire format

Each entry uses structured placeholders so log sinks (Serilog, Seq, OpenTelemetry) can index by field:

```
Forge request started GET /users/42 (correlationId=01J9...)
Forge request finished GET /users/42 -> 200 in 12.4ms (correlationId=01J9...)
```

The finish line is emitted even when downstream middleware throws — useful for observing failed requests with their correlation id.

## Options reference

| Property              | Default                                  | Effect |
|-----------------------|------------------------------------------|--------|
| `IncludeRequestBody`  | `false`                                  | Reserved for v1.x (body capture not implemented in v1.0). |
| `IncludeResponseBody` | `false`                                  | Reserved for v1.x. |
| `MaxBodySizeBytes`    | `4096`                                   | Cap when body capture lands. |
| `RedactHeaders`       | `Authorization`, `Cookie`, `X-Api-Key`   | These header values are dropped from any logged headers. |
| `RedactJsonFields`    | `password`, `token`, `secret`            | These JSON field values are replaced with `[redacted]` when body capture lands. |
| `MinimumLevel`        | `Information`                            | Below this level the middleware skips logging entirely. |

## Using Serilog

Forge logs via `ILogger<T>`, so any sink that registers as the host logger works. With Serilog:

```pwsh
dotnet add package Serilog.AspNetCore
```

```csharp
builder.Host.UseSerilog((ctx, logger) => logger
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console()
    .Enrich.FromLogContext());
```

The middleware's structured placeholders (`{Method}`, `{Path}`, `{StatusCode}`, `{DurationMs}`, `{CorrelationId}`) flow through to whatever sink you wire up.

## Correlation id in log scopes

The correlation id is already on every Forge log line; you don't need to push it into the scope yourself. If you want it on log entries from *your* code, resolve `IRequestContext` and include `{CorrelationId}` in your templates.
