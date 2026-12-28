using Identity.Contacts.Dtos;
using Identity.Models;
using Identity.Services.TokenService;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Contacts.CQRS;

namespace Identity.Features.LoginUser;

public record LoginUserCommand(LoginUserDto User) : ICommand<LoginUserResult>;
public record LoginUserResult(bool IsSuccess, string? Token);

internal class LoginUserHandler(SignInManager<AppUser> signInManager, ITokenService tokenService) : ICommandHandler<LoginUserCommand, LoginUserResult>
{
    public async Task<LoginUserResult> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        if (command.User.Email is null && command.User.UserName is null)
        {   
            return new LoginUserResult(false, null);
        }

        var user = await signInManager.UserManager
            .Users
            .Where(usr => usr.UserName == command.User.UserName || command.User.Email == usr.Email)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
        
        if (user is null)                   
            return new LoginUserResult(false, null);


        var signIn = await signInManager.CheckPasswordSignInAsync(user, command.User.Password, false);
        if (!signIn.Succeeded) return new LoginUserResult(signIn.Succeeded, null);
        
        var token = tokenService.CreateJwt(user);
        return new LoginUserResult(true,  token);
    }
}