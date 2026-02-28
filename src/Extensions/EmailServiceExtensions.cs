using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SideSoftware.Email.Abstractions;
using SideSoftware.Email.Configuration;
using SideSoftware.Email.Services;

namespace SideSoftware.Email.Extensions;

public static class EmailServiceExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Graph email service with the DI container.
        /// Expects a "GraphEmail" section in configuration.
        /// </summary>
        public IServiceCollection AddGraphEmail(IConfiguration configuration)
        {
            services.Configure<GraphEmailOptions>(
                configuration.GetSection(GraphEmailOptions.SectionName));

            services.AddSingleton<IEmailService, GraphEmailService>();

            return services;
        }

        /// <summary>
        /// Registers the Graph email service with a manual configuration action.
        /// </summary>
        public IServiceCollection AddGraphEmail(Action<GraphEmailOptions> configure)
        {
            services.Configure(configure);
            services.AddSingleton<IEmailService, GraphEmailService>();

            return services;
        }
    }
}
