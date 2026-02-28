using SideSoftware.Email.Models;
using SideSoftware.Email.Services;

namespace SideSoftware.Email.Abstractions;

/// <summary>
/// Abstraction for sending emails. Implementations can use Graph API, SMTP, etc.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Sends an email message.
    /// </summary>
    Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a simple text/HTML email without building a full EmailMessage.
    /// </summary>
    Task<EmailResult> SendAsync(
        string to,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default);
}
