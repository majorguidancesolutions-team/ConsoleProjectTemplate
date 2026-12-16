using System.Reflection;
using ConsoleAppProject.Configuration;
using ConsoleAppProject.Demos.ConsoleHelpersDemo;
using ConsoleAppProject.Menus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleAppProject;

public static class ServiceRegistration
{
    /// <summary>
    /// Registers every class the application needs with dependency injection (logging is set up in Program).
    /// </summary>
    public static void AddApplicationServices(IServiceCollection services, IConfiguration configuration)
    {
        // Settings from the "App" section of appsettings.json
        services.Configure<AppOptions>(configuration.GetSection(AppOptions.SectionName));

        services.AddSingleton<Application>();
        services.AddSingleton<MenuRunner>();
        AddAllMenus(services);

        // Register the classes your demos depend on here.
        services.AddTransient<ConsoleHelpersDemo>();
    }

    /// <summary>
    /// Finds every menu class in this project and registers it, so new menus work without editing this file.
    /// Every <see cref="DemoMenu"/> is also registered as a <see cref="DemoMenu"/> so the main menu can list it.
    /// </summary>
    /// <remarks>
    /// This uses reflection (code that inspects other code). You don't need to change it to add a demo.
    /// </remarks>
    private static void AddAllMenus(IServiceCollection services)
    {
        Assembly thisProject = typeof(ServiceRegistration).Assembly;

        foreach (Type type in thisProject.GetTypes())
        {
            bool isMenu = typeof(Menu).IsAssignableFrom(type);
            bool canBeCreated = type.IsClass && !type.IsAbstract;
            if (!isMenu || !canBeCreated)
            {
                continue;
            }

            services.AddTransient(type);

            bool isDemoMenu = typeof(DemoMenu).IsAssignableFrom(type);
            if (isDemoMenu)
            {
                services.AddTransient(typeof(DemoMenu), type);
            }
        }
    }
}
