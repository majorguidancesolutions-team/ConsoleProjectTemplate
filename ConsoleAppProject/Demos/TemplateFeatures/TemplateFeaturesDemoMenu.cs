using ConsoleAppProject.Menus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ConsoleAppProject.Demos.TemplateFeatures;

/// <summary>
/// Shows each thing a demo menu can do. Copy this folder as the starting point for a new demo.
/// </summary>
public class TemplateFeaturesDemoMenu : DemoMenu
{
    private readonly TemplateFeaturesSubMenu _subMenu;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TemplateFeaturesDemoMenu> _logger;

    // Ask for anything you need in the constructor; dependency injection provides it.
    public TemplateFeaturesDemoMenu(TemplateFeaturesSubMenu subMenu,
                                    IConfiguration configuration,
                                    ILogger<TemplateFeaturesDemoMenu> logger)
    {
        _subMenu = subMenu;
        _configuration = configuration;
        _logger = logger;
    }

    public override string Title
    {
        get
        {
            return "Template Features";
        }
    }

    public override int Order
    {
        get
        {
            return 100;
        }
    }

    public override List<MenuItem> GetItems()
    {
        List<MenuItem> items = new List<MenuItem>();
        items.Add(new MenuItem("Run an async operation", RunAsyncOperation));
        items.Add(new MenuItem("Read a configuration value", ReadConfiguration));
        items.Add(new MenuItem("Write a log entry", WriteLogEntry));
        items.Add(new MenuItem("Throw an exception (handled by the menu)", ThrowAnException));
        items.Add(new MenuItem(_subMenu));
        return items;
    }

    private async Task RunAsyncOperation()
    {
        Console.Write("Working");
        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(200);
            Console.Write('.');
        }
        Console.WriteLine(" done!");
    }

    private void ReadConfiguration()
    {
        // Any setting works this way, including user secrets and environment variables (App__Name=...).
        string? appName = _configuration["App:Name"];
        Console.WriteLine($"App:Name = {appName}");
    }

    private void WriteLogEntry()
    {
        _logger.LogInformation("Template features demo wrote a log entry at {Time}", DateTime.Now);
        Console.WriteLine("Logged. Turn on AppLogging:ToFile or AppLogging:ToConsole to see it.");
    }

    private void ThrowAnException()
    {
        // The menu catches this, shows the message, and keeps running.
        throw new InvalidOperationException("Something went wrong in this demo.");
    }
}
