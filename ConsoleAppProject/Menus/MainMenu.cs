namespace ConsoleAppProject.Menus;

/// <summary>
/// The top-level menu: one entry per registered <see cref="DemoMenu"/>. You shouldn't need to edit this.
/// </summary>
public sealed class MainMenu : Menu
{
    private readonly IEnumerable<DemoMenu> _demos;

    public MainMenu(IEnumerable<DemoMenu> demos)
    {
        _demos = demos;
    }

    public override string Title => "Main Menu";

    public override IEnumerable<MenuItem> GetItems() =>
        _demos.OrderBy(d => d.Order)
             .ThenBy(d => d.Title, StringComparer.OrdinalIgnoreCase)
             .Select(d => new MenuItem(d));
}
