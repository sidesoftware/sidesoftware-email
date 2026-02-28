using SideSoftware.Email.Enums;

namespace SideSoftware.Email.Models;

/// <summary>
/// Represents an email message to be sent.
/// </summary>
public sealed class EmailMessage
{
    /// <summary>
    /// To recipients.
    /// </summary>
    public required IReadOnlyList<EmailRecipient> To { get; init; }

    /// <summary>
    /// CC recipients.
    /// </summary>
    public IReadOnlyList<EmailRecipient>? Cc { get; init; }

    /// <summary>
    /// BCC recipients.
    /// </summary>
    public IReadOnlyList<EmailRecipient>? Bcc { get; init; }

    /// <summary>
    /// Email subject line.
    /// </summary>
    public required string Subject { get; init; }

    /// <summary>
    /// Email body content.
    /// </summary>
    public required string Body { get; init; }

    /// <summary>
    /// Whether the body is HTML. Default: true.
    /// </summary>
    public bool IsHtml { get; init; } = true;

    /// <summary>
    /// Optional file attachments.
    /// </summary>
    public IReadOnlyList<EmailAttachment>? Attachments { get; init; }

    /// <summary>
    /// Optional reply-to address (overrides sender for replies).
    /// </summary>
    public EmailRecipient? ReplyTo { get; init; }

    /// <summary>
    /// Sets the email importance level. Default: Normal.
    /// </summary>
    public EmailImportance Importance { get; init; } = EmailImportance.Normal;
}