namespace Notification.Contracts.Dtos;

public class Email : IEmail
{
    public required string Subject { get; set; }
    public required string Template { get; set; }
    public required string From { get; set; }
    public required List<string> To { get; set; } = new List<string>();
    public int Attempts { get; set; } = 0;
}