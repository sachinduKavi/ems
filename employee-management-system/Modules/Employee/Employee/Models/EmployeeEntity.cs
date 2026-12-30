using System.ComponentModel.DataAnnotations.Schema;
using Employee.Events;
using Microsoft.EntityFrameworkCore;
using Shared.Data.DDD;

namespace Employee.Models;

[Index(nameof(PaginationKey), IsUnique = true)]
public class EmployeeEntity : Aggregrate<Guid>
{
    public string Title { get; private set; } = null!;
    
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PaginationKey { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string MiddleName { get; private set; }  = null!;
    public string LastName { get; private set; } = null!;
    public string Initials { get; private set; } = null!;
    public string Gender { get; private set; } = null!;
    public DateTime DateOfBirth { get; private set; } = default!;
    public string MaritialState { get; private set; } = null!;
    public string Nationality { get; private set; } = null!;
    public DateTime JoinDate { get; private set; } = default!;
    public DateTime ResignDate { get; private set; } = default!;
    public string ContactNumber { get; private set; } = null!;
    public decimal BasicSalary { get; private set; } = default!;
    public Guid? DesignationId  { get; private set; }
    
    // Navigation 
    public Designation EmployeeDesignation { get; set; }


    public static EmployeeEntity Create(string Title,  string FirstName, string MiddleName,  string LastName,  string Initials, string Gender, DateTime DateOfBirth, string MaritialState,  string Nationality, DateTime JoinDate,  DateTime ResignDate, string ContactNumber,decimal BasicSalary)
    {
        EmployeeEntity employeeEntity = new()
        {
            Id = Guid.NewGuid(),
            Title =  Title,
            FirstName = FirstName,
            MiddleName =  MiddleName,
            LastName = LastName,
            Initials = Initials,
            Gender = Gender,
            DateOfBirth = DateOfBirth,
            MaritialState = MaritialState,
            Nationality = Nationality,
            JoinDate = JoinDate,
            ResignDate = ResignDate,
            ContactNumber = ContactNumber,
            BasicSalary = BasicSalary
        };
        
        employeeEntity.AddDomainEvent(new EmployeeCreatedEvent(employeeEntity));
        return employeeEntity;
    }

    public void Update(EmployeeEntity employeeEntity)
    {
        this.Title = employeeEntity.Title;
        this.FirstName = employeeEntity.FirstName;
        this.MiddleName = employeeEntity.MiddleName;
        this.LastName = employeeEntity.LastName;
        this.Initials = employeeEntity.Initials;
        this.Gender = employeeEntity.Gender;
        this.DateOfBirth = employeeEntity.DateOfBirth;
        this.MaritialState = employeeEntity.MaritialState;
        this.Nationality = employeeEntity.Nationality;
        this.JoinDate = employeeEntity.JoinDate;
        this.ResignDate = employeeEntity.ResignDate;
        this.ContactNumber = employeeEntity.ContactNumber;
        this.BasicSalary = employeeEntity.BasicSalary;
        this.DesignationId = employeeEntity.DesignationId;
    }
    
}