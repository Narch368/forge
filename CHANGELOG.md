# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] — 2026-05-14

Initial release.

### `Forge`
- Added `Result` and `Result<T>` (`readonly record struct`) with implicit conversions from value and from `Error`.
- Added `Error` (sealed record) with classification (`ErrorType`) and named factories: `NotFound`, `Validation`, `Conflict`, `Forbidden`, `Unauthorized`, `Failure`.
- Added `ResultExtensions`: `Map`, `Bind`, `Tap`, `Match`, `MapError`, plus async overloads for `Task<Result<T>>`.
- Added `ApiResponse<T>` envelope (`Success`, `Data`, `Errors`, `Meta`) with `Ok` / `Fail` factories.
- Added `ApiError(Code, Message, Field?)` and `ApiMeta(CorrelationId, Timestamp, Version?)`.
- Added `PageRequest(Page, Size, Sort?)` with `Skip`/`Take`/clamping and `MaxSize=200`, `DefaultSize=20`, `MinSize=1`.
- Added `PagedResult<T>` with derived `TotalPages`, `HasNext`, `HasPrev`; plus `PagedResultExtensions.ToPagedResult` over `IEnumerable<T>`.

### `Forge.Abstractions`
- Added `IRequestContext` carrying `CorrelationId`, `RequestStartedAt`, `IpAddress`, `UserAgent`, `RequestPath`, `HttpMethod`.

### `Forge.AspNetCore`
- Added `AddForge` / `UseForge` registration extensions.
- Added `IForgeBuilder` fluent surface: `UseStandardResponseEnvelope`, `UseGlobalExceptionHandler`, `UseCorrelationId`, `UseRequestLogging`, `UseProblemDetails`, `ConfigureJson`, `ConfigureExceptionMapping`.
- Added strongly-typed option classes: `ResponseEnvelopeOptions`, `ExceptionHandlerOptions`, `CorrelationIdOptions`, `RequestLoggingOptions`, `ProblemDetailsOptions`.
- Added middleware: `CorrelationIdMiddleware`, `RequestContextMiddleware`, `RequestLoggingMiddleware`.
- Added `ApiResponseEnvelopeFilter` (auto-wraps endpoint output, translates `Result<T>` → status + envelope).
- Added endpoint conventions: `WithApiResponseEnvelope()`, `ProducesApiResponse<T>()`.
- Added `ForgeExceptionHandler` (`IExceptionHandler`) and `ExceptionMappingRegistry` with default Forge mappings (§9.3).
- Added KnownExceptions: `NotFoundException`, `ConflictException`, `ValidationException`.
- Added `ValidatedOptionsExtensions.AddValidatedOptions<T>`.
- Added `MapForgeHealthChecks` exposing `/health`, `/health/ready`, `/health/live`.

### `Forge.Validation`
- Added FluentValidation integration: `IValidationBuilder`, `AddForgeValidation`, `WithForgeValidation()`.
- Added `ValidationEndpointFilter` translating `ValidationResult` errors into 422 `ApiResponse` envelopes.

### Build & quality
- `TreatWarningsAsErrors=true` and `GenerateDocumentationFile=true` enforced across all projects.
- 100% XML-doc coverage on public surfaces (CS1591 is a build error).
- 197 unit + integration tests across the suite.

### Known limitations
- The response-envelope filter applies to minimal API endpoints only; an MVC `IActionFilter` is a v1.x candidate.
- `RequestLoggingMiddleware` does not yet honour `IncludeRequestBody` / `IncludeResponseBody` — bodies are not captured in v1.0.
- `ExceptionHandlerOptions.IncludeStackTraceInDevelopment` is defined but not yet honoured.
- EF Core pagination (`IQueryable<T>.ToPagedResultAsync`) is deferred to v1.1 (`Forge.EntityFrameworkCore`).
