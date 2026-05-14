# Result pattern

`Result` and `Result<T>` model the outcome of an operation that can legitimately succeed *or* fail without exceptions. Use them whenever a failure is **expected** (a missing record, a business-rule rejection, a validation issue). Reserve exceptions for **unexpected** failures.

## Types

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
```

Implicit conversions let you write `return user;` or `return Error.NotFound(...);` from a method whose return type is `Result<UserDto>`.

## `Error`

`Error` is a sealed record with three fields and named factories that pre-classify the failure:

```csharp
public sealed record Error(string Code, string Message, ErrorType Type);

Error.NotFound("USER_NOT_FOUND", "User 42 not found");
Error.Validation("EMAIL_INVALID", "Email is not well-formed");
Error.Conflict("DUPLICATE_USERNAME", "Username already taken");
Error.Forbidden("INSUFFICIENT_SCOPE", "Token missing scope users:write");
Error.Unauthorized("MISSING_TOKEN", "No bearer token supplied");
Error.Failure("PAYMENT_DECLINED", "Card declined by issuer");
```

The classification (`ErrorType`) is used by the response envelope filter to pick the right HTTP status:

| `ErrorType`     | HTTP status |
|-----------------|-------------|
| `NotFound`      | 404         |
| `Validation`    | 422         |
| `Conflict`      | 409         |
| `Forbidden`     | 403         |
| `Unauthorized`  | 401         |
| `Failure` / other | 400        |

`Error.None` is the sentinel value used by successful results.

## Combinators

`ResultExtensions` provides `Map`, `Bind`, `Tap`, `Match`, and `MapError`, plus async variants:

```csharp
public Result<OrderSummary> CreateOrder(CreateOrderRequest req) =>
    LookupCustomer(req.CustomerId)
        .Bind(customer => ReserveInventory(req.Items)
            .Map(reservation => new OrderSummary(customer, reservation)))
        .Tap(summary => _audit.Log(summary))
        .MapError(err => err with { Message = $"Order failed: {err.Message}" });
```

Each combinator short-circuits on the first failure — the chain stops, and the error propagates.

## When *not* to use `Result`

- Programming bugs (`ArgumentNullException`, `InvalidOperationException`) — those are exceptions.
- Failures the caller cannot reasonably recover from at this layer — let them bubble.
- Functions that *cannot* fail by construction — just return `T`.
