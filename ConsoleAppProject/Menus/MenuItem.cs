namespace ConsoleAppProject.Menus;

/// <summary>
/// One menu choice: either an action to run or a submenu to open.
/// </summary>
public sealed class MenuItem
{
    /// <summary>Runs <paramref name="action"/>, then pauses so the user can read the output.</summary>
    public MenuItem(string label, Action action)
        : this(label, () => { action(); return Task.CompletedTask; })
    {
    }

    /// <summary>Awaits <paramref name="action"/>, then pauses so the user can read the output.</summary>
    public MenuItem(string label, Func<Task> action)
    {
        Label = label;
        Action = action;
    }

    /// <summary>Opens <paramref name="submenu"/>, using its title as the label unless one is given.</summary>
    public MenuItem(Menu submenu, string? label = null)
    {
        Label = label ?? submenu.Title;
        Submenu = submenu;
    }

    public string Label { get; }

    public Func<Task>? Action { get; }

    public Menu? Submenu { get; }
}
