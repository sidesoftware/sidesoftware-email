using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Enums;
using SideSoftware.Email.Models;

namespace ExampleServices;

public class ReportService(IEmailService emailService)
{
    public async Task SendMonthlyReportAsync(byte[] pdfReport)
    {
        var message = new EmailMessage
        {
            To =
            [
                new EmailRecipient("bob@acme.com", "Bob"),
                new EmailRecipient("ops@acme.com", "Operations")
            ],
            Cc =
            [
                new EmailRecipient("admin@acme.com")
            ],
            Subject = $"Monthly Report - {DateTime.Now:MMMM yyyy}",
            Body = """
                   <h2>Monthly Report</h2>
                   <p>Please find the attached monthly report.</p>
                   """,
            IsHtml = true,
            Importance = EmailImportance.High,
            Attachments =
            [
                new EmailAttachment
                {
                    FileName = $"FlightReport-{DateTime.Now:yyyy-MM}.pdf",
                    Content = pdfReport,
                    ContentType = "application/pdf"
                }
            ]
        };

        var result = await emailService.SendAsync(message);

        if (!result.IsSuccess)
        {
            // Handle accordingly
        }
    }
}