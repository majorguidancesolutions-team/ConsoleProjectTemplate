namespace ConsoleAppProject.Menus;

/// <summary>
/// A screen of choices. Menus only describe their items; <see cref="MenuRunner"/> displays them,
/// reads the user's choice, runs it, and adds the Back/Exit option automatically.
/// </summary>
/// <remarks>
/// Every concrete subclass is registered with DI automatically, so it can take constructor dependencies
/// and can itself be injected into another menu to be used as a submenu.
/// </remarks>
public abstract class Menu
{
    public abstract string Title { get; }

    public virtual string Prompt => "Please select an option";

    /// <summary>Called each time the menu is displayed, so items may change between visits.</summary>
    public abstract IEnumerable<MenuItem> GetItems();
}

/// <summary>
/// A top-level demo. Every concrete <see cref="DemoMenu"/> appears on the main menu automatically.
/// </summary>
public abstract class DemoMenu : Menu
{
    /// <summary>Sort order on the main menu (lower first, then by title).</summary>
    public virtual int Order => 0;
}
