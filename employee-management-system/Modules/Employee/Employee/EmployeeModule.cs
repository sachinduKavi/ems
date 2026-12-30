using Employee.Data;
using Employee.Repository.Employee;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Data.Interceptors;


namespace Employee;

public static class EmployeeModule
{
    public static IServiceCollection AddEmployeeModule(this IServiceCollection services, IConfiguration configuration) 
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.Decorate<IEmployeeRepository, CacheEmployeeRepositor>();

        services.AddScoped<DomainEventsInterceptor>();
        services.AddDbContext<EmployeeDbContext>((sp, opt) =>
        {
            opt.UseSqlServer(connectionString);
            opt.AddInterceptors(sp.GetRequiredService<DomainEventsInterceptor>());
        });


        return services;
    }


    public static IApplicationBuilder UseEmployeeModule(this IApplicationBuilder builder) 
    {
        return builder;
    }
}
