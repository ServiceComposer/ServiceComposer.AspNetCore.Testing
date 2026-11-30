using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ServiceComposer.AspNetCore.Testing
{
    public class SelfContainedWebApplicationFactoryWithHost<TEntryPoint>(Action<IServiceCollection> configureServices, Action<IApplicationBuilder> configure, string[]? args = null) :
        WebApplicationFactory<TEntryPoint>
        where TEntryPoint : class
    {
        private readonly string[] args = args ?? new string[0];

        /// <summary>
        /// Whether the host reloads <c>appsettings.json</c> files when they change. Defaults to <c>false</c>,
        /// so that test hosts don't create file watchers. Setting the <c>DOTNET_hostBuilder__reloadConfigOnChange</c>
        /// environment variable to <c>true</c> enables reload for all factories.
        /// </summary>
        public bool ReloadConfigurationOnChange { get; set; }

        public Action<IHostBuilder>? HostBuilderCustomization { get; set; }

        public Action<IWebHostBuilder>? WebHostBuilderCustomization { get; set; }

        protected override IHostBuilder CreateHostBuilder()
        {
            var hostBuilder = Host.CreateDefaultBuilder(args)
                .ConfigureReloadOnChange(ReloadConfigurationOnChange);
            hostBuilder.UseDefaultServiceProvider((context, options) =>
            {
                options.ValidateScopes = true;
                options.ValidateOnBuild = true;
            });
            hostBuilder.ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.ConfigureServices(configureServices);
                webBuilder.Configure(configure);

                WebHostBuilderCustomization?.Invoke(webBuilder);
            });

            HostBuilderCustomization?.Invoke(hostBuilder);

            return hostBuilder;
        }
    }
}