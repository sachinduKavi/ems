using Identity.Data;
using Identity.Data.Repository;
using Identity.Models;
using Identity.Services.TokenService;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identity;

public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddScoped<IIdentityRepository, IdentityRepository>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddDbContext<Context>(opt =>
        {
            opt.UseSqlServer(connectionString);
        });

        services.AddIdentity<AppUser, AppRole>(opt =>
        {
            opt.Password.RequiredLength = 6;
            opt.Password.RequireNonAlphanumeric = false;
            opt.Password.RequireUppercase = false;
            opt.Password.RequireLowercase = false;
            opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            opt.Lockout.MaxFailedAccessAttempts = 10;
            opt.Lockout.AllowedForNewUsers = true;
            opt.User.RequireUniqueEmail = true;
        })
            .AddEntityFrameworkStores<Context>()
            .AddDefaultTokenProviders();

        return services;
    }

    public static IApplicationBuilder UseIdentityModule(this IApplicationBuilder builder)
    {
        return builder;
    }
}
