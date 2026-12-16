namespace ConsoleAppProject.Configuration;

/// <summary>
/// General application settings, bound from the "App" configuration section.
/// </summary>
public sealed class AppOptions
{
    public const string SectionName = "App";

    /// <summary>Display name shown in the banner and main menu.</summary>
    public string Name { get; set; } = "Console Project Template";

    /// <summary>Width used for menus and boxed output.</summary>
    public int LineLength { get; set; } = 40;

    /// <summary>Show the environment/logging banner at startup and wait for Enter.</summary>
    public bool ShowStartupBanner { get; set; } = true;
}
