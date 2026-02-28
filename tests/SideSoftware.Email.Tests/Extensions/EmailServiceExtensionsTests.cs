using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Configuration;
using SideSoftware.Email.Extensions;

namespace SideSoftware.Email.Tests.Extensions;

public sealed class EmailServiceExtensionsTests
{
    [Fact]
    public void AddGraphEmail_WithConfiguration_RegistersIEmailService()
    {
        var config = CreateTestConfiguration();
        var services = new ServiceCollection();

        services.AddGraphEmail(config);

        var descriptor = services.Should().ContainSingle(d => d.ServiceType == typeof(IEmailService)).Subject;
        descriptor.Lifetime.Should().Be(ServiceLifetime.Singleton);
    }

    [Fact]
    public void AddGraphEmail_WithAction_RegistersIEmailService()
    {
        var services = new ServiceCollection();

        services.AddGraphEmail(opts =>
        {
            opts.TenantId = "test-tenant";
            opts.ClientId = "test-client";
            opts.ClientSecret = "test-secret";
            opts.SenderAddress = "test@example.com";
        });

        var descriptor = services.Should().ContainSingle(d => d.ServiceType == typeof(IEmailService)).Subject;
        descriptor.Lifetime.Should().Be(ServiceLifetime.Singleton);
    }

    [Fact]
    public void AddGraphEmail_WithConfiguration_BindsOptionsFromConfigSection()
    {
        var config = CreateTestConfiguration();
        var services = new ServiceCollection();

        services.AddGraphEmail(config);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<GraphEmailOptions>>().Value;

        options.TenantId.Should().Be("test-tenant");
        options.ClientId.Should().Be("test-client");
        options.ClientSecret.Should().Be("test-secret");
        options.SenderAddress.Should().Be("test@example.com");
    }

    [Fact]
    public void AddGraphEmail_WithAction_AppliesConfigurationAction()
    {
        var services = new ServiceCollection();

        services.AddGraphEmail(opts =>
        {
            opts.TenantId = "action-tenant";
            opts.ClientId = "action-client";
            opts.ClientSecret = "action-secret";
            opts.SenderAddress = "action@example.com";
            opts.SenderDisplayName = "Action Sender";
        });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<GraphEmailOptions>>().Value;

        options.TenantId.Should().Be("action-tenant");
        options.ClientId.Should().Be("action-client");
        options.ClientSecret.Should().Be("action-secret");
        options.SenderAddress.Should().Be("action@example.com");
        options.SenderDisplayName.Should().Be("Action Sender");
    }

    private static IConfiguration CreateTestConfiguration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["GraphEmail:TenantId"] = "test-tenant",
                ["GraphEmail:ClientId"] = "test-client",
                ["GraphEmail:ClientSecret"] = "test-secret",
                ["GraphEmail:SenderAddress"] = "test@example.com",
            })
            .Build();
}
