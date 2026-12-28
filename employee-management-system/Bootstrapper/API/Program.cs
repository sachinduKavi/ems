using Identity.Data;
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

var app = builder.Build();

app
    .UseEmployeeModule()
    .UseIdentityModule();

app.Run();
