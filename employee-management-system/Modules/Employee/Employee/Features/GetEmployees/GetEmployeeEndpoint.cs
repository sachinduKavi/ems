using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;
using Shared.Contacts.Pagination;

namespace Employee.Features.GetEmployees;

public record GetEmployeeRequest();
public record GetEmployeeResponse(ApiResponseDto Response);

public class GetEmployeeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("employee", async ([AsParameters] PaginationRequest pagination, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeQuery(pagination));
            
            var response = new ApiResponseDto(200, message: "Employee successfully retrieved", data: result);
            return Results.Ok(new GetEmployeeResponse(response));
        })
        .RequireAuthorization();
    }
}