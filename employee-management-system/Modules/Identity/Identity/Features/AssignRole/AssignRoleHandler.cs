using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Contacts.CQRS;

namespace Identity.Features.AssignRole;

public record AssignRoleCommand(int UserId, ICollection<int> RoleIds) : ICommand<AssignRoleResult>;
public record AssignRoleResult(bool IsSuccess);


public class AssignRoleHandler(UserManager<AppUser> userManager, RoleManager<AppRole> roleManger) : ICommandHandler<AssignRoleCommand, AssignRoleResult>
{
    public async Task<AssignRoleResult> Handle(AssignRoleCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString()) ?? throw new KeyNotFoundException("User not found");
        var roles = await roleManger.Roles
            .Where(
                rl => command.RoleIds.Contains(rl.Id)
            )
            .Select(rl => rl.Name!)
            .ToListAsync(cancellationToken);

        if (roles.Count == 0 || roles.Count != command.RoleIds.Distinct().Count())
            throw new ArgumentException("Choose one or more existing roles");

        // Identity rejects the whole request if the user already has one of the roles.
        var currentRoles = await userManager.GetRolesAsync(user);
        var result = await userManager.AddToRolesAsync(user, roles.Except(currentRoles));
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        return new AssignRoleResult(true);
    }
}