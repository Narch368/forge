using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.Validation;

/// <summary>
/// Default <see cref="IValidationBuilder"/> implementation that scans assemblies for
/// <see cref="AbstractValidator{T}"/> subclasses and registers them with the DI container.
/// </summary>
internal sealed class ValidationBuilder : IValidationBuilder
{
    public ValidationBuilder(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        Services = services;
    }

    public IServiceCollection Services { get; }

    public IValidationBuilder AddValidatorsFromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        Services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Scoped, includeInternalTypes: true);
        return this;
    }

    public IValidationBuilder AddValidatorsFromAssemblyContaining<T>()
    {
        return AddValidatorsFromAssembly(typeof(T).Assembly);
    }
}
