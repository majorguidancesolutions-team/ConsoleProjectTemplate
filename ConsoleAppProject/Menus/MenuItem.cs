namespace ConsoleAppProject.Menus;

/// <summary>
/// One choice on a menu. A menu item does exactly one of these things when chosen:
/// runs a method, runs an async method, or opens a submenu.
/// </summary>
public class MenuItem
{
    /// <summary>
    /// A choice that runs a method. Pass the method name without parentheses,
    /// for example <c>new MenuItem("Say hello", SayHello)</c>.
    /// </summary>
    public MenuItem(string label, Action methodToRun)
    {
        Label = label;
        MethodToRun = methodToRun;
    }

    /// <summary>
    /// A choice that runs an async method (one that returns <see cref="Task"/>).
    /// </summary>
    public MenuItem(string label, Func<Task> asyncMethodToRun)
    {
        Label = label;
        AsyncMethodToRun = asyncMethodToRun;
    }

    /// <summary>
    /// A choice that opens another menu. The submenu's title is used as the label.
    /// </summary>
    public MenuItem(Menu submenu)
    {
        Label = submenu.Title;
        Submenu = submenu;
    }

    /// <summary>The text shown on the menu.</summary>
    public string Label { get; }

    /// <summary>The method to run, or null if this item does something else.</summary>
    public Action? MethodToRun { get; }

    /// <summary>The async method to run, or null if this item does something else.</summary>
    public Func<Task>? AsyncMethodToRun { get; }

    /// <summary>The menu to open, or null if this item does something else.</summary>
    public Menu? Submenu { get; }
}
