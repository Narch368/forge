# Forge — Implementation Plan & Design Specification

> **Library name:** `Forge`
> **Tagline:** *Forge beautiful ASP.NET Core APIs.*
> **Version targeted by this plan:** `1.0.0`
> **Target frameworks:** `net10.0` (primary, LTS) + `net8.0` (compat, dropped in v2)
> **Distribution:** Private NuGet feed
> **Document version:** 1.0
> **Document audience:** Claude Code (Opus 4.7), human reviewers
> **Document status:** Approved for implementation

---

## 0. How to Use This Document

This is an **executable plan**, not a wishlist. It is written to be handed directly to a coding agent (Claude Code, Opus 4.7) which will implement Phase 0 through Phase 6 in order.

**Rules of engagement for the implementing agent:**

1. **Read the entire document before writing any code.** Sections 4 (Quality Requirements), 7 (Build Configuration), and 11 (XML Documentation Standards) are normative — they apply to every line of code produced.
2. **Implement phases strictly in order.** Each phase has explicit Definition of Done (DoD). Do not start phase *N+1* until phase *N* DoD is met.
3. **Write tests alongside or before production code.** No production type ships without unit tests.
4. **Every public type and member must have rich XML documentation.** This is enforced by the build (Section 4.2). A missing `<summary>` is a build error.
5. **The build must be clean.** Zero warnings. Warnings are errors (Section 4.1).
6. **Stop and ask before deviating from this plan.** If a design choice is ambiguous, flag it in Section 16 (Open Decisions) and ask before proceeding.
7. **Do not add features outside Section 9.** Scope creep is rejected by design.

---

## 1. Executive Summary

`Forge` is a private, opinionated foundation library family for ASP.NET Core Web APIs. It eliminates ~30–40% of code every API project repeats — response envelopes, error handling, pagination, validation, correlation IDs, structured logging — and replaces it with a fluent registration call: `services.AddForge(...)`.

Forge is built for **IntelliSense-first ergonomics**: fluent builders, marker interfaces, strongly-typed options, and rich XML documentation on every public surface so the IDE actively guides consumers.

`Forge` v1.0 is the **core**. Future packages (`Forge.Auth`, `Forge.MultiTenancy`, `Forge.Audit`) layer on top through the same builder pipeline without forcing themselves on consumers.

**One-line value:** drop one NuGet, call `AddForge()`, and your API has consistent responses, RFC-7807 errors, validation, pagination, correlation IDs, and structured logging — with full IntelliSense and zero boilerplate.

---

## 2. Project Identity

| Property | Value |
|---|---|
| Library name | `Forge` |
| Root namespace | `Forge` |
| Product family | Forge (core) + future modules (`Forge.Auth`, `Forge.MultiTenancy`, `Forge.Audit`) |
| Repository name | `forge` |
| Solution file | `Forge.sln` |
| License | Proprietary (private) — `LICENSE` file marked "All Rights Reserved" |
| Copyright | © 2026 |
| Distribution | Private NuGet feed (configurable in `nuget.config`) |
| Source language | C# 13 |

---

## 3. Vision, Goals, Non-Goals

### 3.1 Vision

A new API project should start at 80% complete. The remaining 20% is your business logic. Forge handles the rest — boringly, consistently, beautifully.

### 3.2 Goals (in priority order)

| # | Goal | Measurable |
|---|---|---|
| G1 | Eliminate repetitive plumbing across API projects | "Before/after" sample shows ≥70% LoC reduction in a controller |
| G2 | Best-in-class IntelliSense experience | Every public surface has XML docs; fluent builders chain via marker interfaces |
| G3 | Zero-config defaults that work, with surgical override points | `AddForge()` with no arguments produces a working API |
| G4 | Enforce consistent response/error shapes across projects | Single `ApiResponse<T>` shape; single `Error` type; RFC 7807 for ProblemDetails |
| G5 | Modular by design — future packages slot in | `IForgeBuilder` extension points documented in §10 |
| G6 | Private NuGet feed distribution with SemVer | CI publishes on tag push |
| G7 | High quality bar | ≥85% test coverage; zero warnings; 100% public-API XML doc coverage |

### 3.3 Non-Goals (out of scope for v1.0)

- Authentication / authorization → deferred to `Forge.Auth` (v2)
- Multi-tenant resolution → deferred to `Forge.MultiTenancy` (v2)
- Audit trail / change tracking → deferred to `Forge.Audit` (v3)
- ORM / data-access abstractions — consumers use EF Core / Dapper directly
- Background jobs — consumers use Hangfire / Quartz
- Distributed caching strategy beyond basic helpers — consumers use `IDistributedCache`
- gRPC, SignalR, GraphQL — REST + Minimal API focused
- Front-end TypeScript client generation — possible later via Roslyn source generator

---

## 4. Quality Requirements (Normative)

These rules apply to every project in the solution, enforced by `Directory.Build.props`.

### 4.1 Warnings as Errors

- `TreatWarningsAsErrors` = `true` across all projects
- `EnforceCodeStyleInBuild` = `true`
- `Nullable` = `enable`
- `ImplicitUsings` = `enable`
- `AnalysisMode` = `Recommended`
- `AnalysisLevel` = `latest-recommended`
- `LangVersion` = `latest`

A build that produces a warning fails CI.

### 4.2 XML Documentation — MANDATORY for every public surface

- `GenerateDocumentationFile` = `true` across all projects
- `CS1591` (missing XML comment on publicly visible type or member) is **not** suppressed — it must produce an error via `TreatWarningsAsErrors`
- Every public **type** must have `<summary>` and `<remarks>` where behavior is non-obvious
- Every public **member** (property, method, constructor, event, indexer, operator) must have `<summary>`
- Every method **parameter** must have `<param>`
- Every method **return value** (non-void) must have `<returns>`
- Every **type parameter** must have `<typeparam>`
- Every **thrown exception** documented via `<exception>`
- Where behavior is instructive, include `<example>` with a code block
- Use `<see cref="..."/>` for cross-references; never write a bare type name

**Style guide for XML docs** lives in Section 11 and Appendix D.

### 4.3 Analyzers (required NuGet packages, all projects)

- `Microsoft.CodeAnalysis.NetAnalyzers` (built-in, ensure enabled)
- `StyleCop.Analyzers` — code style enforcement, including doc rules
- `Roslynator.Analyzers` — additional quality rules
- `Meziantou.Analyzer` — strong defaults around async, threading, allocations

Suppression of any specific rule must be justified in `.editorconfig` with a comment.

### 4.4 Code style

- Enforced via `.editorconfig` (full content in Appendix B)
- File-scoped namespaces only
- `var` only when type is apparent from RHS
- 4-space indentation
- Allman braces for types/methods, K&R for control flow is **not** permitted — Allman everywhere
- Sealed by default — open classes only when intended for inheritance and documented as such
- `readonly` everywhere applicable
- No `region` directives
- No `partial` except for source generators

### 4.5 Testing requirements

