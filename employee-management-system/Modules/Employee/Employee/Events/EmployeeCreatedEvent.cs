using Employee.Models;
using Shared.Data.DDD;

namespace Employee.Events;

public record EmployeeCreatedEvent(EmployeeEntity EmployeeEntity) : IDomainEvent;