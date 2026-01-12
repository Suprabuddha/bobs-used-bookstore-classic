using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Owin;
using NLog;
using NLog.Config;

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            var config = new LoggingConfiguration();
            LogManager.Configuration = config;
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configuration setup for the application
            // In .NET 8.0, configuration is typically handled through dependency injection
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IApplicationBuilder app)
        {
            // Dependency injection setup for the application
            // In .NET 8.0, services are typically configured in Program.cs or through IServiceCollection
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IApplicationBuilder app)
        {
            // Authentication configuration for the application
            app.UseAuthentication();
            app.UseAuthorization();
        }
    }

    public class Startup
    {
        public void Configuration(IApplicationBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}