- xUnit + FluentAssertions
- ≥85% line coverage across `src/` (enforced in CI via Coverlet + ReportGenerator)
- All public methods have at least one happy-path and one failure-path test (where applicable)
- Integration tests use `WebApplicationFactory<T>` against the sample API

### 4.6 Nullable reference types

- Enabled solution-wide
- No `null!` forgiving operator without comment justifying why
- Public APIs annotate nullability precisely

### 4.7 Forbidden patterns

- `throw new Exception(...)` — use a specific exception type or `Result.Failure(...)`
- Static mutable state
- `async void` (except for event handlers, none expected here)
- `.Result` / `.Wait()` on Tasks — use `await`
- `string.Format` for log messages — use structured logging `{Placeholder}`
- Catch-all `catch (Exception)` without rethrow or specific handling

---

## 5. Package Architecture

### 5.1 NuGet packages (v1.0)

| Package | TargetFrameworks | Purpose |
|---|---|---|
| `Forge` | `net10.0;net8.0` | Core types: `Result`, `Result<T>`, `Error`, `ApiResponse<T>`, `PagedResult<T>`, `IRequestContext`. No ASP.NET dependency. |
| `Forge.Abstractions` | `net10.0;net8.0` | Interfaces & contracts only — for downstream packages that want to depend on contracts without the implementation. |
| `Forge.AspNetCore` | `net10.0;net8.0` | ASP.NET Core middleware, filters, endpoint conventions, exception handler, builder, registration extensions. Depends on `Forge` + `Forge.Abstractions`. |
| `Forge.Validation` | `net10.0;net8.0` | FluentValidation integration + automatic validation filter. Depends on `Forge.AspNetCore`. |

### 5.2 Dependency graph

```
Forge.Validation ──► Forge.AspNetCore ──► Forge ──► Forge.Abstractions
                            │                ▲
                            └────────────────┘
```

`Forge.Abstractions` exists to allow future packages (`Forge.Auth`, etc.) to depend on contracts without taking a dependency on the full `Forge` implementation. Critical for clean evolution.

### 5.3 Public namespaces

| Namespace | Contents |
|---|---|
| `Forge` | Top-level result/response types |
| `Forge.Results` | `Result`, `Result<T>`, `Error`, `ErrorType` |
| `Forge.Responses` | `ApiResponse<T>`, `ApiError`, `ApiMeta` |
| `Forge.Pagination` | `PageRequest`, `PagedResult<T>` |
| `Forge.RequestContext` | `IRequestContext`, `RequestContext` |
| `Forge.AspNetCore` | `IForgeBuilder`, `AddForge`, `UseForge` |
| `Forge.AspNetCore.Middleware` | All middleware types |
| `Forge.AspNetCore.Filters` | Endpoint filters |
| `Forge.AspNetCore.EndpointConventions` | `ProducesApiResponse<T>`, `ValidatesRequest<T>` |
| `Forge.AspNetCore.ProblemDetails` | Exception → ProblemDetails mapping |
| `Forge.Validation` | Validation builder, filter, registration |
| `Forge.Abstractions` | Cross-package interfaces |

---

## 6. Repository Structure

```
forge/
├── .config/
│   └── dotnet-tools.json                 # local tools manifest
├── .editorconfig                          # see Appendix B
├── .gitattributes
├── .gitignore
├── .github/
│   └── workflows/
│       ├── ci.yml                         # build + test on PR
│       └── release.yml                    # pack + publish on tag
├── Directory.Build.props                  # see Appendix A
├── Directory.Packages.props               # Central Package Management
├── nuget.config                           # private feed
├── stylecop.json                          # StyleCop config
├── Forge.sln
├── LICENSE
├── README.md
├── CHANGELOG.md
├── CONTRIBUTING.md
│
├── src/
│   ├── Forge/
│   │   ├── Forge.csproj
│   │   ├── Results/
│   │   │   ├── Result.cs
│   │   │   ├── ResultOfT.cs
│   │   │   ├── Error.cs
│   │   │   ├── ErrorType.cs
│   │   │   └── ResultExtensions.cs        # Map, Bind, Tap, Match
│   │   ├── Responses/
│   │   │   ├── ApiResponse.cs             # generic + non-generic
│   │   │   ├── ApiError.cs
│   │   │   └── ApiMeta.cs
│   │   ├── Pagination/
│   │   │   ├── PageRequest.cs
│   │   │   └── PagedResult.cs
│   │   └── RequestContext/
│   │       └── IRequestContext.cs
│   │
│   ├── Forge.Abstractions/
│   │   ├── Forge.Abstractions.csproj
│   │   └── (interfaces only — see §10)
│   │
│   ├── Forge.AspNetCore/
│   │   ├── Forge.AspNetCore.csproj
│   │   ├── Builder/
│   │   │   ├── IForgeBuilder.cs
│   │   │   ├── ForgeBuilder.cs
│   │   │   └── ForgeOptions.cs
│   │   ├── Registration/
│   │   │   ├── ForgeServiceCollectionExtensions.cs
│   │   │   └── ForgeApplicationBuilderExtensions.cs
│   │   ├── Middleware/
│   │   │   ├── CorrelationIdMiddleware.cs
│   │   │   ├── RequestContextMiddleware.cs
│   │   │   └── RequestLoggingMiddleware.cs
│   │   ├── Filters/
│   │   │   └── ApiResponseEnvelopeFilter.cs
│   │   ├── EndpointConventions/
│   │   │   ├── ProducesApiResponseConventions.cs
│   │   │   └── ResultEndpointExtensions.cs
│   │   ├── ProblemDetails/
│   │   │   ├── ForgeExceptionHandler.cs
│   │   │   ├── ExceptionMappingRegistry.cs
│   │   │   └── KnownExceptions/
│   │   │       ├── NotFoundException.cs
│   │   │       ├── ConflictException.cs
│   │   │       └── ValidationException.cs
│   │   ├── Options/
│   │   │   └── ValidatedOptionsExtensions.cs
│   │   └── HealthChecks/
│   │       └── ForgeHealthCheckExtensions.cs
│   │
│   └── Forge.Validation/
│       ├── Forge.Validation.csproj
│       ├── ValidationBuilder.cs
│       ├── ForgeValidationExtensions.cs
│       └── Filters/
│           └── ValidationEndpointFilter.cs
│
├── tests/
│   ├── Forge.Tests/
│   ├── Forge.AspNetCore.Tests/
│   ├── Forge.Validation.Tests/
│   └── Forge.IntegrationTests/           # against samples/Forge.Sample.Api
│
├── samples/
│   └── Forge.Sample.Api/                 # minimal API showcasing every feature
│
└── docs/
    ├── getting-started.md
    ├── result-pattern.md
    ├── response-envelope.md
    ├── exception-handling.md
    ├── validation.md
    ├── pagination.md
    ├── request-context.md
    ├── logging.md
    └── migration-from-vanilla.md
```

---

## 7. Build Configuration

Full file contents are in the appendices. This section gives the rationale.

