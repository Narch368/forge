using Forge.AspNetCore.EndpointConventions;
using Forge.AspNetCore.HealthChecks;
using Forge.AspNetCore.ProblemDetails.KnownExceptions;
using Forge.AspNetCore.Registration;
using Forge.Pagination;
using Forge.Results;
using Forge.Sample.Api.Models;
using Forge.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddForge(opt => opt
    .UseStandardResponseEnvelope(o => o.Version = "v1")
    .UseGlobalExceptionHandler()
    .UseCorrelationId()
    .UseRequestLogging()
    .UseProblemDetails());

builder.Services.AddForgeValidation(v =>
    v.AddValidatorsFromAssemblyContaining<Program>());

var app = builder.Build();
app.UseForge();
app.MapForgeHealthChecks();

var users = app.MapGroup("/users");

users.MapGet("/{id:int}", (int id) =>
        id == 42
            ? Result<UserDto>.Success(new UserDto(42, "Ada Lovelace", "ada@example.com"))
            : Result<UserDto>.Failure(Error.NotFound("USER_NOT_FOUND", $"User {id} not found")))
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>();

users.MapPost("/", (CreateUserRequest req) =>
        Result<UserDto>.Success(new UserDto(123, req.Name, req.Email)))
    .WithForgeValidation()
    .WithApiResponseEnvelope()
    .ProducesApiResponse<UserDto>(StatusCodes.Status200OK);

users.MapGet("/", ([AsParameters] PageRequest request) =>
{
    UserDto[] source =
    [
        new(1, "Alice", "alice@example.com"),
        new(2, "Bob", "bob@example.com"),
        new(3, "Carol", "carol@example.com"),
        new(4, "Dan", "dan@example.com"),
        new(5, "Eve", "eve@example.com"),
    ];
    return Result<PagedResult<UserDto>>.Success(source.ToPagedResult(request));
})
    .WithApiResponseEnvelope()
    .ProducesApiResponse<PagedResult<UserDto>>();

app.MapGet("/explode/{id:int}", UserDto (int id)
        => throw new NotFoundException($"User {id} not found"))
    .WithApiResponseEnvelope();

app.Run();

public partial class Program
{
}
