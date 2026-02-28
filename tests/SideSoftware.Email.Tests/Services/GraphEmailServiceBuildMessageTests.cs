using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.Models;
using NSubstitute;
using SideSoftware.Email.Configuration;
using SideSoftware.Email.Enums;
using SideSoftware.Email.Models;
using SideSoftware.Email.Services;

namespace SideSoftware.Email.Tests.Services;

public sealed class GraphEmailServiceBuildMessageTests
{
    [Fact]
    public void BuildGraphMessage_MapsSubjectCorrectly()
    {
        var service = CreateService();
        var message = CreateMessage(subject: "Test Subject");

        var result = service.BuildGraphMessage(message);

        result.Subject.Should().Be("Test Subject");
    }

    [Fact]
    public void BuildGraphMessage_MapsHtmlBody()
    {
        var service = CreateService();
        var message = CreateMessage(body: "<p>Hello</p>", isHtml: true);

        var result = service.BuildGraphMessage(message);

        result.Body!.ContentType.Should().Be(BodyType.Html);
        result.Body.Content.Should().Be("<p>Hello</p>");
    }

    [Fact]
    public void BuildGraphMessage_MapsPlainTextBody()
    {
        var service = CreateService();
        var message = CreateMessage(body: "Hello plain", isHtml: false);

        var result = service.BuildGraphMessage(message);

        result.Body!.ContentType.Should().Be(BodyType.Text);
        result.Body.Content.Should().Be("Hello plain");
    }

    [Fact]
    public void BuildGraphMessage_MapsFromAddressAndDisplayNameFromOptions()
    {
        var options = new GraphEmailOptions
        {
            TenantId = "t",
            ClientId = "c",
            ClientSecret = "s",
            SenderAddress = "from@example.com",
            SenderDisplayName = "From Display"
        };
        var service = CreateService(options);
        var message = CreateMessage();

        var result = service.BuildGraphMessage(message);

        result.From!.EmailAddress!.Address.Should().Be("from@example.com");
        result.From.EmailAddress.Name.Should().Be("From Display");
    }

    [Fact]
    public void BuildGraphMessage_MapsToRecipients()
    {
        var service = CreateService();
        var message = CreateMessage(to:
        [
            new EmailRecipient("alice@example.com", "Alice"),
            new EmailRecipient("bob@example.com", "Bob")
        ]);

        var result = service.BuildGraphMessage(message);

        result.ToRecipients.Should().HaveCount(2);
        result.ToRecipients![0].EmailAddress!.Address.Should().Be("alice@example.com");
        result.ToRecipients[0].EmailAddress!.Name.Should().Be("Alice");
        result.ToRecipients[1].EmailAddress!.Address.Should().Be("bob@example.com");
        result.ToRecipients[1].EmailAddress!.Name.Should().Be("Bob");
    }

