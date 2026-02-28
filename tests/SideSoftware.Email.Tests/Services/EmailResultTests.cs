using FluentAssertions;
using SideSoftware.Email.Services;

namespace SideSoftware.Email.Tests.Services;

public class EmailResultTests
{
    [Fact]
    public void Success_ShouldReturnIsSuccessTrue_WithNullErrorAndException()
    {
        var result = EmailResult.Success();

        result.IsSuccess.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
        result.Exception.Should().BeNull();
    }

    [Fact]
    public void Failure_WithMessageOnly_ShouldReturnIsSuccessFalse_WithMatchingMessage()
    {
        var result = EmailResult.Failure("Something went wrong");

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Something went wrong");
        result.Exception.Should().BeNull();
    }

    [Fact]
    public void Failure_WithMessageAndException_ShouldReturnIsSuccessFalse_WithBothSet()
    {
        var exception = new InvalidOperationException("test error");

        var result = EmailResult.Failure("Operation failed", exception);

        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Operation failed");
        result.Exception.Should().BeSameAs(exception);
    }
}
