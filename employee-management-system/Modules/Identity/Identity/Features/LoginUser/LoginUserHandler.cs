using Identity.Contacts.Dtos;
using Identity.Models;
using Identity.Services.TokenService;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;
using StackExchange.Redis;

namespace Identity.Features.LoginUser;

public record LoginUserCommand(LoginUserDto User) : ICommand<LoginUserResult>;
public record LoginUserResult(bool IsSuccess, string? Token);

internal class LoginUserHandler(SignInManager<AppUser> signInManager, ITokenService tokenService, ILogger<LoginUserHandler> logger, RoleManager<AppRole> roleManager) : ICommandHandler<LoginUserCommand, LoginUserResult>
{
    public async Task<LoginUserResult> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        if (command.User.Email is null && command.User.UserName is null)
        {   
            logger.LogWarning("Login failed: no username or email was provided");
            return new LoginUserResult(false, null);
        }

        var user = await signInManager.UserManager
            .Users
            .Include(u => u.Roles)
            .ThenInclude(ur => ur.Role)
            .Where(usr => (usr.UserName == command.User.UserName || command.User.Email == usr.Email) && usr.IsActive)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
        
        if (user is null)
        {
            logger.LogWarning("Login failed: user not found");
            return new LoginUserResult(false, null);
        }


        var signIn = await signInManager.CheckPasswordSignInAsync(user, command.User.Password, false);
        if (!signIn.Succeeded)
        {
            logger.LogWarning("Login failed for user {UserId}: {SignInResult}", user.Id, signIn.ToString());
            return new LoginUserResult(false, null);
        }
        
        var token = tokenService.CreateJwt(user, user.Roles.Select(rl => rl.Role.Name).ToList());
        logger.LogInformation("User {UserId} logged in", user.Id);
        return new LoginUserResult(true,  token);
    }
}