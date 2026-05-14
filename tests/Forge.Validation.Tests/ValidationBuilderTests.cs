using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Forge.Validation.Tests;

public sealed class ValidationBuilderTests
{
    public sealed class SampleDto
    {
        public string? Name { get; set; }
    }

    public sealed class SampleValidator : AbstractValidator<SampleDto>
    {
        public SampleValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithErrorCode("REQUIRED");
        }
    }

    [Fact]
    public void AddForgeValidation_registers_validators_from_assembly()
    {
        var services = new ServiceCollection();

        services.AddForgeValidation(v => v.AddValidatorsFromAssemblyContaining<ValidationBuilderTests>());
        var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var validator = scope.ServiceProvider.GetRequiredService<IValidator<SampleDto>>();

        validator.Should().BeOfType<SampleValidator>();
    }

    [Fact]
    public void AddForgeValidation_chains_via_builder()
    {
        var services = new ServiceCollection();

        services.AddForgeValidation(v => v.AddValidatorsFromAssembly(typeof(ValidationBuilderTests).Assembly));
        var sp = services.BuildServiceProvider();

        sp.GetService<IValidator<SampleDto>>().Should().NotBeNull();
    }

    [Fact]
    public void AddForgeValidation_rejects_null_services()
    {
        IServiceCollection services = null!;
        FluentActions.Invoking(() => services.AddForgeValidation(_ => { })).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddForgeValidation_rejects_null_configure()
    {
        var services = new ServiceCollection();
        FluentActions.Invoking(() => services.AddForgeValidation(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Builder_rejects_null_services()
    {
        FluentActions.Invoking(() => new ValidationBuilder(null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddValidatorsFromAssembly_rejects_null_assembly()
    {
        var builder = new ValidationBuilder(new ServiceCollection());
        FluentActions.Invoking(() => builder.AddValidatorsFromAssembly(null!)).Should().Throw<ArgumentNullException>();
    }
}
