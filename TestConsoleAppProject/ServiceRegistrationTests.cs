using ConsoleAppProject;
using ConsoleAppProject.Configuration;
using ConsoleAppProject.Demos.ConsoleHelpersDemo;
using ConsoleAppProject.Demos.TemplateFeatures;
using ConsoleAppProject.Menus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;

namespace TestConsoleAppProject;

public class ServiceRegistrationTests
{
    private static ServiceProvider BuildProvider()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["App:LineLength"] = "50" })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IHostEnvironment>(new HostingEnvironment { EnvironmentName = "Test" });
        services.AddSingleton(new LoggingOptions());
        services.AddApplicationServices(configuration);

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
    }

    [Fact]
    public void AllServicesResolve()
    {
        using var provider = BuildProvider();

        provider.GetRequiredService<Application>().ShouldNotBeNull();
    }

    [Fact]
    public void EveryDemoMenu_IsDiscoveredAndShownOnMainMenu()
    {
        using var provider = BuildProvider();

        var labels = provider.GetRequiredService<MainMenu>().GetItems().Select(i => i.Label).ToList();

        labels.ShouldBe(["Console Helpers", "Template Features"]);   // ordered by DemoMenu.Order
        provider.GetServices<DemoMenu>().Select(d => d.GetType())
            .ShouldBe([typeof(ConsoleHelpersDemoMenu), typeof(TemplateFeaturesDemoMenu)], ignoreOrder: true);
    }

    [Fact]
    public void AppOptions_AreBoundFromConfiguration()
    {
        using var provider = BuildProvider();

        provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<AppOptions>>().Value.LineLength.ShouldBe(50);
    }
}
