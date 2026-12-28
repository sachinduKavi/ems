using Identity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Identity.Data;

public class Context : IdentityDbContext<AppUser, AppRole, int, IdentityUserClaim<int>, 
    AppUserRoleBridge, IdentityUserLogin<int>, IdentityRoleClaim<int>, IdentityUserToken<int>>
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("identity");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>().HasMany(ur => ur.Roles).WithOne(ur => ur.User).HasForeignKey(ur => ur.UserId).IsRequired();
        modelBuilder.Entity<AppRole>().HasMany(rl => rl.Users).WithOne(rl => rl.Role).HasForeignKey(rl => rl.RoleId).IsRequired();
    }
}
