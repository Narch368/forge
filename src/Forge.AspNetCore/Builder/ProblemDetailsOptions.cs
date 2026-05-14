namespace Forge.AspNetCore.Builder;

/// <summary>
/// Configures the ProblemDetails handler installed by
/// <see cref="IForgeBuilder.UseProblemDetails(System.Action{ProblemDetailsOptions}?)"/>.
/// </summary>
public sealed class ProblemDetailsOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether the exception type and message are surfaced in the
    /// <c>detail</c> field of the response when running in the <c>Development</c> environment.
    /// </summary>
    /// <value><see langword="true"/> to include details in <c>Development</c>; <see langword="false"/> to always emit a generic message. Defaults to <see langword="true"/>.</value>
    public bool IncludeDetailInDevelopment { get; set; } = true;
}
