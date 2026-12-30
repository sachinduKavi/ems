using Mapster;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Notification.Contracts.Dtos;
using Notification.Features.SendEmail;
using Shared.Messaging.Events;

namespace Notification.EventHandlers;

public class SendEmailEventHandler(ISender sender, ILogger<SendEmailEventHandler> logger) : IConsumer<SendEmailIntegrationEvent>
{
    public async Task Consume(ConsumeContext<SendEmailIntegrationEvent> context)
    {
        logger.LogInformation("Received SendEmailIntegrationEvent");
        var email = context.Message.Adapt<Email>();
        
        await sender.Send(new SendEmailCommand([email]));
    }
}