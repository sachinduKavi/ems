using Carter;
using Shared.Extensions;
using DotNetEnv;
using Notification;

Env.TraversePath().Load();
var builder = WebApplication.CreateBuilder(args);

var employeeAssemblies = typeof(EmployeeModule).Assembly;
var identityAssembly = typeof(IdentityModule).Assembly;
var notificationAssemblies = typeof(NotificationModule).Assembly;

builder.Services
    .AddEmployeeModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration)
    .AddNotificationModule(builder.Configuration);

builder.Services.AddCarterWithAssemblies(
    employeeAssemblies,
    identityAssembly,
    notificationAssemblies
    );

builder.Services.AddMediatRWithAssemblies(
    employeeAssemblies,
    identityAssembly,
    notificationAssemblies
    );

builder.Services.AddMasTransitWithAssemblies(
    employeeAssemblies,
    identityAssembly,
    notificationAssemblies
    );

builder.Services
    .AddRedis(builder.Configuration)
    .AddSerilog(builder.Configuration, builder.Environment)
    .AddGeneralExtensions(builder.Configuration);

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

app
    .UseSerilog()
    .UseGeneralExtensions()
    .UseEmployeeModule()
    .UseIdentityModule();
    
app
    .UseNotificationModule();

app.Run();
