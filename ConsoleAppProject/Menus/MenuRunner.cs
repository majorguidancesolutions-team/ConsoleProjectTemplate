using ConsoleAppProject.Configuration;
using ConsoleHelpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject.Menus;

/// <summary>
/// Displays menus and runs the chosen items until the user picks Exit (top level) or Back (submenus).
/// </summary>
public sealed class MenuRunner
{
    private readonly AppOptions _options;
    private readonly ILogger<MenuRunner> _logger;

    public MenuRunner(IOptions<AppOptions> options, ILogger<MenuRunner> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public Task RunAsync(Menu menu) => RunAsync(menu, isRoot: true);

    private async Task RunAsync(Menu menu, bool isRoot)
    {
        while (true)
        {
            var items = menu.GetItems().ToList();
            var labels = items.Select(i => i.Label).Append(isRoot ? "Exit" : "Back").ToList();

            ClearScreen();
            var menuText = MenuGenerator.GenerateMenu(menu.Title, menu.Prompt, labels, _options.LineLength);
            var choice = InputHelpers.GetInputAsInt(menuText, min: 1, max: labels.Count);

            if (choice == labels.Count)
            {
                return;
            }

            var item = items[choice - 1];
            if (item.Submenu is not null)
            {
                await RunAsync(item.Submenu, isRoot: false);
                continue;
            }

            await RunItemAsync(menu, item);
            InputHelpers.WaitForUserInput();
        }
    }

    private async Task RunItemAsync(Menu menu, MenuItem item)
    {
        _logger.LogDebug("Running {Menu} > {Item}", menu.Title, item.Label);
        try
        {
            await item.Action!();
        }
        catch (Exception ex) when (ex is not EndOfStreamException)
        {
            // A failing demo shouldn't take down the whole app.
            _logger.LogError(ex, "{Menu} > {Item} failed", menu.Title, item.Label);
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static void ClearScreen()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // No real console attached (e.g. some IDE output windows).
        }
    }
}
