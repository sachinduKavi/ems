using System.Security.Claims;
using Carter;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Identity.Features.RefreshUser;

public record RefreshUserRequest(int UserId);
public record RefreshUserResponse(bool IsSuccess, string Token);

public class RefreshUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("user/refresh", async (HttpContext context, ISender sender) =>
        {
            var userId = context.User.FindFirst("userId")?.Value
                ?? throw new Exception("Cannot find user id");
            var command = new RefreshUserCommand(int.Parse(userId));

            var result = await sender.Send(command);
            var response = result.Adapt<RefreshUserResponse>();
            
            return Results.Ok(response);
        });
    }
}