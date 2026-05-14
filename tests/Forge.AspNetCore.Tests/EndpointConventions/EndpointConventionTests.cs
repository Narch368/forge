using FluentAssertions;
using Forge.AspNetCore.EndpointConventions;
using Microsoft.AspNetCore.Builder;
using Xunit;

namespace Forge.AspNetCore.Tests.EndpointConventions;

public sealed class EndpointConventionTests
{
    [Fact]
    public void WithApiResponseEnvelope_rejects_null_builder()
    {
        RouteHandlerBuilder builder = null!;
        FluentActions.Invoking(() => builder.WithApiResponseEnvelope()).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ProducesApiResponse_rejects_null_builder()
    {
        RouteHandlerBuilder builder = null!;
        FluentActions.Invoking(() => builder.ProducesApiResponse<string>()).Should().Throw<ArgumentNullException>();
    }
}
