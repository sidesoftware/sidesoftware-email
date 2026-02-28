using FluentAssertions;
using SideSoftware.Email.Models;

namespace SideSoftware.Email.Tests.Models;

public class EmailRecipientTests
{
    [Fact]
    public void Constructor_WithAddressOnly_ShouldSetAddressAndDefaultDisplayNameToNull()
    {
        var recipient = new EmailRecipient("user@example.com");

        recipient.Address.Should().Be("user@example.com");
        recipient.DisplayName.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithAddressAndDisplayName_ShouldSetBothProperties()
    {
        var recipient = new EmailRecipient("user@example.com", "John Doe");

        recipient.Address.Should().Be("user@example.com");
        recipient.DisplayName.Should().Be("John Doe");
    }

    [Fact]
    public void Equality_SameValues_ShouldBeEqual()
    {
        var a = new EmailRecipient("user@example.com", "John Doe");
        var b = new EmailRecipient("user@example.com", "John Doe");

        a.Should().Be(b);
    }

    [Fact]
    public void Equality_DifferentAddress_ShouldNotBeEqual()
    {
        var a = new EmailRecipient("user1@example.com", "John Doe");
        var b = new EmailRecipient("user2@example.com", "John Doe");

        a.Should().NotBe(b);
    }

    [Fact]
    public void Equality_DifferentDisplayName_ShouldNotBeEqual()
    {
        var a = new EmailRecipient("user@example.com", "John Doe");
        var b = new EmailRecipient("user@example.com", "Jane Doe");

        a.Should().NotBe(b);
    }
}
