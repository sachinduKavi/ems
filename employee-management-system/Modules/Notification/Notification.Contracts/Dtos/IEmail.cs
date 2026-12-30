namespace Notification.Contracts.Dtos;

public interface IEmail
{
    string Subject { get; }
    string Template { get; }
    string From { get; }
    List<string> To { get; }
    int Attempts { get; set; }
}