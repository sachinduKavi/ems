using Identity.Models;
using Identity.Services.TokenService;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Contacts.CQRS;

namespace Identity.Features.RefreshUser;

public record RefreshUserCommand(int UserId) : ICommand<RefreshUserResult>;
public record RefreshUserResult(bool IsSuccess, string? Token);

internal class RefreshUserHandler(UserManager<AppUser> userManager, ITokenService tokenService) : ICommandHandler<RefreshUserCommand, RefreshUserResult> 
{
    public async Task<RefreshUserResult> Handle(RefreshUserCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.Users
            .Where(x => x.Id == command.UserId)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);
        if (user is null) 
            throw new UnauthorizedAccessException("Unauthorized: User not found");

        var jwtToken = tokenService.CreateJwt(user);

        return new RefreshUserResult(true, jwtToken);
    }
}