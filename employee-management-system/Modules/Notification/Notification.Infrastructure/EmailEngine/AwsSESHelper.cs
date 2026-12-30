using Amazon.SimpleEmailV2;
using Amazon.SimpleEmailV2.Model;
using Notification.Contracts.Dtos;

namespace Notification.Infrastructure.EmailEngine;

public class AwsSESHelper(IAmazonSimpleEmailServiceV2 sesClient)
{
    private readonly IAmazonSimpleEmailServiceV2 _sesClient = sesClient;


    public async Task SendEmailAsync(IEmail email)
    {
        var response = await _sesClient.SendEmailAsync(new SendEmailRequest
        {
            FromEmailAddress = email.From,
            Destination = new Destination
            {
                ToAddresses = email.To
            },
            Content = new EmailContent
            {
                Simple = new Message
                {
                    Subject = new Content
                    {
                        Data = email.Subject
                    },
                    Body = new Body
                    {
                        Html = new Content
                        {
                            Data = email.Template
                        }
                    }
                }
            }
        });
        if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
             throw new Exception($"Failed to send email. Status code: {response.HttpStatusCode}");
    }
 
}