| File | Purpose | Appendix |
|---|---|---|
| `Directory.Build.props` | Shared MSBuild properties — WaE, nullable, doc gen, analyzers, package metadata | A |
| `Directory.Packages.props` | Central Package Management — single source of truth for package versions | A |
| `.editorconfig` | Code style + analyzer rule severity | B |
| `stylecop.json` | StyleCop config — company name, copyright header template | A |
| `nuget.config` | Private feed reference | A |

**Key enforcement points (from `Directory.Build.props`):**

```xml
<PropertyGroup>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <LangVersion>latest</LangVersion>
  <AnalysisMode>Recommended</AnalysisMode>
  <AnalysisLevel>latest-recommended</AnalysisLevel>
</PropertyGroup>
```

CS1591 is *not* added to `NoWarn` — so any public type/member missing XML doc breaks the build.

---

## 8. Implementation Plan — Phased

Each phase has: **Goal** • **Files to create** • **Acceptance criteria (DoD)** • **Test requirements**. Phases must be completed in order.

### Phase 0 — Repository & Build Bootstrap

**Goal:** A clean repo that builds with zero output, no projects yet, but enforces all quality gates.

**Files to create:**
- `Forge.sln` (empty)
- `Directory.Build.props` (full content per Appendix A)
- `Directory.Packages.props` (full content per Appendix A)
- `.editorconfig` (full content per Appendix B)
- `stylecop.json`
- `nuget.config`
- `.gitignore`, `.gitattributes`
- `LICENSE`, `README.md` (stub), `CHANGELOG.md` (stub), `CONTRIBUTING.md` (stub)
- `.github/workflows/ci.yml`

**DoD:**
- `dotnet build` from repo root succeeds with no output (no projects exist yet)
- `dotnet format --verify-no-changes` succeeds
- CI workflow runs on PR and passes

---

### Phase 1 — `Forge` core package

**Goal:** All non-ASP.NET types. Zero ASP.NET dependencies. Fully tested.

**Files to create (under `src/Forge/`):**

1. `Results/ErrorType.cs` — enum: `None, Failure, Validation, NotFound, Conflict, Forbidden, Unauthorized`
2. `Results/Error.cs` — `public sealed record Error(string Code, string Message, ErrorType Type)` with factory methods `NotFound`, `Validation`, `Conflict`, `Forbidden`, `Unauthorized`, `Failure`, plus `Error.None`
3. `Results/Result.cs` — non-generic `readonly record struct`
4. `Results/ResultOfT.cs` — generic `Result<T>` `readonly record struct` with implicit conversions
5. `Results/ResultExtensions.cs` — `Map`, `Bind`, `Tap`, `Match`, `MapError` for both `Result` and `Result<T>`
6. `Responses/ApiResponse.cs` — `ApiResponse<T>` record + non-generic helper `ApiResponse.Success/Failure` static factories
7. `Responses/ApiError.cs` — `public sealed record ApiError(string Code, string Message, string? Field = null)`
8. `Responses/ApiMeta.cs` — `public sealed record ApiMeta { CorrelationId, Timestamp, Version }`
9. `Pagination/PageRequest.cs` — `record PageRequest(int Page = 1, int Size = 20, string? Sort = null)` with `MaxSize`, `Skip`, `Take` and clamping
10. `Pagination/PagedResult.cs` — `record PagedResult<T> { Items, Page, Size, TotalCount, TotalPages, HasNext, HasPrev }`
11. `RequestContext/IRequestContext.cs` — interface only (implementation lives in `Forge.AspNetCore`)

**Tests (under `tests/Forge.Tests/`):**
- One test class per production type
- Result: success construction, failure construction, implicit conversions from value, implicit conversions from error, Map (success + failure paths), Bind (success + failure paths), Tap, Match
- Error: factory methods produce correct `ErrorType`, equality semantics
- ApiResponse: serialization shape (snapshot test via Verify or direct JSON compare)
- PageRequest: clamping behavior at edges (0, MaxSize+1)
- PagedResult: TotalPages math, HasNext/HasPrev at boundaries

**DoD:**
- `Forge.csproj` builds clean
- `dotnet test tests/Forge.Tests` passes 100%
- Coverage on `src/Forge` ≥90%
- Every public type and member has XML doc — verified by zero CS1591 warnings
- `Forge.dll` and `Forge.xml` are produced in `bin/Release`

---

### Phase 2 — `Forge.Abstractions`

**Goal:** Interface-only package for downstream extensibility.

**Files to create:**
- Empty `Forge.Abstractions.csproj` for now — re-exports `IRequestContext` from `Forge` via type-forwarding *or* moves the interface here (decision: **move it here**, and `Forge` references `Forge.Abstractions`)
- Update `Forge.csproj` to reference `Forge.Abstractions`

**DoD:**
- Both packages build clean
- No circular references
- `IRequestContext` consumers only need `Forge.Abstractions`

---

### Phase 3 — `Forge.AspNetCore`

**Goal:** Full middleware pipeline, builder, registration extensions, exception handling, response envelope wrapping, endpoint conventions.

**Files to create (under `src/Forge.AspNetCore/`):**

#### 3.1 Builder & options

- `Builder/IForgeBuilder.cs` — fluent builder interface, returns self from every method
- `Builder/ForgeBuilder.cs` — implementation
- `Builder/ForgeOptions.cs` — strongly-typed options aggregating sub-options

Public surface (signature only — full XML docs in implementation):

```csharp
public interface IForgeBuilder
{
    IServiceCollection Services { get; }
    IForgeBuilder UseStandardResponseEnvelope(Action<ResponseEnvelopeOptions>? configure = null);
    IForgeBuilder UseGlobalExceptionHandler(Action<ExceptionHandlerOptions>? configure = null);
    IForgeBuilder UseCorrelationId(Action<CorrelationIdOptions>? configure = null);
    IForgeBuilder UseRequestLogging(Action<RequestLoggingOptions>? configure = null);
    IForgeBuilder UseProblemDetails(Action<ProblemDetailsOptions>? configure = null);
    IForgeBuilder ConfigureJson(Action<JsonSerializerOptions> configure);
    IForgeBuilder ConfigureExceptionMapping(Action<ExceptionMappingRegistry> configure);
}
```

#### 3.2 Registration

- `Registration/ForgeServiceCollectionExtensions.cs`
  - `AddForge(this IServiceCollection, Action<IForgeBuilder>? configure = null)`
- `Registration/ForgeApplicationBuilderExtensions.cs`
  - `UseForge(this IApplicationBuilder)` — wires middleware in the correct, fixed order

#### 3.3 Middleware (in registration order)

1. `Middleware/CorrelationIdMiddleware.cs` — reads/writes `X-Correlation-Id`, generates ULID if absent
2. `Middleware/RequestContextMiddleware.cs` — populates the scoped `IRequestContext`
3. `Middleware/RequestLoggingMiddleware.cs` — structured logging with redaction support

#### 3.4 Filters & endpoint conventions

