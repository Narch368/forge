using FluentAssertions;
using Forge.Responses;
using Xunit;

namespace Forge.Tests.Responses;

public sealed class ApiMetaTests
{
    [Fact]
    public void Defaults_are_empty_correlation_id_and_current_timestamp()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-1);

        var meta = new ApiMeta();

        var after = DateTimeOffset.UtcNow.AddSeconds(1);
        meta.CorrelationId.Should().BeEmpty();
        meta.Timestamp.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        meta.Version.Should().BeNull();
    }

    [Fact]
    public void Init_properties_round_trip()
    {
        var when = DateTimeOffset.UtcNow;

        var meta = new ApiMeta { CorrelationId = "cid", Timestamp = when, Version = "v1" };

        meta.CorrelationId.Should().Be("cid");
        meta.Timestamp.Should().Be(when);
        meta.Version.Should().Be("v1");
    }
}
