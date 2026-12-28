using Identity.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<Context>(opt =>
        {
            opt.UseSqlServer(connectionString);
        });

        return services;
    }

    public static IApplicationBuilder UseIdentityModule(this IApplicationBuilder builder)
    {
        return builder;
    }
}
