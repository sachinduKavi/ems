using Carter;
using Identity.Contacts.Dtos;
using Identity.Models;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace Identity.Features.LoginUser;

public record LoginUserRequest(LoginUserDto User);
public record LoginUserResponse(bool IsSuccess, string Token);


public record LoginStatusRequest();

public record LoginStatusResponse(bool IsAuthenticated);

public record LogoutCommandResponse(bool IsSuccess);

public class LoginUserEndpoint(ILogger<LoginUserEndpoint> logger) : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("user/login", async (LoginUserRequest request, ISender sender, HttpContext context) =>
        {
            var command = request.Adapt<LoginUserCommand>();
            var result = await sender.Send(command);
            
            var cookieOptions = new CookieOptions()
            {
                HttpOnly = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(60),
                IsEssential = true,
                Secure = true
            };
            if (result.IsSuccess)
            {
                // Create cookie 
                context.Response.Cookies.Append(
                    "identity-cookie",
                    result.Token!,
                    cookieOptions
                    );
                var response = result.Adapt<LoginUserResponse>();
                return Results.Ok(response);
            }
            
            context.Response.Cookies.Delete("identity-cookie", cookieOptions);
            return Results.Unauthorized();
        });

        app.MapGet(pattern: "user/status", (HttpContext context) => Results.Ok(new LoginStatusResponse(context?.User?.Identity?.IsAuthenticated ?? false)));

        app.MapGet("user/logout", (HttpContext context) =>
        {
            // Removing the cookie from the the client
            context.Response.Cookies.Delete("identity-cookie");
            logger.LogInformation("User {UserId} logged out", context.User.FindFirst("userId")?.Value ?? "anonymous");
            return Results.Ok(new LogoutCommandResponse(true));
        });
    }
}