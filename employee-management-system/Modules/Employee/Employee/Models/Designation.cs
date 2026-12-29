using Shared.Data.DDD;

namespace Employee.Models;

public class Designation : Entity<Guid>
{
    public string Name { get; set; }
    public int Level { get; set; }
    
    // Navigation
    public ICollection<EmployeeEntity> Employees { get; set; }
}