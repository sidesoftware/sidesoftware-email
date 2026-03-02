using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGraphEmail(builder.Configuration);

builder.Services.AddGraphEmail(options =>
{
    options.TenantId = "your-tenant-id";
    options.ClientId = "your-client-id";
    options.ClientSecret = builder.Configuration["KeyVault:GraphEmailSecret"]!;
    options.SenderAddress = "no-reply@your-domain.com";
    options.SenderDisplayName = "Your Name";
});

var app = builder.Build();

app.MapPost("/api/test-email", async (IEmailService emailService) =>
{
    var result = await emailService.SendAsync(
        to: "your-email@your-domain.com",
        subject: "Graph API Test",
        body: "<p>If you're reading this, the Graph API email service is working.</p>");

    return result.IsSuccess
        ? Results.Ok("Email sent successfully")
        : Results.Problem(result.ErrorMessage);
});

await app.RunAsync();