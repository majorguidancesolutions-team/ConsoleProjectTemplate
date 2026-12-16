using ConsoleAppProject.Menus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ConsoleAppProject.Demos.TemplateFeatures;

/// <summary>
/// Shows each thing a demo menu can do. Copy this folder as the starting point for a new demo.
/// </summary>
public sealed class TemplateFeaturesDemoMenu : DemoMenu
{
    private readonly TemplateFeaturesSubMenu _subMenu;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TemplateFeaturesDemoMenu> _logger;

    public TemplateFeaturesDemoMenu(TemplateFeaturesSubMenu subMenu,
                                    IConfiguration configuration,
                                    ILogger<TemplateFeaturesDemoMenu> logger)
    {
        _subMenu = subMenu;
        _configuration = configuration;
        _logger = logger;
    }

    public override string Title => "Template Features";

    public override int Order => 100;

    public override IEnumerable<MenuItem> GetItems() =>
    [
        new("Run an async operation", RunAsyncOperation),
        new("Read a configuration value", ReadConfiguration),
        new("Write a log entry", WriteLogEntry),
        new("Throw an exception (handled by the menu)", () => throw new InvalidOperationException("Something went wrong in this demo.")),
        new(_subMenu),
    ];

    private static async Task RunAsyncOperation()
    {
        Console.Write("Working");
        for (var i = 0; i < 5; i++)
        {
            await Task.Delay(200);
            Console.Write('.');
        }
        Console.WriteLine(" done!");
    }

    private void ReadConfiguration()
    {
        // Any key works, including user secrets and environment variables (App__Name=...).
        Console.WriteLine($"App:Name = {_configuration["App:Name"]}");
    }

    private void WriteLogEntry()
    {
        _logger.LogInformation("Template features demo wrote a log entry at {Time}", DateTimeOffset.Now);
        Console.WriteLine("Logged. Turn on AppLogging:ToFile or AppLogging:ToConsole to see it.");
    }
}

/// <summary>
/// A nested menu. Inject a <see cref="Menu"/> and wrap it in a <see cref="MenuItem"/> to link to it;
/// the runner adds "Back" automatically.
/// </summary>
public sealed class TemplateFeaturesSubMenu : Menu
{
    public override string Title => "Nested Submenu";

    public override IEnumerable<MenuItem> GetItems() =>
    [
        new("Say hello", () => Console.WriteLine("Hello from a submenu!")),
    ];
}
