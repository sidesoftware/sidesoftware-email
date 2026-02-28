using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Load configuration from appsettings.json
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

builder.Services.AddGraphEmail(configuration);

// Option B: Manual configuration (useful for testing or key vault)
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