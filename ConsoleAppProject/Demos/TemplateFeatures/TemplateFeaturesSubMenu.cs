using ConsoleAppProject.Menus;

namespace ConsoleAppProject.Demos.TemplateFeatures;

/// <summary>
/// A nested menu. To link to it, take it in the parent menu's constructor and add
/// <c>new MenuItem(subMenu)</c> to the parent's items. "Back" is added automatically.
/// </summary>
public class TemplateFeaturesSubMenu : Menu
{
    public override string Title
    {
        get
        {
            return "Nested Submenu";
        }
    }

    public override List<MenuItem> GetItems()
    {
        List<MenuItem> items = new List<MenuItem>();
        items.Add(new MenuItem("Say hello", SayHello));
        return items;
    }

    private void SayHello()
    {
        Console.WriteLine("Hello from a submenu!");
    }
}
