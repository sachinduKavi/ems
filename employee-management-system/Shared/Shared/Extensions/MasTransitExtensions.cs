using System.Reflection;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Extensions;

public static class MasTransitExtensions
{
    public static IServiceCollection AddMasTransitWithAssemblies(this IServiceCollection services,
        params Assembly[] assemblies)
    {
        services.AddMassTransit(cfg =>
        {
            cfg.SetKebabCaseEndpointNameFormatter();
            cfg.SetInMemorySagaRepositoryProvider();
            
            cfg.AddConsumers(assemblies);
            cfg.AddSagaStateMachines(assemblies);
            cfg.AddSagas(assemblies);
            cfg.AddActivities(assemblies);
            
            cfg.UsingRabbitMq((context, rabbit) =>
            {
                rabbit.Host("localhost", "/", h =>
                {
                    h.Username("user");
                    h.Password("user");
                });
                rabbit.ConfigureEndpoints(context);
            });
        });
        return services;
    }
}