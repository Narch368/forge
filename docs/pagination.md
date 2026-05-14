# Pagination

`PageRequest` and `PagedResult<T>` provide a consistent paging contract that's safe to bind from query strings and serialize to clients.

## `PageRequest`

```csharp
public sealed record PageRequest
{
    public const int DefaultSize = 20;
    public const int MaxSize = 200;
    public const int MinSize = 1;

    public int Page { get; init; } = 1;     // 1-based
    public int Size { get; init; } = 20;
    public string? Sort { get; init; }      // consumer-defined, e.g. "name,-createdAt"

    public int Skip { get; }                // computed; clamped Page → 1 if < 1
    public int Take { get; }                // computed; clamped Size into [MinSize, MaxSize]
}
```

`Take` always clamps `Size` into `[1, 200]`. A caller can't ask for 10 000 records by mistake or maliciously; they'll get 200.

## Binding from a query string

In a minimal API endpoint, bind with `[AsParameters]`:

```csharp
app.MapGet("/users", ([AsParameters] PageRequest request) =>
{
    var page = _repository.GetAll().ToPagedResult(request);
    return Result<PagedResult<UserDto>>.Success(page);
})
    .WithApiResponseEnvelope()
    .ProducesApiResponse<PagedResult<UserDto>>();
```

`GET /users?page=2&size=10&sort=-createdAt` produces:

```json
{
  "success": true,
  "data": {
    "items": [ /* ... 10 users ... */ ],
    "page": 2,
    "size": 10,
    "totalCount": 137,
    "totalPages": 14,
    "hasNext": true,
    "hasPrev": true
  },
  "errors": [],
  "meta": { /* ... */ }
}
```

## Building results

For in-memory collections:

```csharp
PagedResult<UserDto> page = users.ToPagedResult(request);
```

For an EF Core `IQueryable<T>`, the `Forge.EntityFrameworkCore` package (v1.1) will provide an async `ToPagedResultAsync` extension. Until then, materialise the slice yourself:

```csharp
int total = await _db.Users.CountAsync(ct);
var items = await _db.Users
    .OrderBy(u => u.Id)
    .Skip(request.Skip)
    .Take(request.Take)
    .Select(u => MapDto(u))
    .ToListAsync(ct);

var page = new PagedResult<UserDto>
{
    Items = items,
    Page = request.Page,
    Size = request.Take,
    TotalCount = total,
};
```

## Empty results

For an empty result that still echoes the originating request:

```csharp
return PagedResult<UserDto>.Empty(request);
```

This sets `TotalCount = 0` and keeps `Page` / `Size` consistent with what the caller asked for.
