using System.Collections.Generic;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.Hosting;

namespace ServiceComposer.AspNetCore.Testing
{
    static class ConfigurationReload
    {
        // Host.CreateDefaultBuilder loads appsettings.json with reload on change enabled,
        // which on Linux creates an inotify instance per host. Test suites create many
        // hosts, often in parallel, and can exceed the per-user limit of 128 instances.
        // The value is added as the first host configuration source, so the
        // DOTNET_hostBuilder__reloadConfigOnChange environment variable, command line
        // arguments, and later host configuration customizations still take precedence.
        internal static IHostBuilder ConfigureReloadOnChange(this IHostBuilder hostBuilder, bool reloadConfigurationOnChange)
        {
            if (reloadConfigurationOnChange)
            {
                return hostBuilder;
            }

            return hostBuilder.ConfigureHostConfiguration(config => config.Sources.Insert(0, new MemoryConfigurationSource
            {
                InitialData = new Dictionary<string, string?> { ["hostBuilder:reloadConfigOnChange"] = "false" }
            }));
        }
    }
}
