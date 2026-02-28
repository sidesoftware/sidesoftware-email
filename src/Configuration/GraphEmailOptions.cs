namespace SideSoftware.Email.Configuration;

/// <summary>
/// Configuration options for Microsoft Graph email service.
/// Bind to "GraphEmail" section in appsettings.json.
/// </summary>
public sealed class GraphEmailOptions
{
    public const string SectionName = "GraphEmail";

    /// <summary>
    /// Azure AD Tenant ID.
    /// </summary>
    public required string TenantId { get; set; }

    /// <summary>
    /// Azure AD Application (Client) ID.
    /// </summary>
    public required string ClientId { get; set; }

    /// <summary>
    /// Azure AD Client Secret.
    /// </summary>
    public required string ClientSecret { get; set; }

    /// <summary>
    /// The mailbox to send emails from (e.g., App@spuraviationservices.com).
    /// </summary>
    public required string SenderAddress { get; set; }

    /// <summary>
    /// Optional display name for the sender (e.g., "Spur Aviation").
    /// </summary>
    public string? SenderDisplayName { get; set; }

    /// <summary>
    /// Whether to save sent messages in the sender's Sent Items folder. Default: true.
    /// </summary>
    public bool SaveToSentItems { get; set; } = true;
}
