using ConsoleAppProject.Menus;

namespace TestConsoleAppProject;

/// <summary>
/// A simple menu for tests: you choose its title and items.
/// </summary>
public class TestMenu : Menu
{
    private readonly string _title;
    private readonly List<MenuItem> _items;

    public TestMenu(string title, List<MenuItem> items)
    {
        _title = title;
        _items = items;
    }

    public override string Title
    {
        get
        {
            return _title;
        }
    }

    public override List<MenuItem> GetItems()
    {
        return _items;
    }
}
