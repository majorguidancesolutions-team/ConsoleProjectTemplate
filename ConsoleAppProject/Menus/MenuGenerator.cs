using System.Text;

namespace ConsoleAppProject.Menus;

public static class MenuGenerator
{
    /// <summary>
    /// Builds the text of a numbered menu.
    /// </summary>
    /// <example>
    /// <code>
    /// ****************************************
    /// Main Menu
    /// ****************************************
    /// * Please select an option
    /// ----------------------------------------
    /// 1] Console Helpers
    /// 2] Exit
    /// ****************************************
    /// </code>
    /// </example>
    public static string GenerateMenu(string header, string prompt, IReadOnlyList<string> options, int lineLength)
    {
        var stars = new string('*', lineLength);

        var sb = new StringBuilder();
        sb.AppendLine(stars);
        sb.AppendLine(header);
        sb.AppendLine(stars);
        sb.AppendLine($"* {prompt}");
        sb.AppendLine(new string('-', lineLength));
        for (var i = 0; i < options.Count; i++)
        {
            sb.AppendLine($"{i + 1}] {options[i]}");
        }
        sb.AppendLine(stars);
        return sb.ToString();
    }
}
