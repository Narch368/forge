# Request context

`IRequestContext` is a scoped service that carries per-request metadata — correlation id, request start time, IP, user agent, path, method — so downstream services don't have to take a direct dependency on `HttpContext`.

## The contract

```csharp
namespace Forge.RequestContext;

public interface IRequestContext
{
    string CorrelationId { get; }
    DateTimeOffset RequestStartedAt { get; }
    string? IpAddress { get; }
    string? UserAgent { get; }
    string? RequestPath { get; }
    string? HttpMethod { get; }
}
```

Lives in `Forge.Abstractions` so downstream packages (`Forge.Auth`, `Forge.MultiTenancy`) can depend on the contract without taking on the full Forge implementation.

## Resolving

```csharp
public sealed class AuditService(IRequestContext context, ILogger<AuditService> logger)
{
    public void LogAction(string action)
    {
        logger.LogInformation(
            "{Action} at {Path} (correlationId={CorrelationId}, ip={Ip}, ua={Ua})",
            action,
            context.RequestPath,
            context.CorrelationId,
            context.IpAddress,
            context.UserAgent);
    }
}
```

DI scope is per-request, so each HTTP request sees its own populated instance. Resolving outside a request scope returns an instance whose `CorrelationId` is the empty string.

## Correlation id

The `CorrelationIdMiddleware` resolves the correlation id from the `X-Correlation-Id` header (configurable via `CorrelationIdOptions.HeaderName`) and falls back to `Guid.CreateVersion7()` (`net10`+) or `Guid.NewGuid()` (`net8`) when absent.

The id is:

1. Stored on `HttpContext.Items` under the key `CorrelationIdMiddleware.CorrelationIdItemKey`.
2. Echoed on the response headers (toggle with `CorrelationIdOptions.EchoInResponse`).
3. Surfaced as `ApiResponse.Meta.CorrelationId` on every envelope.
4. Available on `IRequestContext.CorrelationId` for any service in the request scope.

## Customizing

```csharp
builder.Services.AddForge(opt => opt
    .UseCorrelationId(cid =>
    {
        cid.HeaderName = "X-Trace-Id";
        cid.EchoInResponse = true;
    }));
```
