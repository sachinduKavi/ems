using Carter;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Identity.Features.AssignRole;

public record AssignRoleRequest(int UserId, ICollection<int> RoleIds) : IRequest<AssignRoleResponse>;
public record AssignRoleResponse(ApiResponseDto ApiResponseDto);

public class AssignRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("user/roles/assign", async (ISender sender, AssignRoleRequest request) =>
        {
            var command = request.Adapt<AssignRoleCommand>();
            var result = await sender.Send(command);

            return Results.Ok(new AssignRoleResponse(new ApiResponseDto(
                200,
                "Roles Assigned",
                data: result
            )));
        })
        .RequireAuthorization("AdminPolicy");
    }
}