using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Serilog;
using Shared.Contacts.Dtos;

namespace Identity.Features.GetAllUsers;

public record GetAllUsersRequest();
public record GetAllUsersResponse(ApiResponseDto ApiResponseDto);

public class GetAllUsersEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("users", async (ISender sender) =>
        {
            var result = await sender.Send(new GetAllUsersQuery());
            return Results.Ok(new ApiResponseDto(200, message: "Success", data: result.Users));
        })
        .RequireAuthorization();
    }
}