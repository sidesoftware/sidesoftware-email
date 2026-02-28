namespace SideSoftware.Email.Services;

/// <summary>
/// Result of an email send operation.
/// </summary>
public sealed class EmailResult
{
    public bool IsSuccess { get; private init; }
    public string? ErrorMessage { get; private init; }
    public Exception? Exception { get; private init; }

    private EmailResult() { }

    public static EmailResult Success() => new() { IsSuccess = true };

    public static EmailResult Failure(string message, Exception? exception = null) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = message,
            Exception = exception
        };
}
