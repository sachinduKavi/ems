using Employee.Data;
using Employee.Repository.Employee;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Employee;

public static class EmployeeModule
{
    public static IServiceCollection AddEmployeeModule(this IServiceCollection services, IConfiguration configuration) 
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.Decorate<IEmployeeRepository, CacheEmployeeRepositor>();

        services.AddDbContext<EmployeeDbContext>(opt =>
        {
            opt.UseSqlServer(connectionString);
        });


        return services;
    }


    public static IApplicationBuilder UseEmployeeModule(this IApplicationBuilder builder) 
    {
        return builder;
    }
}
