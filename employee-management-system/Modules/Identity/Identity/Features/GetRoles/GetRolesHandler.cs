using Identity.Contacts.Dtos;
using Identity.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Contacts.CQRS;

namespace Identity.Features.GetRoles;

public record GetRolesQuery() : IQuery<GetRolesResult>;
public record GetRolesResult(ICollection<UserRoleDto> Roles);

public class GetRolesHandler(RoleManager<AppRole> roleManager): IQueryHandler<GetRolesQuery, GetRolesResult>
{
    public async Task<GetRolesResult> Handle(GetRolesQuery query, CancellationToken cancellationToken)
    {
        // Fetch all the roles from the identity framework
        var roles = await roleManager.Roles.ToListAsync(cancellationToken);
        return new GetRolesResult(roles.Adapt<ICollection<UserRoleDto>>());
    }
}