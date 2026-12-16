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
    public static string GenerateMenu(string header, string prompt, List<string> options, int lineLength)
    {
        string stars = new string('*', lineLength);
        string dashes = new string('-', lineLength);

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(stars);
        sb.AppendLine(header);
        sb.AppendLine(stars);
        sb.AppendLine($"* {prompt}");
        sb.AppendLine(dashes);
        for (int i = 0; i < options.Count; i++)
        {
            int optionNumber = i + 1;
            sb.AppendLine($"{optionNumber}] {options[i]}");
        }
        sb.AppendLine(stars);
        return sb.ToString();
    }
}
