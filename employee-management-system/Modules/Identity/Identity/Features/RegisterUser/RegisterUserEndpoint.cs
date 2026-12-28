using Carter;
using Identity.Contacts.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Identity.Features.RegisterUser;

public record RegisterUserRequest(UserDto User);

public record RegisterUserResponse(int UserId, bool Success = true);

public class RegisterUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/user/register", async (RegisterUserRequest request, ISender sender) =>
        {
            var command = new CreateUserCommand(request.User);
            
            var result = await sender.Send(command);

            var response = result.Adapt<RegisterUserResponse>();
            return response;
        });
    }
}