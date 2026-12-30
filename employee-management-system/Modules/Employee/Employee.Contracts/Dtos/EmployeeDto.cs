namespace Employee.Contracts.Dtos;

public class EmployeeDto
{
    public Guid? Id { get;  set; }
    public int? PaginationKey { get; set; }
    public string Title { get;  set; } = null!;
    public string? Email { get; set; }
    public string FirstName { get;  set; } = null!;
    public string MiddleName { get;  set; }  = null!;
    public string LastName { get;  set; } = null!;
    public string Initials { get;  set; } = null!;
    public string Gender { get;  set; } = null!;
    public DateTime DateOfBirth { get;  set; } = default!;
    public string MaritialState { get;  set; } = null!;
    public string Nationality { get;  set; } = null!;
    public DateTime JoinDate { get;  set; } = default!;
    public DateTime ResignDate { get;  set; } = default!;
    public string ContactNumber { get;  set; } = null!;
    public decimal BasicSalary { get;  set; } = default!;
    public Guid? DesignationId  { get;  set; }
    public string? DesignationName { get;  set; }
}