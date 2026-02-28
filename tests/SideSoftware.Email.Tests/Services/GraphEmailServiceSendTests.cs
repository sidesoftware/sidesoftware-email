using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using SideSoftware.Email.Configuration;
using SideSoftware.Email.Models;
using SideSoftware.Email.Services;

namespace SideSoftware.Email.Tests.Services;

public sealed class GraphEmailServiceSendTests
{
    private readonly IGraphMailSender _sender = Substitute.For<IGraphMailSender>();
    private readonly ILogger<GraphEmailService> _logger = Substitute.For<ILogger<GraphEmailService>>();

    private readonly GraphEmailOptions _options = new()
    {
        TenantId = "test-tenant",
        ClientId = "test-client",
        ClientSecret = "test-secret",
        SenderAddress = "sender@example.com",
        SenderDisplayName = "Test Sender"
    };

    private GraphEmailService CreateService() => new(_sender, _options, _logger);

    private static EmailMessage CreateSimpleMessage() =>
        new()
        {
            To = [new EmailRecipient("to@example.com")],
            Subject = "Test Subject",
            Body = "<p>Hello</p>"
        };

    [Fact]
    public async Task SendAsync_WhenSenderCompletes_ReturnsSuccess()
    {
        _sender.SendAsync(
                Arg.Any<string>(),
                Arg.Any<Message>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.SendAsync(CreateSimpleMessage());

        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
        result.Exception.Should().BeNull();
    }

    [Fact]
    public async Task SendAsync_WhenServiceExceptionThrown_ReturnsFailureWithStatusCode()
    {
        var exception = new ServiceException("Test error", null, (int)System.Net.HttpStatusCode.Forbidden);

        _sender.When(s => s.SendAsync(
                Arg.Any<string>(),
                Arg.Any<Message>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>()))
            .Do(_ => throw exception);

        var service = CreateService();
        var result = await service.SendAsync(CreateSimpleMessage());

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("403");
        result.Exception.Should().Be(exception);
    }

    [Fact]
    public async Task SendAsync_WhenGeneralExceptionThrown_ReturnsFailureWithMessage()
    {
        var exception = new InvalidOperationException("Something went wrong");

        _sender.When(s => s.SendAsync(
                Arg.Any<string>(),
                Arg.Any<Message>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>()))
            .Do(_ => throw exception);

        var service = CreateService();
        var result = await service.SendAsync(CreateSimpleMessage());

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("Something went wrong");
        result.Exception.Should().Be(exception);
    }

    [Fact]
    public async Task SendAsync_ConvenienceOverload_SendsCorrectMessage()
    {
        _sender.SendAsync(
                Arg.Any<string>(),
                Arg.Any<Message>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.SendAsync("to@example.com", "Subject", "<p>Body</p>");

        result.IsSuccess.Should().BeTrue();

        await _sender.Received(1).SendAsync(
            Arg.Is("sender@example.com"),
            Arg.Is<Message>(m =>
                m.Subject == "Subject" &&
                m.Body!.ContentType == BodyType.Html &&
                m.Body.Content == "<p>Body</p>" &&
                m.ToRecipients!.Count == 1 &&
                m.ToRecipients[0].EmailAddress!.Address == "to@example.com"),
            Arg.Any<bool>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_ConvenienceOverload_WithPlainText_ProducesTextMessage()
    {
        _sender.SendAsync(
                Arg.Any<string>(),
                Arg.Any<Message>(),
                Arg.Any<bool>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.SendAsync("to@example.com", "Subject", "Plain body", isHtml: false);

        result.IsSuccess.Should().BeTrue();

        await _sender.Received(1).SendAsync(
            Arg.Any<string>(),
            Arg.Is<Message>(m =>
                m.Body!.ContentType == BodyType.Text &&
                m.Body.Content == "Plain body"),
            Arg.Any<bool>(),
            Arg.Any<CancellationToken>());
    }
}
