using Carter;
using Employee.Contracts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Employee.Features.CreateEmployee;

public record CreateEmployeeRequest(EmployeeDto Employee);
public record CreateEmployeeResponse(ApiResponseDto Response);

public class CreateEmployeeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("employee/create", async (CreateEmployeeRequest request, ISender sender) =>
        {
            var command = request.Adapt<CreateEmployeeCommand>();
            var result = await sender.Send(command);

            var response = new ApiResponseDto(statusCode: 201, message: "Employee created successfully", data: new
            {
                employeeId = result.employeeId,
                success = result.IsSuccess
            });
            return Results.Created("employee/create", response);
        })
        .RequireAuthorization();
    }
}