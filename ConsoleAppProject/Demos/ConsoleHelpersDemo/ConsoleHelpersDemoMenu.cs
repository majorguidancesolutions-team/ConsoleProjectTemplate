using ConsoleAppProject.Menus;

namespace ConsoleAppProject.Demos.ConsoleHelpersDemo;

public sealed class ConsoleHelpersDemoMenu : DemoMenu
{
    private readonly ConsoleHelpersDemo _demo;

    public ConsoleHelpersDemoMenu(ConsoleHelpersDemo demo)
    {
        _demo = demo;
    }

    public override string Title => "Console Helpers";

    public override int Order => 1;

    public override IEnumerable<MenuItem> GetItems() =>
    [
        new("Show Formatted Messages", _demo.ShowFormattedMessages),
        new("Show Input Helpers", _demo.ShowInputHelpers),
    ];
}
