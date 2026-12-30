using FluentValidation;
using Identity.Contacts.Dtos;
using Identity.Data.Repository;
using Identity.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;

namespace Identity.Features.RegisterUser;

public record CreateUserCommand(UserDto User) : ICommand<CreateUserResult>;

public record CreateUserResult(int UserId);


internal class RegisterUserHandler(UserManager<AppUser> userManager, ILogger<RegisterUserHandler> logger) : ICommandHandler<CreateUserCommand, CreateUserResult>
{
    public async Task<CreateUserResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Check whether the username or email already assigned with another account
        if (await CheckUsernameEmailAlreadyExist(request.User.UserName, request.User.Email)) 
            throw new ValidationException("User with that email address already exist");
        
        // Create the new user 
        var user = request.User.Adapt<AppUser>();

        var result = await userManager.CreateAsync(user, request.User.Password);
        if (!result.Succeeded)
        {
            logger.LogWarning("User registration failed: {ErrorCodes}", result.Errors.Select(e => e.Code).ToArray());
            throw new Exception("An error occured while creating the user");
        }

        logger.LogInformation("User {UserId} registered", user.Id);
        return new CreateUserResult(user.Id);
    }

    private async Task<bool> CheckUsernameEmailAlreadyExist(string username, string email)
    {
        return await userManager.Users.AnyAsync(x => x.Email == email || x.UserName == username);
    }
}