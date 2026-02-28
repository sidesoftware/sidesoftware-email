namespace SideSoftware.Email.Models;

/// <summary>
/// Represents an email recipient.
/// </summary>
public sealed record EmailRecipient(string Address, string? DisplayName = null);