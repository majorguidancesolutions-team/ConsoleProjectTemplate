namespace ConsoleAppProject.Menus;

/// <summary>
/// A screen of choices. A menu only lists its items; the <see cref="MenuRunner"/> displays them,
/// reads the user's choice, runs it, and adds the Back/Exit option for you.
/// </summary>
/// <remarks>
/// Every menu class is registered with dependency injection automatically, so a menu can take
/// other classes in its constructor, including another menu to use as a submenu.
/// </remarks>
public abstract class Menu
{
    /// <summary>The heading shown at the top of the menu.</summary>
    public abstract string Title { get; }

    /// <summary>The instruction shown under the heading.</summary>
    public virtual string Prompt
    {
        get
        {
            return "Please select an option";
        }
    }

    /// <summary>Returns the choices to show. Called every time the menu is displayed.</summary>
    public abstract List<MenuItem> GetItems();
}
