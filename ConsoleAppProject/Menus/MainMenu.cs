namespace ConsoleAppProject.Menus;

/// <summary>
/// The top-level menu. It shows one choice for every <see cref="DemoMenu"/> in the project,
/// so you don't need to edit this file when you add a demo.
/// </summary>
public class MainMenu : Menu
{
    private readonly List<DemoMenu> _demos;

    public MainMenu(IEnumerable<DemoMenu> demos)
    {
        _demos = new List<DemoMenu>(demos);
        _demos.Sort(CompareDemos);
    }

    public override string Title
    {
        get
        {
            return "Main Menu";
        }
    }

    public override List<MenuItem> GetItems()
    {
        List<MenuItem> items = new List<MenuItem>();
        foreach (DemoMenu demo in _demos)
        {
            items.Add(new MenuItem(demo));
        }
        return items;
    }

    // Sorts by Order first, then alphabetically by Title.
    private static int CompareDemos(DemoMenu first, DemoMenu second)
    {
        int result = first.Order.CompareTo(second.Order);
        if (result == 0)
        {
            result = string.Compare(first.Title, second.Title, StringComparison.OrdinalIgnoreCase);
        }
        return result;
    }
}
