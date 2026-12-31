using Identity.Contacts.Dtos;
using Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;

namespace Identity.Features.GetAllUsers;

public record GetAllUsersQuery : IQuery<GetAllUsersResult>;
public record GetAllUsersResult(ICollection<UserSummaryDto> Users);

public class GetAllUsersHandler(UserManager<AppUser> userManager, ILogger<GetAllUsersHandler> logger) : IQueryHandler<GetAllUsersQuery, GetAllUsersResult>
{
    public async Task<GetAllUsersResult> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        // Get the user data from the identity framework directly
        logger.LogInformation($"GetAllUsersHandler: Retrieving all users");
        var users = await userManager.Users
            .OrderBy(u => u.UserName)
            .Select(u => new UserSummaryDto
            {
                Id = u.Id,
                UserName = u.UserName!,
                Email = u.Email!,
                PhoneNumber = u.PhoneNumber,
                IsActive = u.IsActive,
                Roles = u.Roles
                    .OrderBy(ur => ur.Role.Name)
                    .Select(ur => new UserRoleDto { Id = ur.RoleId, Name = ur.Role.Name! })
                    .ToList()
            })
            .ToListAsync(cancellationToken);
        return new GetAllUsersResult(users);
    }
}