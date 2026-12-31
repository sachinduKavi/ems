using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Identity.Features.UserActivation;

public record UserActivationRequest(int UserId, bool Active);
public record UserActivationResponse(ApiResponseDto ApiResponseDto);

public class UserActivationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("user/activation", async (UserActivationRequest request, ISender sender, HttpContext context) =>
        {
            var currentUserId = int.Parse(context.User.FindFirst("userId")!.Value);
            var result = await sender.Send(new UserActivationCommand(request.UserId, request.Active, currentUserId));

            return Results.Ok(new UserActivationResponse(new ApiResponseDto(
                200,
                request.Active ? "User activated" : "User deactivated",
                data: result
            )));
        })
        .RequireAuthorization("AdminPolicy");
    }
}
