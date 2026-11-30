---
layout: default
title: ServiceComposer testing toolkit
---

ServiceComposer comes with a testing toolkit to simplify testing and integration testing the composition pipeline. The toolkit leverages the Microsoft Asp.Net Core testing framework to build and run a web host in a test run.

## Configuration reload

`SelfContainedWebApplicationFactoryWithHost` and `SelfContainedWebApplicationFactoryWithWebHost` build the host with `Host.CreateDefaultBuilder`, which loads `appsettings.json` and `appsettings.{Environment}.json`. By default, the factories don't reload those files when they change. Reloading creates a file watcher per host, and on Linux test suites that create many hosts can exceed the per-user limit of inotify instances and fail with an `IOException`.

To reload configuration in a specific test, set `ReloadConfigurationOnChange` to `true`:

```csharp
await using var factory = new SelfContainedWebApplicationFactoryWithHost<MyTest>(configureServices, configure)
{
    ReloadConfigurationOnChange = true
};
```

Setting the `DOTNET_hostBuilder__reloadConfigOnChange` environment variable to `true` turns reload back on for all factories.
