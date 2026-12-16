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
    /// Registers everything the application needs except logging (which the host configures).
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppOptions>(configuration.GetSection(AppOptions.SectionName));

        services.AddSingleton<Application>();
        services.AddMenus(typeof(ServiceRegistration).Assembly);

        // Register the services your demos depend on here.
        services.AddTransient<ConsoleHelpersDemo>();

        return services;
    }

    /// <summary>
    /// Registers the <see cref="MenuRunner"/> and every concrete <see cref="Menu"/> in the assembly.
    /// Each <see cref="DemoMenu"/> is also registered as a <see cref="DemoMenu"/> so it shows on the main menu.
    /// </summary>
    public static IServiceCollection AddMenus(this IServiceCollection services, Assembly assembly)
    {
        services.AddSingleton<MenuRunner>();

        var menuTypes = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(Menu).IsAssignableFrom(t));

        foreach (var type in menuTypes)
        {
            services.AddTransient(type);

            if (typeof(DemoMenu).IsAssignableFrom(type))
            {
                services.AddTransient(sp => (DemoMenu)sp.GetRequiredService(type));
            }
        }

        return services;
    }
}
