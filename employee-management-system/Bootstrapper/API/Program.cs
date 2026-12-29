using Carter;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

var employeeAssemblies = typeof(EmployeeModule).Assembly;
var identityAssembly = typeof(IdentityModule).Assembly;

builder.Services
    .AddEmployeeModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration);

builder.Services.AddCarterWithAssemblies(
    employeeAssemblies,
    identityAssembly
    );

builder.Services.AddMediatRWithAssemblies(
    employeeAssemblies,
    identityAssembly
    );

builder.Services.AddGeneralExtensions(builder.Configuration);

builder.Services.AddCors();

var app = builder.Build();

app.MapCarter();

app.UseCors(opt =>
{
    opt
        .WithOrigins(["http://localhost:4200"])
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
});
app.UseGeneralExtensions();
app
    .UseEmployeeModule()
    .UseIdentityModule();

app.Run();
