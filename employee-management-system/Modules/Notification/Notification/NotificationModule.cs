using Amazon.SimpleEmailV2;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.Hubs;
using Notification.Infrastructure.EmailEngine;

namespace Notification;

public static class NotificationModule
{
    public static IServiceCollection AddNotificationModule(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDefaultAWSOptions(configuration.GetAWSOptions());
        services.AddAWSService<IAmazonSimpleEmailServiceV2>();
        services.AddSingleton<IEmailEngine, EmailEngine>();
        services.AddSingleton<AwsSESHelper>();
        services.AddSignalR();
        return services;
    }

    public static IEndpointRouteBuilder UseNotificationModule(this IEndpointRouteBuilder app)
    {
        app.MapHub<MessageNotificationHub>("hub/notifications").RequireAuthorization();
        return app;
    }
}