using Carter;
using Identity.Contacts.Dtos;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Identity.Features.GetRoles;

public record GetRolesRequest();
public record GetRolesResponse(ApiResponseDto ApiResponseDto);

public class GetRolesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("user/roles", async (ISender sender) =>
        {
            var result = await sender.Send(new GetRolesQuery());
            return new GetRolesResponse(new ApiResponseDto(
                200,
                "Fetched successfully",
                data: result.Roles
            ));
        })
        .RequireAuthorization();
    }
}