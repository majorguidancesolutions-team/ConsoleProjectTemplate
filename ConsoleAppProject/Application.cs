using ConsoleAppProject.Configuration;
using ConsoleAppProject.Menus;
using ConsoleHelpers;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject;

public class Application
{
    private readonly MainMenu _mainMenu;
    private readonly MenuRunner _menuRunner;
    private readonly AppOptions _options;
    private readonly LoggingOptions _loggingOptions;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<Application> _logger;

    public Application(MainMenu mainMenu,
                       MenuRunner menuRunner,
                       IOptions<AppOptions> appOptions,
                       LoggingOptions loggingOptions,
                       IHostEnvironment environment,
                       ILogger<Application> logger)
    {
        _mainMenu = mainMenu;
        _menuRunner = menuRunner;
        _options = appOptions.Value;
        _loggingOptions = loggingOptions;
        _environment = environment;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("{AppName} starting in {Environment}", _options.Name, _environment.EnvironmentName);

        if (_options.ShowStartupBanner)
        {
            ShowBanner();
        }

        try
        {
            await _menuRunner.RunAsync(_mainMenu);
        }
        catch (EndOfStreamException)
        {
            // The input stream ran out (for example, piped input). Exit normally.
            _logger.LogWarning("Console input ended; exiting.");
        }

        Console.WriteLine($"Thank you for using {_options.Name}");
        _logger.LogInformation("{AppName} exiting", _options.Name);
    }

    private void ShowBanner()
    {
        string consoleLogging = "OFF";
        if (_loggingOptions.ToConsole)
        {
            consoleLogging = "ON";
        }

        string fileLogging = "OFF";
        if (_loggingOptions.ToFile)
        {
            fileLogging = _loggingOptions.FilePath;
        }

        List<string> lines = new List<string>();
        lines.Add($"Environment:     {_environment.EnvironmentName}");
        lines.Add($"Console logging: {consoleLogging}");
        lines.Add($"File logging:    {fileLogging}");

        int width = Math.Max(_options.LineLength, 60);
        Console.WriteLine(OutputHelpers.BoxedListWithTitle(_options.Name, lines, width));
        InputHelpers.WaitForUserInput();
    }
}
