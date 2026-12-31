using Carter;
using Identity.Contacts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Identity.Features.CreateRole;

public record CreateRoleRequest(UserRoleDto UserRole)  : IRequest<CreateRoleResponse>;
public record CreateRoleResponse(ApiResponseDto ApiResponseDto);


public class CreateRoleEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("user/roles", async (CreateRoleRequest request, ISender sender) =>
        {
            var command = request.Adapt<CreateRoleCommand>();
            var result = await sender.Send(command);

            return new CreateRoleResponse(new ApiResponseDto(
                201,
                "Role Created Successfully",
                data: result.Success
                ));
        })
        .RequireAuthorization("AdminPolicy");
    }
}