- `Filters/ApiResponseEnvelopeFilter.cs` — wraps `Result<T>` returns in `ApiResponse<T>`
- `EndpointConventions/ResultEndpointExtensions.cs` — minimal API helpers
- `EndpointConventions/ProducesApiResponseConventions.cs` — OpenAPI metadata

#### 3.5 ProblemDetails / exception handling

- `ProblemDetails/ForgeExceptionHandler.cs` — implements `IExceptionHandler`
- `ProblemDetails/ExceptionMappingRegistry.cs` — `Register<TException>(int statusCode, string code)`
- `ProblemDetails/KnownExceptions/*.cs` — `NotFoundException`, `ConflictException`, `ValidationException`

#### 3.6 Options helpers

- `Options/ValidatedOptionsExtensions.cs` — `AddValidatedOptions<T>` extension method

#### 3.7 Health checks

- `HealthChecks/ForgeHealthCheckExtensions.cs` — `MapForgeHealthChecks(app)` → `/health`, `/health/ready`, `/health/live`

**Tests (under `tests/Forge.AspNetCore.Tests/`):**
- Unit tests for each middleware (correlation ID flow, redaction logic, exception mapping)
- Filter tests for envelope wrapping (Result success → ApiResponse, Result failure → ApiResponse with errors, exception → ApiResponse + correct status)
- Builder tests — chaining returns self, options bind correctly

**DoD:**
- `Forge.AspNetCore.csproj` builds clean
- All unit tests pass
- ≥85% coverage
- Every public surface has full XML docs

---

### Phase 4 — `Forge.Validation`

**Goal:** FluentValidation integration with automatic validation filter.

**Files to create (under `src/Forge.Validation/`):**

- `ValidationBuilder.cs` — `IValidationBuilder` with `AddValidatorsFromAssembly`, `AddValidatorsFromAssemblyContaining<T>`
- `ForgeValidationExtensions.cs` — extends `IForgeBuilder` with `UseValidation(Action<IValidationBuilder>)`
- `Filters/ValidationEndpointFilter.cs` — endpoint filter that runs validators and short-circuits to `422` on failure with all field errors mapped into `ApiResponse.Errors`

**Tests:**
- Validator registration discovers all `AbstractValidator<T>` in an assembly
- Filter behavior: passes on valid input, returns 422 with errors on invalid input
- Multiple validators on same type aggregate errors

**DoD:**
- Build clean, tests pass, ≥85% coverage, XML docs complete

---

### Phase 5 — `samples/Forge.Sample.Api`

**Goal:** A runnable minimal API that demonstrates every feature in §9. Doubles as the integration test target.

**Must demonstrate:**
- `AddForge(...)` with full fluent config
- A controller endpoint returning `Result<UserDto>`
- A minimal API endpoint returning `Result<UserDto>`
- A POST endpoint with `CreateUserRequest` + validator → automatic validation
- A GET endpoint returning `PagedResult<UserDto>` with `PageRequest` from query string
- An endpoint that throws `NotFoundException` to demonstrate exception → ProblemDetails mapping
- Health check endpoints
- Correlation ID echo in response header
- Structured logging (Serilog console sink in development)

**`tests/Forge.IntegrationTests/`:**
- `WebApplicationFactory<Program>` against the sample
- Test every demonstrated feature end-to-end (request → assert response shape, headers, status)

**DoD:**
- `dotnet run` in sample serves successfully
- Integration tests pass
- README has a "Run the sample" section

---

### Phase 6 — Documentation, CI/CD, Release

**Goal:** Library is consumable.

**Tasks:**
1. Fill in `docs/` — one feature per file with code examples (copied from `samples/Forge.Sample.Api`)
2. Fill in `README.md` — install instructions, quick start, feature list with links to `docs/`
3. Fill in `CONTRIBUTING.md` — branching, commit conventions, release process
4. Fill in `CHANGELOG.md` — initial v1.0.0 entry following Keep a Changelog
5. Complete `.github/workflows/release.yml` — pack on tag push, publish to private feed
6. Tag `v1.0.0` → CI publishes

**DoD:**
- All four packages appear on the private feed at version `1.0.0`
- A fresh consumer project can `dotnet add package Forge.AspNetCore` and use it
- README + docs are complete and accurate

---

## 9. Feature Specifications

These are normative behavior specs. Implementations must match.

### 9.1 Result Pattern (`Forge.Results`)

```csharp
public readonly record struct Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success();
    public static Result Failure(Error error);

    public static implicit operator Result(Error error);
}

public readonly record struct Result<T>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public Error Error { get; }

    public static Result<T> Success(T value);
    public static Result<T> Failure(Error error);

    public static implicit operator Result<T>(T value);
    public static implicit operator Result<T>(Error error);
}

public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);

    public static Error NotFound(string code, string message);
    public static Error Validation(string code, string message);
    public static Error Conflict(string code, string message);
    public static Error Forbidden(string code, string message);
    public static Error Unauthorized(string code, string message);
    public static Error Failure(string code, string message);
}

public enum ErrorType
{
    None, Failure, Validation, NotFound, Conflict, Forbidden, Unauthorized
}
```

**Extensions:**

```csharp
public static class ResultExtensions
{
    public static Result<TOut> Map<TIn, TOut>(this Result<TIn> r, Func<TIn, TOut> mapper);
    public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> r, Func<TIn, Result<TOut>> binder);
    public static Result<T> Tap<T>(this Result<T> r, Action<T> action);
    public static TOut Match<TIn, TOut>(this Result<TIn> r, Func<TIn, TOut> onSuccess, Func<Error, TOut> onFailure);
    public static Result<T> MapError<T>(this Result<T> r, Func<Error, Error> mapper);

    // Async overloads accepting Task<Result<T>> and async lambdas
}
```

### 9.2 Standard Response Envelope (`Forge.Responses`)

```csharp
public sealed record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public IReadOnlyList<ApiError> Errors { get; init; } = [];
    public ApiMeta Meta { get; init; } = new();

    public static ApiResponse<T> Ok(T data, ApiMeta? meta = null);
    public static ApiResponse<T> Fail(IReadOnlyList<ApiError> errors, ApiMeta? meta = null);
    public static ApiResponse<T> Fail(ApiError error, ApiMeta? meta = null);
}

public sealed record ApiError(string Code, string Message, string? Field = null);

public sealed record ApiMeta
{
    public string CorrelationId { get; init; } = string.Empty;
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
    public string? Version { get; init; }
}
```

**Wire format — success:**

```json
{
  "success": true,
  "data": { "id": 42, "name": "Sample" },
  "errors": [],
  "meta": { "correlationId": "01J9...", "timestamp": "2026-05-14T10:30:00Z", "version": "v1" }
}
```

**Wire format — failure:**

```json
{
  "success": false,
  "data": null,
  "errors": [ { "code": "NOT_FOUND", "message": "User 42 not found" } ],
  "meta": { "correlationId": "01J9...", "timestamp": "2026-05-14T10:30:00Z", "version": "v1" }
}
```

