using Microsoft.AspNetCore.Owin;
using Owin;

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // LoggingSetup.ConfigureLogging(); // Logging should be configured in Program.cs for ASP.NET Core

            // ConfigurationSetup.ConfigureConfiguration(); // Configuration is now handled by ASP.NET Core host builder in Program.cs

// DependencyInjectionSetup.ConfigureDependencyInjection(app); // Dependency injection should be configured in Program.cs using ASP.NET Core's built-in DI container

// AuthenticationConfig.ConfigureAuthentication(app); // Authentication should be configured in Program.cs using ASP.NET Core's authentication middleware
        }
    }
}
