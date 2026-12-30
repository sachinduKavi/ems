using Notification.Contracts.Dtos;

namespace Notification.Infrastructure.EmailEngine;

public interface IEmailEngine
{
    Task SendEmails(List<IEmail> emails);
    int GetTotalEmailCount();
    void ResetEmailCounter();
}