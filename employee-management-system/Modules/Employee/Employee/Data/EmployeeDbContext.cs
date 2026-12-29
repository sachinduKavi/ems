using Employee.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee.Data;

public class EmployeeDbContext : DbContext
{
    public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
    {
    }

    public DbSet<Models.EmployeeEntity> Employees => Set<EmployeeEntity>();
    public DbSet<Designation> Designations => Set<Designation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("employee");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EmployeeDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
