using Carter;
using Employee.Contracts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Employee.Features.CreateDesignation;

public record CreateDesignationRequest(DesignationDto Designation);
public record CreateDesignationResponse(ApiResponseDto Response);

public class CreateDesignationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("employee/designation/create", async (CreateDesignationRequest request, ISender sender) =>
        {
            var command = request.Adapt<CreateDesignationCommand>();
            var result = await sender.Send(command);
            var response = new CreateDesignationResponse(new ApiResponseDto(200, data: new { designationId = result.DesignationId, success = result.IsSuccess }, message: "Designation Created Successfully"));

            return Results.Ok(response);
        })
        .RequireAuthorization();
    }
}