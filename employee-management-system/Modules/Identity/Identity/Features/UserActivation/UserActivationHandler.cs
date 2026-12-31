using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;

namespace Identity.Features.UserActivation;

public record UserActivationCommand(int UserId, bool Active, int CurrentUserId) : ICommand<UserActivationResult>;
public record UserActivationResult(bool IsSuccess);

public class UserActivationHandler(UserManager<AppUser> userManager, ILogger<UserActivationHandler> logger) : ICommandHandler<UserActivationCommand, UserActivationResult>
{
    public async Task<UserActivationResult> Handle(UserActivationCommand command, CancellationToken cancellationToken)
    {
        if (!command.Active && command.UserId == command.CurrentUserId)
            throw new ArgumentException("You cannot deactivate your own account");

        var user = await userManager.FindByIdAsync(command.UserId.ToString())
            ?? throw new KeyNotFoundException("User not found");

        user.IsActive = command.Active;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        logger.LogInformation("User {UserId} active status set to {IsActive} by user {CurrentUserId}",
            command.UserId, command.Active, command.CurrentUserId);
        return new UserActivationResult(true);
    }
}
