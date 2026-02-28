using FluentAssertions;
using SideSoftware.Email.Configuration;

namespace SideSoftware.Email.Tests.Configuration;

public class GraphEmailOptionsTests
{
    private static GraphEmailOptions CreateOptions() => new()
    {
        TenantId = "tenant-id",
        ClientId = "client-id",
        ClientSecret = "client-secret",
        SenderAddress = "sender@example.com"
    };

    [Fact]
    public void SectionName_ShouldBeGraphEmail()
    {
        GraphEmailOptions.SectionName.Should().Be("GraphEmail");
    }

    [Fact]
    public void SaveToSentItems_WhenNotSpecified_ShouldDefaultToTrue()
    {
        var options = CreateOptions();

        options.SaveToSentItems.Should().BeTrue();
    }

    [Fact]
    public void SenderDisplayName_WhenNotSpecified_ShouldDefaultToNull()
    {
        var options = CreateOptions();

        options.SenderDisplayName.Should().BeNull();
    }
}