### 9.3 Exception → ProblemDetails Mapping

| Exception | HTTP status | `ApiError.Code` |
|---|---|---|
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.NotFoundException` | 404 | `NOT_FOUND` |
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.ConflictException` | 409 | `CONFLICT` |
| `Forge.AspNetCore.ProblemDetails.KnownExceptions.ValidationException` | 422 | `VALIDATION_FAILED` |
| `UnauthorizedAccessException` | 401 | `UNAUTHORIZED` |
| `OperationCanceledException` | 499 | `CLIENT_CLOSED_REQUEST` |
| `TimeoutException` | 504 | `GATEWAY_TIMEOUT` |
| `NotImplementedException` | 501 | `NOT_IMPLEMENTED` |
| any other | 500 | `UNHANDLED` |

Consumers can override via `ConfigureExceptionMapping(map => map.Register<MyEx>(409, "MY_CODE"))`.

In `Development` environment, response includes a `detail` field with exception type + message; in other environments, generic message only.

### 9.4 Validation Pipeline (`Forge.Validation`)

- `AddValidatorsFromAssembly` scans for all `AbstractValidator<T>` and registers them as scoped `IValidator<T>`
- `ValidationEndpointFilter` runs the appropriate validator for the bound model
- On failure: short-circuits, returns `422` with `ApiResponse` populated; `errors[]` has one `ApiError` per validation failure, with `Field` set to the property name and `Code` set to the FluentValidation error code

### 9.5 Pagination (`Forge.Pagination`)

```csharp
public sealed record PageRequest
{
    public int Page { get; init; } = 1;
    public int Size { get; init; } = 20;
    public string? Sort { get; init; }

    public const int DefaultSize = 20;
    public const int MaxSize = 200;
    public const int MinSize = 1;

    public int Skip => Math.Max(0, (Page - 1) * Take);
    public int Take => Math.Clamp(Size, MinSize, MaxSize);
}

public sealed record PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int Size { get; init; }
    public long TotalCount { get; init; }
    public int TotalPages => Size > 0 ? (int)Math.Ceiling(TotalCount / (double)Size) : 0;
    public bool HasNext => Page < TotalPages;
    public bool HasPrev => Page > 1;

    public static PagedResult<T> Empty(PageRequest request);
}
```

EF Core extension method (in `Forge.AspNetCore` since it depends on `Microsoft.EntityFrameworkCore`):

```csharp
public static Task<PagedResult<T>> ToPagedResultAsync<T>(
    this IQueryable<T> source,
    PageRequest request,
    CancellationToken ct = default);
```

**Decision flag (Section 16):** Should the EF dependency live in `Forge.AspNetCore` or a separate `Forge.EntityFrameworkCore` package? Default: separate package, deferred to v1.1.

For v1.0, provide a non-EF `ToPagedResult` extension on `IEnumerable<T>` only.

### 9.6 Request Context & Correlation ID

```csharp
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

- Resolved as scoped DI
- Populated by `RequestContextMiddleware`
- Correlation ID source: incoming header `X-Correlation-Id` (configurable name), else newly generated ULID
- Response always echoes the header
- Pushed into `LogContext` for structured-logging frameworks (Serilog and Microsoft.Extensions.Logging both supported)

### 9.7 Request/Response Logging

```csharp
public sealed class RequestLoggingOptions
{
    public bool IncludeRequestBody { get; set; } = false;
    public bool IncludeResponseBody { get; set; } = false;
    public int MaxBodySizeBytes { get; set; } = 4096;
    public IReadOnlyList<string> RedactHeaders { get; set; } = ["Authorization", "Cookie", "X-Api-Key"];
    public IReadOnlyList<string> RedactJsonFields { get; set; } = ["password", "token", "secret"];
    public LogLevel MinimumLevel { get; set; } = LogLevel.Information;
}
```

Each request produces two log entries (start, finish) with: correlationId, method, path, status, durationMs, requestBytes, responseBytes.

### 9.8 Options Helpers

```csharp
public static IServiceCollection AddValidatedOptions<TOptions>(
    this IServiceCollection services,
    IConfiguration section)
    where TOptions : class;
```

Internally calls `AddOptions<TOptions>().Bind(section).ValidateDataAnnotations().ValidateOnStart()`.

### 9.9 Fluent Registration

The canonical usage:

```csharp
builder.Services.AddForge(opt => opt
    .UseStandardResponseEnvelope()
    .UseGlobalExceptionHandler(eh => eh.IncludeStackTraceInDevelopment = true)
    .UseCorrelationId(cid => cid.HeaderName = "X-Correlation-Id")
    .UseRequestLogging(log =>
    {
        log.IncludeRequestBody = true;
        log.RedactHeaders = ["Authorization", "Cookie"];
    })
    .UseProblemDetails()
    .ConfigureJson(json =>
    {
        json.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    }));

builder.Services.AddForgeValidation(v =>
    v.AddValidatorsFromAssemblyContaining<Program>());

var app = builder.Build();
app.UseForge();
app.MapForgeHealthChecks();
```

`UseForge()` wires every middleware in the correct fixed order:

```
CorrelationId → RequestContext → ExceptionHandler → RequestLogging → [user pipeline]
```

---

## 10. Public API Contract (cheat sheet)

```csharp
// ─── Forge ────────────────────────────────────────────────
namespace Forge.Results;
public readonly record struct Result;
public readonly record struct Result<T>;
public sealed record Error(string Code, string Message, ErrorType Type);
public enum ErrorType { None, Failure, Validation, NotFound, Conflict, Forbidden, Unauthorized }
public static class ResultExtensions { /* Map, Bind, Tap, Match, MapError */ }

namespace Forge.Responses;
public sealed record ApiResponse<T>;
public sealed record ApiError(string Code, string Message, string? Field = null);
public sealed record ApiMeta;

namespace Forge.Pagination;
public sealed record PageRequest;
public sealed record PagedResult<T>;

// ─── Forge.Abstractions ──────────────────────────────────
namespace Forge.RequestContext;
public interface IRequestContext;

// ─── Forge.AspNetCore ────────────────────────────────────
namespace Forge.AspNetCore;
public interface IForgeBuilder;
public static class ForgeServiceCollectionExtensions
{
    public static IServiceCollection AddForge(this IServiceCollection s, Action<IForgeBuilder>? configure = null);
}
public static class ForgeApplicationBuilderExtensions
{
    public static IApplicationBuilder UseForge(this IApplicationBuilder app);
}
public static class EndpointConventionExtensions
{
    public static RouteHandlerBuilder ProducesApiResponse<T>(this RouteHandlerBuilder b);
    public static IEndpointConventionBuilder MapForgeHealthChecks(this IEndpointRouteBuilder app);
}

