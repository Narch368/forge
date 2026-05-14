using Microsoft.Extensions.Logging;

namespace Forge.AspNetCore.Builder;

/// <summary>
/// Configures the request-logging middleware installed by
/// <see cref="IForgeBuilder.UseRequestLogging(System.Action{RequestLoggingOptions}?)"/>.
/// </summary>
/// <remarks>
/// <para>
/// Each request emits two log entries — a "request started" event before the next middleware runs,
/// and a "request finished" event after it returns. Both carry the correlation id, HTTP method,
/// path, status, and duration.
/// </para>
/// <para>
/// Headers listed in <see cref="RedactHeaders"/> are replaced with the literal string
/// <c>[redacted]</c> before being logged; values of JSON fields listed in
/// <see cref="RedactJsonFields"/> are replaced with <c>[redacted]</c> in any logged request or
/// response body.
/// </para>
/// </remarks>
public sealed class RequestLoggingOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether the request body is captured and logged.
    /// </summary>
    /// <value><see langword="true"/> to include the request body in logs (subject to <see cref="MaxBodySizeBytes"/>); otherwise, <see langword="false"/>. Defaults to <see langword="false"/>.</value>
    public bool IncludeRequestBody { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the response body is captured and logged.
    /// </summary>
    /// <value><see langword="true"/> to include the response body in logs (subject to <see cref="MaxBodySizeBytes"/>); otherwise, <see langword="false"/>. Defaults to <see langword="false"/>.</value>
    public bool IncludeResponseBody { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of bytes of a body that may be captured for logging.
    /// </summary>
    /// <value>The maximum number of bytes per body. Defaults to <c>4096</c>.</value>
    public int MaxBodySizeBytes { get; set; } = 4096;

    /// <summary>
    /// Gets or sets the list of HTTP header names whose values are redacted before logging.
    /// </summary>
    /// <value>A read-only list of header names. Defaults to <c>Authorization</c>, <c>Cookie</c>, and <c>X-Api-Key</c>.</value>
    public IReadOnlyList<string> RedactHeaders { get; set; } = ["Authorization", "Cookie", "X-Api-Key"];

    /// <summary>
    /// Gets or sets the list of JSON field names whose values are redacted before logging.
    /// </summary>
    /// <value>A read-only list of field names. Defaults to <c>password</c>, <c>token</c>, and <c>secret</c>.</value>
    public IReadOnlyList<string> RedactJsonFields { get; set; } = ["password", "token", "secret"];

    /// <summary>
    /// Gets or sets the minimum log level for request-lifecycle entries.
    /// </summary>
    /// <value>The minimum log level. Defaults to <see cref="LogLevel.Information"/>.</value>
    public LogLevel MinimumLevel { get; set; } = LogLevel.Information;
}