    [Fact]
    public void BuildGraphMessage_MapsCcRecipientsWhenPresent()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Cc = [new EmailRecipient("cc@example.com", "CC User")]
        };

        var result = service.BuildGraphMessage(message);

        result.CcRecipients.Should().HaveCount(1);
        result.CcRecipients![0].EmailAddress!.Address.Should().Be("cc@example.com");
        result.CcRecipients[0].EmailAddress!.Name.Should().Be("CC User");
    }

    [Fact]
    public void BuildGraphMessage_MapsBccRecipientsWhenPresent()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Bcc = [new EmailRecipient("bcc@example.com", "BCC User")]
        };

        var result = service.BuildGraphMessage(message);

        result.BccRecipients.Should().HaveCount(1);
        result.BccRecipients![0].EmailAddress!.Address.Should().Be("bcc@example.com");
        result.BccRecipients[0].EmailAddress!.Name.Should().Be("BCC User");
    }

    [Fact]
    public void BuildGraphMessage_DoesNotSetCcRecipientsWhenNull()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Cc = null
        };

        var result = service.BuildGraphMessage(message);

        result.CcRecipients.Should().BeNull();
    }

    [Fact]
    public void BuildGraphMessage_DoesNotSetBccRecipientsWhenNull()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Bcc = null
        };

        var result = service.BuildGraphMessage(message);

        result.BccRecipients.Should().BeNull();
    }

    [Fact]
    public void BuildGraphMessage_MapsReplyToWhenPresent()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            ReplyTo = new EmailRecipient("reply@example.com", "Reply User")
        };

        var result = service.BuildGraphMessage(message);

        result.ReplyTo.Should().HaveCount(1);
        result.ReplyTo![0].EmailAddress!.Address.Should().Be("reply@example.com");
        result.ReplyTo[0].EmailAddress!.Name.Should().Be("Reply User");
    }

    [Fact]
    public void BuildGraphMessage_DoesNotSetReplyToWhenNull()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            ReplyTo = null
        };

        var result = service.BuildGraphMessage(message);

        result.ReplyTo.Should().BeNull();
    }

    [Fact]
    public void BuildGraphMessage_MapsAttachments()
    {
        var service = CreateService();
        var content = new byte[] { 1, 2, 3 };
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Attachments =
            [
                new EmailAttachment
                {
                    FileName = "report.pdf",
                    ContentType = "application/pdf",
                    Content = content
                }
            ]
        };

        var result = service.BuildGraphMessage(message);

        result.Attachments.Should().HaveCount(1);
        var attachment = result.Attachments![0].Should().BeOfType<FileAttachment>().Subject;
        attachment.Name.Should().Be("report.pdf");
        attachment.ContentType.Should().Be("application/pdf");
        attachment.ContentBytes.Should().BeEquivalentTo(content);
    }

    [Fact]
    public void BuildGraphMessage_DoesNotSetAttachmentsWhenNull()
    {
        var service = CreateService();
        var message = new EmailMessage
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test",
            Body = "Body",
            Attachments = null
        };

        var result = service.BuildGraphMessage(message);

        result.Attachments.Should().BeNull();
    }

    [Fact]
    public void BuildGraphMessage_MapsImportanceLow()
    {
        var service = CreateService();
        var message = CreateMessage(importance: EmailImportance.Low);

        var result = service.BuildGraphMessage(message);

        result.Importance.Should().Be(Importance.Low);
    }

    [Fact]
    public void BuildGraphMessage_MapsImportanceNormal()
    {
        var service = CreateService();
        var message = CreateMessage(importance: EmailImportance.Normal);

        var result = service.BuildGraphMessage(message);

        result.Importance.Should().Be(Importance.Normal);
    }

    [Fact]
    public void BuildGraphMessage_MapsImportanceHigh()
    {
        var service = CreateService();
        var message = CreateMessage(importance: EmailImportance.High);

        var result = service.BuildGraphMessage(message);

        result.Importance.Should().Be(Importance.High);
    }

    private static GraphEmailService CreateService(GraphEmailOptions? options = null)
    {
        var sender = Substitute.For<IGraphMailSender>();
        var opts = options ?? new GraphEmailOptions
        {
            TenantId = "test-tenant",
            ClientId = "test-client",
            ClientSecret = "test-secret",
            SenderAddress = "sender@example.com",
            SenderDisplayName = "Test Sender"
        };
        var logger = Substitute.For<ILogger<GraphEmailService>>();
        return new GraphEmailService(sender, opts, logger);
    }

    private static EmailMessage CreateMessage(
        string subject = "Test Subject",
        string body = "<p>Test</p>",
        bool isHtml = true,
        IReadOnlyList<EmailRecipient>? to = null,
        EmailImportance importance = EmailImportance.Normal) =>
        new()
        {
            To = to ?? [new EmailRecipient("recipient@example.com", "Recipient")],
            Subject = subject,
            Body = body,
            IsHtml = isHtml,
            Importance = importance
        };
}
