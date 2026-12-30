using Employee.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Serilog;
using Shared.Messaging.Events;

namespace Employee.EventHandlers;

public class EmployeeCreatedEventHandler(IBus bus, ILogger<EmployeeCreatedEventHandler> logger) : INotificationHandler<EmployeeCreatedEvent>
{
    public async Task Handle(EmployeeCreatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation("Domain Event EmployeeCreatedEventHandler", notification.GetType().Name);

        if (notification.EmployeeEntity.Email is not null)
        {
            logger.LogInformation("Sending email to {email}", notification.EmployeeEntity.Email);
            var integrationEvent = new SendEmailIntegrationEvent()
            {
                From = "sachindukavi38@gmail.com",
                To = [notification.EmployeeEntity.Email],
                Subject = "Welcome Onboard",
                Template = $"{notification.EmployeeEntity.FirstName} This is the welcome email for you."
            };
            await bus.Publish(integrationEvent, cancellationToken);
        } 
    }
}