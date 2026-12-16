using ConsoleAppProject;
using ConsoleAppProject.Configuration;
using ConsoleAppProject.Menus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Options;

namespace TestConsoleAppProject;

public class ServiceRegistrationTests
{
    private static ServiceProvider BuildProvider()
    {
        Dictionary<string, string?> settings = new Dictionary<string, string?>();
        settings.Add("App:LineLength", "50");
        IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IHostEnvironment>(new HostingEnvironment { EnvironmentName = "Test" });
        services.AddSingleton(new LoggingOptions());
        ServiceRegistration.AddApplicationServices(services, configuration);

        ServiceProviderOptions options = new ServiceProviderOptions();
        options.ValidateOnBuild = true;
        options.ValidateScopes = true;
        return services.BuildServiceProvider(options);
    }

    [Fact]
    public void AllServicesResolve()
    {
        using ServiceProvider provider = BuildProvider();

        Application app = provider.GetRequiredService<Application>();

        app.ShouldNotBeNull();
    }

    [Fact]
    public void EveryDemoMenu_IsShownOnMainMenu_InOrder()
    {
        using ServiceProvider provider = BuildProvider();

        MainMenu mainMenu = provider.GetRequiredService<MainMenu>();
        List<MenuItem> items = mainMenu.GetItems();

        items.Count.ShouldBe(2);
        items[0].Label.ShouldBe("Console Helpers");     // Order = 1
        items[1].Label.ShouldBe("Template Features");   // Order = 100
    }

    [Fact]
    public void AppOptions_AreReadFromConfiguration()
    {
        using ServiceProvider provider = BuildProvider();

        IOptions<AppOptions> options = provider.GetRequiredService<IOptions<AppOptions>>();

        options.Value.LineLength.ShouldBe(50);
    }
}
