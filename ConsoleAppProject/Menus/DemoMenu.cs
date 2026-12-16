namespace ConsoleAppProject.Menus;

/// <summary>
/// A top-level demo. Every class that inherits from <see cref="DemoMenu"/> appears on the main menu automatically.
/// </summary>
public abstract class DemoMenu : Menu
{
    /// <summary>Position on the main menu: lower numbers come first, then demos are sorted by title.</summary>
    public virtual int Order
    {
        get
        {
            return 0;
        }
    }
}
