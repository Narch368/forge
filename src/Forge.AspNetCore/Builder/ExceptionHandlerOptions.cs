namespace Forge.AspNetCore.Builder;

/// <summary>
/// Configures the global exception handler installed by
/// <see cref="IForgeBuilder.UseGlobalExceptionHandler(System.Action{ExceptionHandlerOptions}?)"/>.
/// </summary>
public sealed class ExceptionHandlerOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether the exception's stack trace is included in the
    /// <c>ProblemDetails</c> response when running in the <c>Development</c> environment.
    /// </summary>
    /// <value><see langword="true"/> to include the stack trace in <c>Development</c> only; <see langword="false"/> to never include it. Defaults to <see langword="false"/>.</value>
    /// <remarks>
    /// The stack trace is never emitted in non-<c>Development</c> environments regardless of this
    /// setting.
    /// </remarks>
    public bool IncludeStackTraceInDevelopment { get; set; }
}
