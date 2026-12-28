using Carter;
using Identity.Contacts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Identity.Features.LoginUser;

public record LoginUserRequest(LoginUserDto User);

public record LoginUserResponse(bool IsSuccess, string Token);

public class LoginUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("user/login", async (LoginUserRequest request, ISender sender, HttpContext context) =>
        {
            var command = request.Adapt<LoginUserCommand>();
            var result = await sender.Send(command);

            if (result.IsSuccess)
            {
                // Create cookie 
                var cookieOptions = new CookieOptions()
                {
                    HttpOnly = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(60),
                    IsEssential = true,
                    Secure = true
                };
                
                context.Response.Cookies.Append(
                    "identity-cookie",
                    result.Token!,
                    cookieOptions
                    );
                var response = result.Adapt<LoginUserResponse>();
                return Results.Ok(response);
            }
            
            context.Response.Cookies.Delete("identity-cookie");
            return Results.Unauthorized();
        });
    }
}