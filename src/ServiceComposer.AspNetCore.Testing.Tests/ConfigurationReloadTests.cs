using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ServiceComposer.AspNetCore.Testing.Tests;

public class ConfigurationReloadTests
{
    [Fact]
    public async Task SelfContainedFactoryWithHost_does_not_reload_configuration_by_default()
    {
        await using var factory = new SelfContainedWebApplicationFactoryWithHost<ConfigurationReloadTests>(_ => { }, _ => { });

        Assert.All(JsonSources(factory.Services), source => Assert.False(source.ReloadOnChange));
    }

    [Fact]
    public async Task SelfContainedFactoryWithHost_reloads_configuration_when_enabled()
    {
        await using var factory = new SelfContainedWebApplicationFactoryWithHost<ConfigurationReloadTests>(_ => { }, _ => { })
        {
            ReloadConfigurationOnChange = true
        };

        Assert.All(JsonSources(factory.Services), source => Assert.True(source.ReloadOnChange));
    }

    [Fact]
    public async Task SelfContainedFactoryWithHost_host_builder_customization_can_enable_reload()
    {
        await using var factory = new SelfContainedWebApplicationFactoryWithHost<ConfigurationReloadTests>(_ => { }, _ => { })
        {
            HostBuilderCustomization = builder => builder.ConfigureHostConfiguration(config =>
                config.AddInMemoryCollection([new("hostBuilder:reloadConfigOnChange", "true")]))
        };

        Assert.All(JsonSources(factory.Services), source => Assert.True(source.ReloadOnChange));
    }

    [Fact]
    public async Task SelfContainedFactoryWithWebHost_does_not_reload_configuration_by_default()
    {
        await using var factory = new SelfContainedWebApplicationFactoryWithWebHost<ConfigurationReloadTests>(_ => { }, _ => { });

        Assert.All(JsonSources(factory.Services), source => Assert.False(source.ReloadOnChange));
    }

    [Fact]
    public async Task SelfContainedFactoryWithWebHost_reloads_configuration_when_enabled()
    {
        await using var factory = new SelfContainedWebApplicationFactoryWithWebHost<ConfigurationReloadTests>(_ => { }, _ => { })
        {
            ReloadConfigurationOnChange = true
        };

        Assert.All(JsonSources(factory.Services), source => Assert.True(source.ReloadOnChange));
    }

    static IReadOnlyList<FileConfigurationSource> JsonSources(IServiceProvider services)
    {
        var configuration = (IConfigurationRoot)services.GetRequiredService<IConfiguration>();
        var sources = configuration.Providers
            .OfType<JsonConfigurationProvider>()
            .Select(provider => provider.Source)
            .ToList();
        Assert.NotEmpty(sources);
        return sources;
    }
}
