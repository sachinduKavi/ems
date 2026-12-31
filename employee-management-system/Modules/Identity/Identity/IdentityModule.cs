using System.Text;
using Identity.Data;
using Identity.Data.Repository;
using Identity.Models;
using Identity.Services.TokenService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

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
        
        // JWT Authentication Configurations ....
        services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddCookie(opt =>
            {
                opt.Cookie.Name = "identity-cookie";
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!)),
                    ValidIssuer = "EMS",
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                opt.Events = new JwtBearerEvents()
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["identity-cookie"];
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("PublisherPolicy", policy => policy.RequireRole("Admin", "Manager", "HR Manager"))
            .AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));

        return services;
    }

    public static IApplicationBuilder UseIdentityModule(this IApplicationBuilder builder)
    {
        builder.UseAuthentication();
        builder.UseAuthorization();
        return builder;
    }
}
