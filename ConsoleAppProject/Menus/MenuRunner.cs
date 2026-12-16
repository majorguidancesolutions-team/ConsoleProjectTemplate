using ConsoleAppProject.Configuration;
using ConsoleHelpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject.Menus;

/// <summary>
/// Displays a menu and runs the chosen items until the user picks Exit (main menu) or Back (submenus).
/// </summary>
public class MenuRunner
{
    private readonly AppOptions _options;
    private readonly ILogger<MenuRunner> _logger;

    public MenuRunner(IOptions<AppOptions> options, ILogger<MenuRunner> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Shows <paramref name="menu"/> as the top-level menu, with "Exit" as the last option.
    /// </summary>
    public async Task RunAsync(Menu menu)
    {
        await ShowMenuAsync(menu, "Exit");
    }

    private async Task ShowMenuAsync(Menu menu, string lastOptionLabel)
    {
        bool keepGoing = true;
        while (keepGoing)
        {
            List<MenuItem> items = menu.GetItems();

            // Build the list of labels, then add Exit/Back as the last option.
            List<string> labels = new List<string>();
            foreach (MenuItem item in items)
            {
                labels.Add(item.Label);
            }
            labels.Add(lastOptionLabel);

            ClearScreen();
            string menuText = MenuGenerator.GenerateMenu(menu.Title, menu.Prompt, labels, _options.LineLength);
            int choice = InputHelpers.GetInputAsInt(menuText, min: 1, max: labels.Count);

            if (choice == labels.Count)
            {
                // The user picked Exit/Back.
                keepGoing = false;
            }
            else
            {
                MenuItem chosenItem = items[choice - 1];
                await RunItemAsync(menu, chosenItem);
            }
        }
    }

    private async Task RunItemAsync(Menu menu, MenuItem item)
    {
        if (item.Submenu != null)
        {
            // Submenus get "Back" instead of "Exit". No pause needed when coming back.
            await ShowMenuAsync(item.Submenu, "Back");
            return;
        }

        _logger.LogDebug("Running {Menu} > {Item}", menu.Title, item.Label);
        try
        {
            if (item.AsyncMethodToRun != null)
            {
                await item.AsyncMethodToRun();
            }
            else if (item.MethodToRun != null)
            {
                item.MethodToRun();
            }
        }
        catch (EndOfStreamException)
        {
            // Input has run out; let Application end the program.
            throw;
        }
        catch (Exception ex)
        {
            // A demo that fails shouldn't crash the whole app: report it and return to the menu.
            _logger.LogError(ex, "{Menu} > {Item} failed", menu.Title, item.Label);
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        InputHelpers.WaitForUserInput();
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
            // Some windows (for example, certain IDE output panes) can't be cleared. Just keep going.
        }
    }
}
