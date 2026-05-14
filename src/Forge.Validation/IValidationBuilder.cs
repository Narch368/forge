using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Forge.Validation;

/// <summary>
/// Fluent registration surface for FluentValidation validators within the Forge pipeline.
/// </summary>
public interface IValidationBuilder
{
    /// <summary>
    /// Gets the underlying <see cref="IServiceCollection"/>.
    /// </summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Scans the supplied assembly and registers every concrete <c>AbstractValidator&lt;T&gt;</c>
    /// it contains as a scoped <c>IValidator&lt;T&gt;</c>.
    /// </summary>
    /// <param name="assembly">The assembly to scan.</param>
    /// <returns>The same builder, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="assembly"/> is <see langword="null"/>.</exception>
    IValidationBuilder AddValidatorsFromAssembly(Assembly assembly);

    /// <summary>
    /// Scans the assembly containing <typeparamref name="T"/> and registers every concrete
    /// <c>AbstractValidator&lt;T&gt;</c> it contains.
    /// </summary>
    /// <typeparam name="T">A type located in the assembly to scan.</typeparam>
    /// <returns>The same builder, for chaining.</returns>
    IValidationBuilder AddValidatorsFromAssemblyContaining<T>();
}
