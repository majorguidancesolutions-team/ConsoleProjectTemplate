using ConsoleAppProject.Menus;

namespace ConsoleAppProject.Demos.ConsoleHelpersDemo;

public class ConsoleHelpersDemoMenu : DemoMenu
{
    private readonly ConsoleHelpersDemo _demo;

    public ConsoleHelpersDemoMenu(ConsoleHelpersDemo demo)
    {
        _demo = demo;
    }

    public override string Title
    {
        get
        {
            return "Console Helpers";
        }
    }

    public override int Order
    {
        get
        {
            return 1;
        }
    }

    public override List<MenuItem> GetItems()
    {
        // Pass the method name without parentheses: the menu calls it when the user picks that option.
        List<MenuItem> items = new List<MenuItem>();
        items.Add(new MenuItem("Show Formatted Messages", _demo.ShowFormattedMessages));
        items.Add(new MenuItem("Show Input Helpers", _demo.ShowInputHelpers));
        return items;
    }
}
