using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Shared.Behaviors;

/// <summary>
/// Logs every command and query with its duration. Request contents are never logged because they can
/// hold passwords and personal data. Exceptions are logged once, by ErrorHandlingMiddleware.
/// </summary>
public class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        logger.LogDebug("Handling {RequestName}", requestName);

        var start = Stopwatch.GetTimestamp();
        var response = await next(cancellationToken);

        logger.LogInformation("Handled {RequestName} in {ElapsedMs:0.0} ms",
            requestName, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        return response;
    }
}
