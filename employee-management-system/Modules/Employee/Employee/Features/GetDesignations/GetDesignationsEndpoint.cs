using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Employee.Features.GetDesignations;

public record GetDesignationsResponse(ApiResponseDto Response);

public class GetDesignationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("employee/designation", async (ISender sender) =>
        {
            var result = await sender.Send(new GetDesignationsQuery());
            var response = new ApiResponseDto(200, message: "Designations successfully retrieved", data: result);
            return Results.Ok(new GetDesignationsResponse(response));
        })
        .RequireAuthorization();
    }
}
