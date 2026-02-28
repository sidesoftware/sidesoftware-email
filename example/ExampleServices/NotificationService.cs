using SideSoftware.Email.Abstractions;

namespace ExampleServices;

public class NotificationService(IEmailService emailService)
{
    public async Task NotifyAsync(string email, string name)
    {
        var result = await emailService.SendAsync(
            to: email,
            subject: "Record Updated",
            body: $"""
                   <h2>Hi {name},</h2>
                   <p>Your record has been updated. Please review at your earliest convenience.</p>
                   <p>— Your Company</p>
                   """);

        if (!result.IsSuccess)
        {
            // Handle failure - log, retry, throw, etc.
            throw new InvalidOperationException($"Failed to send email: {result.ErrorMessage}");
        }
    }
}