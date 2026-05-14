using System.ComponentModel.DataAnnotations;
using FluentAssertions;
using Forge.AspNetCore.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Forge.AspNetCore.Tests.Options;

public sealed class ValidatedOptionsExtensionsTests
{
    private static IConfigurationSection BuildSection(Dictionary<string, string?> values)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        return config.GetSection("Sample");
    }

    [Fact]
    public void AddValidatedOptions_binds_section_to_options()
    {
        var services = new ServiceCollection();
        var section = BuildSection(new()
        {
            ["Sample:Name"] = "Hello",
            ["Sample:Count"] = "42",
        });

        services.AddValidatedOptions<SampleOptions>(section);
        var sp = services.BuildServiceProvider();
        var resolved = sp.GetRequiredService<IOptions<SampleOptions>>().Value;

        resolved.Name.Should().Be("Hello");
        resolved.Count.Should().Be(42);
    }

    [Fact]
    public void AddValidatedOptions_fails_validation_on_invalid_values()
    {
        var services = new ServiceCollection();
        var section = BuildSection(new()
        {
            ["Sample:Name"] = null,
            ["Sample:Count"] = "999",
        });

        services.AddValidatedOptions<SampleOptions>(section);
        var sp = services.BuildServiceProvider();

        FluentActions.Invoking(() => sp.GetRequiredService<IOptions<SampleOptions>>().Value)
            .Should().Throw<OptionsValidationException>();
    }

    [Fact]
    public void AddValidatedOptions_rejects_null_services()
    {
        IServiceCollection services = null!;
        FluentActions.Invoking(() => services.AddValidatedOptions<SampleOptions>(BuildSection(new())))
            .Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AddValidatedOptions_rejects_null_section()
    {
        var services = new ServiceCollection();
        FluentActions.Invoking(() => services.AddValidatedOptions<SampleOptions>(null!))
            .Should().Throw<ArgumentNullException>();
    }

    public sealed class SampleOptions
    {
        [Required]
        public string? Name { get; set; }

        [Range(1, 100)]
        public int Count { get; set; }
    }
}