// ─── Forge.Validation ────────────────────────────────────
namespace Forge.Validation;
public interface IValidationBuilder
{
    IValidationBuilder AddValidatorsFromAssembly(Assembly assembly);
    IValidationBuilder AddValidatorsFromAssemblyContaining<T>();
}
public static class ForgeValidationServiceCollectionExtensions
{
    public static IServiceCollection AddForgeValidation(this IServiceCollection s, Action<IValidationBuilder> configure);
}
```

---

## 11. XML Documentation Standards

### 11.1 Coverage

Every `public` (and `protected` non-`sealed`) symbol must have XML documentation. Internal members are encouraged but not required.

### 11.2 Required tags per symbol type

| Symbol | Required tags | Recommended tags |
|---|---|---|
| Class / struct / record / interface | `<summary>` | `<remarks>`, `<example>`, `<typeparam>` |
| Enum | `<summary>` on the type and **every member** | — |
| Property | `<summary>` | `<value>`, `<remarks>` |
| Method | `<summary>`, `<param>` per arg, `<returns>` if non-void | `<exception>`, `<remarks>`, `<example>` |
| Constructor | `<summary>`, `<param>` per arg | `<exception>` |
| Operator | `<summary>`, `<param>`, `<returns>` | — |
| Event | `<summary>` | — |
| Field (public constant) | `<summary>` | — |

### 11.3 Style rules

- Summaries are full sentences ending in a period
- Summaries use third-person, present tense ("Gets...", "Represents...", "Maps...") — not "This method gets..."
- Cross-references use `<see cref="TypeName"/>` — never write a bare type name in prose
- `<paramref name="..."/>` for parameter mentions
- Code in examples wrapped in `<code>` blocks with `language="csharp"` attribute
- For methods that can throw, document with `<exception cref="ExType">Thrown when...</exception>`

### 11.4 Examples — see Appendix D

---

## 12. Testing Strategy

| Layer | Framework | Target coverage |
|---|---|---|
| Unit | xUnit + FluentAssertions | ≥90% on `Forge`, ≥85% elsewhere |
| Integration | `WebApplicationFactory<Program>` against sample | All features in §9 exercised end-to-end |
| Snapshot | Verify | Response envelope JSON shape per scenario |
| Performance | BenchmarkDotNet | Optional in v1.0 — baseline allocations on hot paths (Result, middleware) |

Coverage measured via Coverlet, reported via ReportGenerator, enforced in CI: PR fails if coverage drops below thresholds.

Test naming convention: `MethodName_StateUnderTest_ExpectedBehavior`.

---

## 13. Documentation Strategy

| Artifact | Audience | Owner |
|---|---|---|
| XML doc comments | IDE consumers | Code |
| `README.md` | First-time evaluators | Phase 6 |
| `docs/getting-started.md` | New consumers | Phase 6 |
| `docs/<feature>.md` | Reference per feature | Phase 6 |
| `samples/Forge.Sample.Api` | Copy-paste users | Phase 5 |
| `CHANGELOG.md` | Upgraders | Per release |

---

## 14. Versioning & Release Plan

### 14.1 SemVer (strict)

- **Major** (1.0.0 → 2.0.0): breaking public API changes
- **Minor** (1.0.0 → 1.1.0): new features, backward compatible
- **Patch** (1.0.0 → 1.0.1): bug fixes only

Pre-releases: `1.1.0-beta.1`, `1.1.0-rc.1`.

### 14.2 Branching

- `main` — always releasable
- `feature/*` — short-lived
- `release/*` — release-prep branches
- No long-lived branches

### 14.3 Release process

1. Bump `<Version>` in `Directory.Build.props`
2. Update `CHANGELOG.md`
3. PR → review → merge
4. Tag `v1.0.0` from `main`
5. CI workflow `release.yml` packs and publishes all four packages

### 14.4 Package metadata (set in `Directory.Build.props`)

```xml
<PropertyGroup>
  <Authors>Forge Contributors</Authors>
  <Company>Forge</Company>
  <Product>Forge</Product>
  <Copyright>Copyright © 2026</Copyright>
  <PackageReadmeFile>README.md</PackageReadmeFile>
  <PackageLicenseFile>LICENSE</PackageLicenseFile>
  <PackageTags>aspnetcore;api;foundation;result;validation;pagination</PackageTags>
  <RepositoryType>git</RepositoryType>
  <IncludeSymbols>true</IncludeSymbols>
  <SymbolPackageFormat>snupkg</SymbolPackageFormat>
  <PublishRepositoryUrl>true</PublishRepositoryUrl>
  <EmbedUntrackedSources>true</EmbedUntrackedSources>
  <ContinuousIntegrationBuild Condition="'$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>
</PropertyGroup>
```

---

## 15. Roadmap

| Version | Scope | Trigger |
|---|---|---|
| **v1.0** | Foundation (this plan) | First release |
| v1.1 | EF Core pagination package, Roslyn analyzer warning on un-handled Result | +6 weeks |
| v1.2 | Source generators for endpoint registration | +3 months |
| **v2.0 `Forge.Auth`** | Sessions, JWT, OAuth2/OIDC, permission attributes, federation helpers | After v1 stable |
| **v2.0 `Forge.MultiTenancy`** | Tenant resolution, tenant context, EF query filters | Parallel to Auth |
| **v3.0 `Forge.Audit`** | Auto-audit via attributes, change history, soft delete | After Auth |
| v3.1 | `Forge.Caching` — distributed cache abstractions with stampede protection | TBD |
| v3.2 | `Forge.Outbox` — transactional outbox pattern | TBD |

---

## 16. Open Decisions (resolve before implementation)

1. **Should `IRequestContext` live in `Forge` or `Forge.Abstractions`?** → Decided: `Forge.Abstractions`.
2. **Build our own `Result` or wrap `ErrorOr`/`FluentResults`?** → Decided: build our own. Reasons: full IntelliSense control, no external dependency, simpler to extend.
3. **FluentValidation version pin?** → Pin to `^11.x`; allow consumer to override.
4. **EF Core pagination location?** → Defer to v1.1, separate package `Forge.EntityFrameworkCore`. v1.0 ships `IEnumerable<T>` extension only.
5. **License?** → Proprietary "All Rights Reserved" for v1.0.
6. **OpenAPI / Swashbuckle integration?** → Defer to v1.1. v1.0 sample uses raw Swashbuckle.
7. **ULID library choice for CorrelationId?** → Use built-in `Guid.CreateVersion7()` (.NET 9+) — no external dep. For `net8.0` target, fall back to `Guid.NewGuid()`.

---

## 17. Definition of Done — v1.0 Release

Tick every box before publishing the `v1.0.0` tag:

**Code quality**
- [ ] Zero build warnings across all projects
- [ ] All four packages build under `net10.0` and `net8.0`
- [ ] `dotnet format --verify-no-changes` passes
- [ ] All analyzer rules pass (StyleCop, Roslynator, Meziantou, .NET Analyzers)
- [ ] 100% XML doc coverage on public surface (zero CS1591)
- [ ] No `null!` forgiving operator without an inline justification comment
- [ ] No `Exception` thrown directly (only specific subclasses)

**Tests**
- [ ] ≥90% coverage on `Forge`
- [ ] ≥85% coverage on `Forge.AspNetCore` and `Forge.Validation`
- [ ] All integration tests green against the sample API
- [ ] Snapshot tests cover every response envelope shape

**Packaging**
- [ ] All four `.nupkg` files generated with correct metadata
- [ ] `.snupkg` symbol packages generated
- [ ] Each package contains its README.md
- [ ] XML doc files (`Forge.xml` etc.) are inside each `.nupkg`

**Documentation**
- [ ] `README.md` complete with install + quick-start
- [ ] One `docs/<feature>.md` per feature in §9
- [ ] `CHANGELOG.md` has `1.0.0` entry
- [ ] Sample API runs and demonstrates every feature

**CI/CD**
- [ ] CI workflow runs on every PR (build + test + coverage report)
- [ ] Release workflow publishes to private feed on tag push
- [ ] A fresh API project can install `Forge.AspNetCore` from the feed and run

---

## Appendix A — `Directory.Build.props`

```xml
<Project>
  <PropertyGroup>
    <!-- Language -->
    <TargetFrameworks>net10.0;net8.0</TargetFrameworks>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>

    <!-- Quality gates -->
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <WarningsAsErrors />                              <!-- empty = ALL warnings -->
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <AnalysisMode>Recommended</AnalysisMode>
    <AnalysisLevel>latest-recommended</AnalysisLevel>

    <!-- Documentation -->
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <!-- Do NOT add CS1591 to NoWarn — missing XML docs MUST fail the build -->

    <!-- Determinism for reproducible builds -->
    <Deterministic>true</Deterministic>
    <ContinuousIntegrationBuild Condition="'$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>

    <!-- Package metadata (applies to src/* projects) -->
    <Authors>Forge Contributors</Authors>
    <Company>Forge</Company>
    <Product>Forge</Product>
    <Copyright>Copyright © 2026</Copyright>
    <PackageProjectUrl>https://example.com/forge</PackageProjectUrl>
    <RepositoryUrl>https://example.com/forge.git</RepositoryUrl>
    <RepositoryType>git</RepositoryType>
    <PackageLicenseFile>LICENSE</PackageLicenseFile>
    <PackageReadmeFile>README.md</PackageReadmeFile>
    <PackageTags>aspnetcore;api;foundation;result;validation;pagination</PackageTags>
    <IncludeSymbols>true</IncludeSymbols>
    <SymbolPackageFormat>snupkg</SymbolPackageFormat>
    <PublishRepositoryUrl>true</PublishRepositoryUrl>
    <EmbedUntrackedSources>true</EmbedUntrackedSources>

    <!-- Version (override via CI: -p:Version=1.0.0) -->
    <Version>1.0.0</Version>
  </PropertyGroup>

  <!-- Analyzers — applied to ALL projects -->
  <ItemGroup>
    <PackageReference Include="StyleCop.Analyzers" PrivateAssets="all" />
    <PackageReference Include="Roslynator.Analyzers" PrivateAssets="all" />
    <PackageReference Include="Meziantou.Analyzer" PrivateAssets="all" />
  </ItemGroup>

  <!-- Include LICENSE + README in every NuGet package -->
  <ItemGroup Condition="'$(IsPackable)' == 'true'">
    <None Include="$(MSBuildThisFileDirectory)LICENSE" Pack="true" PackagePath="\" />
    <None Include="$(MSBuildThisFileDirectory)README.md" Pack="true" PackagePath="\" />
  </ItemGroup>

  <!-- stylecop.json reference -->
  <ItemGroup>
    <AdditionalFiles Include="$(MSBuildThisFileDirectory)stylecop.json" Link="stylecop.json" />
  </ItemGroup>
</Project>
```

### `Directory.Packages.props` (Central Package Management)

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <!-- Production -->
    <PackageVersion Include="FluentValidation" Version="11.11.0" />
    <PackageVersion Include="FluentValidation.DependencyInjectionExtensions" Version="11.11.0" />

    <!-- Analyzers -->
    <PackageVersion Include="StyleCop.Analyzers" Version="1.2.0-beta.556" />
    <PackageVersion Include="Roslynator.Analyzers" Version="4.12.9" />
    <PackageVersion Include="Meziantou.Analyzer" Version="2.0.180" />

    <!-- Test -->
    <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="17.11.1" />
    <PackageVersion Include="xunit" Version="2.9.2" />
    <PackageVersion Include="xunit.runner.visualstudio" Version="2.8.2" />
    <PackageVersion Include="FluentAssertions" Version="6.12.2" />
    <PackageVersion Include="coverlet.collector" Version="6.0.2" />
    <PackageVersion Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.0.0" />
    <PackageVersion Include="Verify.Xunit" Version="28.0.0" />
  </ItemGroup>
</Project>
```

### `stylecop.json`

```json
{
  "$schema": "https://raw.githubusercontent.com/DotNetAnalyzers/StyleCopAnalyzers/master/StyleCop.Analyzers/StyleCop.Analyzers/Settings/stylecop.schema.json",
  "settings": {
    "documentationRules": {
      "companyName": "Forge",
      "copyrightText": "Copyright © {year} Forge. All rights reserved.",
      "variables": { "year": "2026" },
      "xmlHeader": false,
      "documentInterfaces": true,
      "documentExposedElements": true,
      "documentInternalElements": false,
      "documentPrivateElements": false,
      "documentPrivateFields": false
    },
    "orderingRules": {
      "usingDirectivesPlacement": "outsideNamespace",
      "systemUsingDirectivesFirst": true
    }
  }
}
```

### `nuget.config`

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <clear />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <!-- Replace with the actual private feed URL -->
    <add key="forge-private" value="https://your-private-feed/v3/index.json" />
  </packageSources>
  <packageSourceCredentials>
    <forge-private>
      <add key="Username" value="%FORGE_FEED_USER%" />
      <add key="ClearTextPassword" value="%FORGE_FEED_TOKEN%" />
    </forge-private>
  </packageSourceCredentials>
</configuration>
```

---

## Appendix B — `.editorconfig`

```ini
root = true

[*]
indent_style = space
charset = utf-8
end_of_line = lf
trim_trailing_whitespace = true
insert_final_newline = true

[*.{cs,csx}]
indent_size = 4
tab_width = 4

# File-scoped namespaces
csharp_style_namespace_declarations = file_scoped:error

# Allman braces everywhere
csharp_new_line_before_open_brace = all
csharp_new_line_before_else = true
csharp_new_line_before_catch = true
csharp_new_line_before_finally = true

# var
csharp_style_var_for_built_in_types = false:warning
csharp_style_var_when_type_is_apparent = true:warning
csharp_style_var_elsewhere = false:warning

# this. qualification
dotnet_style_qualification_for_field = false:warning
dotnet_style_qualification_for_property = false:warning
dotnet_style_qualification_for_method = false:warning
dotnet_style_qualification_for_event = false:warning

# Modern features
csharp_style_expression_bodied_methods = when_on_single_line:silent
csharp_style_expression_bodied_properties = when_on_single_line:warning
csharp_style_prefer_primary_constructors = true:warning
csharp_prefer_static_local_function = true:warning

# Naming
dotnet_naming_rule.interfaces_must_start_with_i.severity = error
dotnet_naming_rule.interfaces_must_start_with_i.symbols = interface_symbols
dotnet_naming_rule.interfaces_must_start_with_i.style = interface_style
dotnet_naming_symbols.interface_symbols.applicable_kinds = interface
dotnet_naming_style.interface_style.required_prefix = I
dotnet_naming_style.interface_style.capitalization = pascal_case

# Documentation — every public symbol must have XML doc
dotnet_diagnostic.CS1591.severity = error      # Missing XML comment for publicly visible type or member
dotnet_diagnostic.SA1600.severity = error      # Elements should be documented
dotnet_diagnostic.SA1601.severity = error      # Partial elements should be documented
dotnet_diagnostic.SA1602.severity = error      # Enumeration items should be documented

# StyleCop tweaks
dotnet_diagnostic.SA1101.severity = none       # Prefix local calls with 'this' — disabled, prefer no qualification
dotnet_diagnostic.SA1200.severity = none       # Using inside namespace — using "outside" via setting above
dotnet_diagnostic.SA1633.severity = none       # File header — not required
dotnet_diagnostic.SA1309.severity = none       # Field names must not begin with underscore — allowed
dotnet_diagnostic.SA1413.severity = none       # Use trailing comma in initializers — optional

# Specific high-value rules elevated to error
dotnet_diagnostic.CA1062.severity = error      # Validate arguments of public methods
dotnet_diagnostic.CA2007.severity = none       # ConfigureAwait — irrelevant for ASP.NET Core
dotnet_diagnostic.CA1812.severity = none       # Avoid uninstantiated internal classes — false-positives in DI

# Test projects relax some rules
[**/tests/**/*.cs]
dotnet_diagnostic.SA1600.severity = none
dotnet_diagnostic.CS1591.severity = none
dotnet_diagnostic.CA1707.severity = none       # Identifiers should not contain underscores — test names use them
```

---

## Appendix C — Implementation Prompt for Claude Code (Opus 4.7)

Copy/paste this block into Claude Code's initial message. Attach `Forge-Implementation-Plan.md` to the same conversation.

> You are implementing the `Forge` library based on the attached **Forge-Implementation-Plan.md**. This document is the authoritative specification.
>
> **Read the entire document before writing any code.** Pay special attention to Section 4 (Quality Requirements), Section 7 (Build Configuration), and Section 11 (XML Documentation Standards) — these rules apply to every file you produce.
>
> Execute the work in phase order (Section 8). Do not start phase *N+1* until phase *N*'s Definition of Done is satisfied.
>
> **Hard rules:**
> 1. Every public type and every public member must have rich XML documentation (`<summary>`, `<param>`, `<returns>`, etc.). Missing XML comments cause build failures by design — this is intentional, not something to suppress.
> 2. `TreatWarningsAsErrors` is on. The build must be 100% clean.
> 3. Write unit tests alongside production code. Each phase has stated coverage requirements.
> 4. Use the exact file/folder layout from Section 6.
> 5. Use exactly the build config in Appendices A and B.
> 6. Use the public API contract in Sections 9 and 10 — do not deviate without flagging.
> 7. If you encounter an ambiguity not covered by Section 16, stop and ask before guessing.
> 8. Use file-scoped namespaces, sealed classes by default, primary constructors where natural, and modern C# 13 idioms throughout.
>
> **Start with Phase 0** (repository bootstrap). When Phase 0's DoD is met, confirm before moving to Phase 1.
>
> Report status at the end of each phase: what's done, test coverage achieved, any deviations from the spec.

---

## Appendix D — XML Documentation Style Guide (with examples)

### D.1 Type-level documentation

```csharp
/// <summary>
/// Represents the outcome of an operation that produces a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
/// <remarks>
/// <para>
/// Use <see cref="Result{T}"/> instead of throwing exceptions for expected failure cases
/// (validation, not-found, business rule violations). Reserve exceptions for unexpected failures.
/// </para>
/// <para>
/// A <see cref="Result{T}"/> is either successful (<see cref="IsSuccess"/> is <see langword="true"/>,
/// <see cref="Value"/> holds the result) or failed (<see cref="IsFailure"/> is <see langword="true"/>,
/// <see cref="Error"/> describes the failure). The two states are mutually exclusive.
/// </para>
/// </remarks>
/// <example>
/// <code language="csharp">
/// public Result&lt;User&gt; GetUser(int id)
/// {
///     var user = _repository.Find(id);
///     if (user is null)
///     {
///         return Error.NotFound("USER_NOT_FOUND", $"User {id} does not exist.");
///     }
///     return user;
/// }
/// </code>
/// </example>
public readonly record struct Result<T>
```

### D.2 Method-level documentation

```csharp
/// <summary>
/// Projects the value of a successful <see cref="Result{TIn}"/> into a new shape.
/// </summary>
/// <typeparam name="TIn">The input value type.</typeparam>
/// <typeparam name="TOut">The output value type.</typeparam>
/// <param name="result">The result to map.</param>
/// <param name="mapper">The function that transforms the input value into the output value. Invoked only when <paramref name="result"/> is successful.</param>
/// <returns>
/// A new <see cref="Result{TOut}"/> containing the mapped value when the input is successful,
/// or the original <see cref="Error"/> propagated unchanged when the input has failed.
/// </returns>
/// <exception cref="ArgumentNullException">Thrown when <paramref name="mapper"/> is <see langword="null"/>.</exception>
public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> mapper);
```

### D.3 Property-level documentation

```csharp
/// <summary>
/// Gets a value indicating whether the operation succeeded.
/// </summary>
/// <value><see langword="true"/> when the operation produced a valid <see cref="Value"/>; otherwise, <see langword="false"/>.</value>
public bool IsSuccess { get; }
```

### D.4 Enum documentation

```csharp
/// <summary>
/// Classifies the category of a failure represented by an <see cref="Error"/>.
/// </summary>
public enum ErrorType
{
    /// <summary>Indicates the absence of an error. Used by <see cref="Error.None"/>.</summary>
    None,

    /// <summary>A generic, unclassified failure.</summary>
    Failure,

    /// <summary>The operation failed because input did not satisfy validation rules.</summary>
    Validation,

    /// <summary>The requested resource was not found.</summary>
    NotFound,

    /// <summary>The operation conflicts with the current state of the resource.</summary>
    Conflict,

    /// <summary>The caller is authenticated but not authorized for the operation.</summary>
    Forbidden,

    /// <summary>The caller is not authenticated.</summary>
    Unauthorized,
}
```

---

*End of Forge Implementation Plan v1.0. Total v1.0 scope: ~4,000 LoC including tests. Estimated time-to-first-release: 4–6 weeks of focused work.*
