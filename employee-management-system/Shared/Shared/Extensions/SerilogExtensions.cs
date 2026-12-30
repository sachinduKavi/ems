using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Debugging;
using Serilog.Events;

namespace Shared.Extensions;

public static class SerilogExtensions
{
    public static IServiceCollection AddSerilog(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        // Sinks fail silently by default. This prints their errors, e.g. when Seq rejects events.
        SelfLog.Enable(Console.Error);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.WithProperty("Application", "EMS.Backend")
            .Enrich.WithProperty("Environment", environment.EnvironmentName)
            .Enrich.WithProperty("MachineName", Environment.MachineName)
            .CreateLogger();

        // dispose: true sends any buffered events when the application stops.
        services.AddSerilog(dispose: true);

        return services;
    }

    public static IApplicationBuilder UseSerilog(this IApplicationBuilder app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            options.GetLevel = GetRequestLevel;
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                var userId = httpContext.User.FindFirst("userId")?.Value;
                if (userId is not null) diagnosticContext.Set("UserId", userId);
            };
        });
        return app;
    }

    private static LogEventLevel GetRequestLevel(HttpContext context, double elapsedMs, Exception? exception)
    {
        if (exception is not null || context.Response.StatusCode >= 500) return LogEventLevel.Error;
        return context.Response.StatusCode >= 400 ? LogEventLevel.Warning : LogEventLevel.Information;
    }
}
