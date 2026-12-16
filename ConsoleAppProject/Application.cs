using ConsoleAppProject.Configuration;
using ConsoleAppProject.Menus;
using ConsoleHelpers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject;

public sealed class Application(
    MainMenu mainMenu,
    MenuRunner menuRunner,
    IOptions<AppOptions> appOptions,
    LoggingOptions loggingOptions,
    IHostEnvironment environment,
    ILogger<Application> logger)
{
    private readonly AppOptions _options = appOptions.Value;

    public async Task RunAsync()
    {
        logger.LogInformation("{AppName} starting in {Environment}", _options.Name, environment.EnvironmentName);

        if (_options.ShowStartupBanner)
        {
            ShowBanner();
        }

        try
        {
            await menuRunner.RunAsync(mainMenu);
        }
        catch (EndOfStreamException)
        {
            logger.LogWarning("Console input ended; exiting.");
        }

        Console.WriteLine($"Thank you for using {_options.Name}");
        logger.LogInformation("{AppName} exiting", _options.Name);
    }

    private void ShowBanner()
    {
        var lines = new List<string>
        {
            $"Environment:     {environment.EnvironmentName}",
            $"Console logging: {(loggingOptions.ToConsole ? "ON" : "OFF")}",
            $"File logging:    {(loggingOptions.ToFile ? loggingOptions.FilePath : "OFF")}",
        };

        Console.WriteLine(OutputHelpers.BoxedListWithTitle(_options.Name, lines, Math.Max(_options.LineLength, 60)));
        InputHelpers.WaitForUserInput();
    }
}
