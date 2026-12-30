using Carter;
using Employee.Contracts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Shared.Contacts.Dtos;

namespace Employee.Features.UpdateEmployee;

public record UpdateEmployeeRequest(EmployeeDto Employee);
public record UpdateEmployeeResponse(ApiResponseDto ApiResponseDto);

public class UpdateEmployeeEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("employee/update", async (UpdateEmployeeRequest request, ISender sender) =>
        {
            var command = request.Adapt<UpdateEmployeeCommand>();
            var result = await sender.Send(command);

            return result.IsSuccess
                ? new ApiResponseDto(
                    201,
                    message: "Successfully updated employee.",
                    data: null
                )
                : new ApiResponseDto(
                    500,
                    message: "Failed to update employee.",
                    data: null
                );
        })
        .RequireAuthorization();
    }
}