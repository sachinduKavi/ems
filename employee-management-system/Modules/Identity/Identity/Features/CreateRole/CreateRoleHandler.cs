using Identity.Contacts.Dtos;
using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Shared.Contacts.CQRS;

namespace Identity.Features.CreateRole;

public record CreateRoleCommand(UserRoleDto UserRole) : ICommand<CreateRoleResult>;
public record CreateRoleResult(bool Success);

public class CreateRoleHandler(RoleManager<AppRole> roleManager) : ICommandHandler<CreateRoleCommand, CreateRoleResult>
{
    public async Task<CreateRoleResult> Handle(CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var name = command.UserRole.Name.Trim();
        if (name.Length is 0 or > 256)
            throw new ArgumentException("Role name must be between 1 and 256 characters");

        if (await roleManager.RoleExistsAsync(name))
            throw new DuplicateWaitObjectException(null, "A role with that name already exists");

        var result = await roleManager.CreateAsync(new AppRole { Name = name });
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        return new CreateRoleResult(true);
    }
}