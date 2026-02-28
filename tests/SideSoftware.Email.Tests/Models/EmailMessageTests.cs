using FluentAssertions;
using SideSoftware.Email.Enums;
using SideSoftware.Email.Models;

namespace SideSoftware.Email.Tests.Models;

public class EmailMessageTests
{
    private static EmailMessage CreateMinimalMessage() => new()
    {
        To = [new EmailRecipient("user@example.com")],
        Subject = "Test",
        Body = "Hello"
    };

    [Fact]
    public void IsHtml_WhenNotSpecified_ShouldDefaultToTrue()
    {
        var message = CreateMinimalMessage();

        message.IsHtml.Should().BeTrue();
    }

    [Fact]
    public void Importance_WhenNotSpecified_ShouldDefaultToNormal()
    {
        var message = CreateMinimalMessage();

        message.Importance.Should().Be(EmailImportance.Normal);
    }

    [Fact]
    public void Cc_WhenNotSpecified_ShouldDefaultToNull()
    {
        var message = CreateMinimalMessage();

        message.Cc.Should().BeNull();
    }

    [Fact]
    public void Bcc_WhenNotSpecified_ShouldDefaultToNull()
    {
        var message = CreateMinimalMessage();

        message.Bcc.Should().BeNull();
    }

    [Fact]
    public void Attachments_WhenNotSpecified_ShouldDefaultToNull()
    {
        var message = CreateMinimalMessage();

        message.Attachments.Should().BeNull();
    }

    [Fact]
    public void ReplyTo_WhenNotSpecified_ShouldDefaultToNull()
    {
        var message = CreateMinimalMessage();

        message.ReplyTo.Should().BeNull();
    }
}
