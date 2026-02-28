using Azure.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Configuration;
using SideSoftware.Email.Enums;
using SideSoftware.Email.Models;

namespace SideSoftware.Email.Services;

/// <summary>
/// Sends emails using the Microsoft Graph API with client credentials (application permissions).
/// Requires the Mail.Send application permission with admin consent on the target tenant.
/// </summary>
public sealed class GraphEmailService : IEmailService
{
    private readonly IGraphMailSender _sender;
    private readonly GraphEmailOptions _options;
    private readonly ILogger<GraphEmailService> _logger;

    public GraphEmailService(
        IOptions<GraphEmailOptions> options,
        ILogger<GraphEmailService> logger)
    {
        _options = options.Value;
        _logger = logger;

        var credential = new ClientSecretCredential(
            _options.TenantId,
            _options.ClientId,
            _options.ClientSecret);

        var graphClient = new GraphServiceClient(credential, ["https://graph.microsoft.com/.default"]);
        _sender = new GraphMailSender(graphClient);
    }

    internal GraphEmailService(IGraphMailSender sender, GraphEmailOptions options, ILogger<GraphEmailService> logger)
    {
        _sender = sender;
        _options = options;
        _logger = logger;
    }

    public async Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var graphMessage = BuildGraphMessage(message);

            await _sender.SendAsync(_options.SenderAddress, graphMessage, _options.SaveToSentItems, cancellationToken);

            _logger.LogInformation(
                "Email sent successfully to {Recipients} with subject '{Subject}'",
                string.Join(", ", message.To.Select(r => r.Address)),
                message.Subject);

            return EmailResult.Success();
        }
        catch (ServiceException ex)
        {
            _logger.LogError(ex,
                "Graph API error sending email to {Recipients}: {ErrorCode} - {Message}",
                string.Join(", ", message.To.Select(r => r.Address)),
                ex.ResponseStatusCode,
                ex.Message);

            return EmailResult.Failure($"Graph API error ({ex.ResponseStatusCode}): {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error sending email to {Recipients}",
                string.Join(", ", message.To.Select(r => r.Address)));

            return EmailResult.Failure($"Unexpected error: {ex.Message}", ex);
        }
    }

    public Task<EmailResult> SendAsync(
        string to,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default)
    {
        var message = new EmailMessage
        {
            To = [new EmailRecipient(to)],
            Subject = subject,
            Body = body,
            IsHtml = isHtml
        };

        return SendAsync(message, cancellationToken);
    }

    internal Message BuildGraphMessage(EmailMessage message)
    {
        var graphMessage = new Message
        {
            Subject = message.Subject,
            Body = new ItemBody
            {
                ContentType = message.IsHtml ? BodyType.Html : BodyType.Text,
                Content = message.Body
            },
            From = new Recipient
            {
                EmailAddress = new Microsoft.Graph.Models.EmailAddress
                {
                    Address = _options.SenderAddress,
                    Name = _options.SenderDisplayName
                }
            },
            ToRecipients = message.To.Select(MapRecipient).ToList(),
            Importance = MapImportance(message.Importance)
        };

        if (message.Cc?.Count > 0)
            graphMessage.CcRecipients = message.Cc.Select(MapRecipient).ToList();

        if (message.Bcc?.Count > 0)
            graphMessage.BccRecipients = message.Bcc.Select(MapRecipient).ToList();

        if (message.ReplyTo is not null)
        {
            graphMessage.ReplyTo = [MapRecipient(message.ReplyTo)];
        }

        if (message.Attachments?.Count > 0)
        {
            graphMessage.Attachments = message.Attachments
                .Select(Attachment (a) => new FileAttachment
                {
                    Name = a.FileName,
                    ContentType = a.ContentType,
                    ContentBytes = a.Content
                })
                .ToList();
        }

        return graphMessage;
    }

    private static Recipient MapRecipient(EmailRecipient recipient) =>
        new()
        {
            EmailAddress = new EmailAddress
            {
                Address = recipient.Address,
                Name = recipient.DisplayName
            }
        };

    private static Importance? MapImportance(EmailImportance importance) =>
        importance switch
        {
            EmailImportance.Low => Importance.Low,
            EmailImportance.High => Importance.High,
            _ => Importance.Normal
        };
}
