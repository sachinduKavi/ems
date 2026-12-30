using System.Threading.Channels;
using Notification.Contracts.Dtos;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Notification.Infrastructure.EmailEngine;

public class EmailEngine(ILogger<EmailEngine> logger, AwsSESHelper awsSESHelper): IEmailEngine
{
    private readonly Channel<IEmail> emailChannel = Channel.CreateUnbounded<IEmail>();
    private readonly Channel<IEmail> deadEmailChannel = Channel.CreateUnbounded<IEmail>();
    private readonly int rateLimit = 5;
    private int emailCounter = 0;
    private readonly int maxRetries = 2;
    private int __started = 0;

    
    public async Task SendEmails(List<IEmail> emails)
    {
        foreach (var email in emails)
        {
            await emailChannel.Writer.WriteAsync(email);
        }
        // Thread safety to ensure StartEmailProcessing and StartDeadEmailProcessing are called only once
        if(Interlocked.CompareExchange(ref __started, 1, 0) == 0)
        {
            _ = StartEmailProcessing(); 
            _ = StartDeadEmailProcessing();
        }
    }


    private async Task StartEmailProcessing()
    {
        await foreach (IEmail email in emailChannel.Reader.ReadAllAsync())
        {
            emailCounter++;
            if (emailCounter % rateLimit == 0) await Task.Delay(1000); // Delay for 1 second after every 5 emails to respect rate limit
            try
            {
                await awsSESHelper.SendEmailAsync(email);
                logger.LogInformation($"Email sent to {string.Join(", ", email.To)}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"Failed to send email to {string.Join(", ", email.To)}");
                email.Attempts++;
                await deadEmailChannel.Writer.WriteAsync(email); // Added to dead email queue to retry
            }
        }
    }
 

    private async Task StartDeadEmailProcessing()
    {
        await foreach (IEmail email in deadEmailChannel.Reader.ReadAllAsync())
        {
            if (email.Attempts <= maxRetries)
            {
                emailCounter++;
                if (emailCounter % rateLimit == 0) await Task.Delay(1000); // Delay for 1 second after every 5 emails to respect rate limit
                try
                {
                    await awsSESHelper.SendEmailAsync(email);
                    logger.LogInformation($"Email sent to {string.Join(", ", email.To)} on retry attempt {email.Attempts}");
                    if (emailChannel.Reader.Count > 0)
                    {
                        await Task.Delay(10000); // Delay for 10 seconds if there are emails in the main queue
                    }
                } catch (Exception ex)
                {
                    logger.LogError(ex, $"Failed to send email to {string.Join(", ", email.To)} on retry attempt {email.Attempts}");
                    email.Attempts++;
                    await deadEmailChannel.Writer.WriteAsync(email); // Re-add to dead email queue for another retry
                }
            }
        }
    }


    // <summary>
    // Gets the total number of emails processed.
    // </summary>
    public int GetTotalEmailCount()
    {
        return emailCounter;
    }
    
    // <summary>
    // Resets the email counter.
    // </summary>
    public void ResetEmailCounter()
    {
        emailCounter = 0;
    }
}