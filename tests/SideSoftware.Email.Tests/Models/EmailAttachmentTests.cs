using FluentAssertions;
using SideSoftware.Email.Models;

namespace SideSoftware.Email.Tests.Models;

public class EmailAttachmentTests
{
    [Fact]
    public void ContentType_WhenNotSpecified_ShouldDefaultToOctetStream()
    {
        var attachment = new EmailAttachment
        {
            FileName = "file.bin",
            Content = [0x01, 0x02]
        };

        attachment.ContentType.Should().Be("application/octet-stream");
    }

    [Fact]
    public void ContentType_WhenSpecified_ShouldBePreserved()
    {
        var attachment = new EmailAttachment
        {
            FileName = "report.pdf",
            Content = [0x01, 0x02],
            ContentType = "application/pdf"
        };

        attachment.ContentType.Should().Be("application/pdf");
    }
}
