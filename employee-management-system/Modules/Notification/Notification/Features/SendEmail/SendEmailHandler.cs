using Notification.Contracts.Dtos;
using Notification.Infrastructure.EmailEngine;
using Shared.Contacts.CQRS;
using Shared.Messaging.Events;

namespace Notification.Features.SendEmail;

public record SendEmailCommand(List<IEmail> emails) : ICommand<SendEmailResult>;
public record SendEmailResult(bool IsSuccess);

internal class SendEmailHandler(IEmailEngine emailEngine) : ICommandHandler<SendEmailCommand, SendEmailResult>
{
    public async Task<SendEmailResult> Handle(SendEmailCommand command, CancellationToken cancellationToken)
    {
        await emailEngine.SendEmails(command.emails);
        return new SendEmailResult(true);
    }
}