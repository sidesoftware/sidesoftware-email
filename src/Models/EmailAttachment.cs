namespace SideSoftware.Email.Models;

/// <summary>
/// Represents a file attachment.
/// </summary>
public sealed class EmailAttachment
{
    /// <summary>
    /// The file name (e.g., "report.pdf").
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// Raw file content as bytes.
    /// </summary>
    public required byte[] Content { get; init; }

    /// <summary>
    /// MIME content type (e.g., "application/pdf"). 
    /// Defaults to "application/octet-stream" if not specified.
    /// </summary>
    public string ContentType { get; init; } = "application/octet-stream";
}