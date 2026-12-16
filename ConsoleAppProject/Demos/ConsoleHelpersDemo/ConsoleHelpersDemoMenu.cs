using ConsoleAppProject.Menus;

namespace ConsoleAppProject.Demos.ConsoleHelpersDemo;

public sealed class ConsoleHelpersDemoMenu(ConsoleHelpersDemo demo) : DemoMenu
{
    public override string Title => "Console Helpers";

    public override int Order => 1;

    public override IEnumerable<MenuItem> GetItems() =>
    [
        new("Show Formatted Messages", demo.ShowFormattedMessages),
        new("Show Input Helpers", demo.ShowInputHelpers),
    ];
}
