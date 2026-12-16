using System.Text;

namespace ConsoleHelpers;

/// <summary>
/// Builds boxed, formatted strings for console output. Methods return strings; they never write to the console.
/// </summary>
/// <remarks>
/// Every line produced is exactly <c>lineLength</c> characters wide, as long as the content fits.
/// Content longer than <c>lineLength - 3</c> characters is not wrapped and will push the right border out.
/// </remarks>
public static class OutputHelpers
{
    /// <summary>
    /// Wraps a single message in a box. A <c>*</c> border uses <c>*</c> on the sides; any other border uses <c>|</c>.
    /// </summary>
    /// <example>
    /// <code>
    /// ********************
    /// * SOME STRING HERE *
    /// ********************
    /// </code>
    /// </example>
    public static string BoxedMessage(string message, char borderChar, int lineLength = 80)
        => BoxedList([message], borderChar, lineLength);

    /// <summary>
    /// Wraps a list of strings in a single box, one item per line.
    /// </summary>
    /// <example>
    /// <code>
    /// ********************
    /// * FIRST ITEM       *
    /// * SECOND ITEM      *
    /// ********************
    /// </code>
    /// </example>
    public static string BoxedList(List<string> items, char borderChar, int lineLength = 80)
    {
        var border = new string(borderChar, lineLength);
        var side = borderChar == '*' ? '*' : '|';

        var sb = new StringBuilder();
        sb.AppendLine(border);
        foreach (var item in items)
        {
            sb.AppendLine(ContentLine(item, side, lineLength));
        }
        sb.AppendLine(border);
        return sb.ToString();
    }

    /// <summary>
    /// Renders a title box followed by the message between dashed separators.
    /// </summary>
    /// <example>
    /// <code>
    /// ********************
    /// * TITLE            *
    /// ********************
    /// *------------------*
    /// * SOME STRING HERE *
    /// *------------------*
    /// ********************
    /// </code>
    /// </example>
    public static string BoxedMessageWithTitle(string title, string message, int lineLength = 80)
    {
        var dashes = DashSeparator(lineLength);

        var sb = new StringBuilder();
        sb.Append(BoxedMessage(title, '*', lineLength));
        sb.AppendLine(dashes);
        sb.AppendLine(ContentLine(message, '*', lineLength));
        sb.AppendLine(dashes);
        sb.AppendLine(new string('*', lineLength));
        return sb.ToString();
    }

    /// <summary>
    /// Renders a title box followed by each item on its own line, separated by dashed lines.
    /// </summary>
    /// <example>
    /// <code>
    /// ********************
    /// * TITLE            *
    /// ********************
    /// * FIRST ITEM       *
    /// *------------------*
    /// * SECOND ITEM      *
    /// ********************
    /// </code>
    /// </example>
    public static string BoxedArrayWithTitle(string title, string[] items, int lineLength = 80)
        => BoxedItemsWithTitle(title, items, lineLength);

    /// <inheritdoc cref="BoxedArrayWithTitle"/>
    public static string BoxedListWithTitle(string title, List<string> items, int lineLength = 80)
        => BoxedItemsWithTitle(title, items, lineLength);

    private static string BoxedItemsWithTitle(string title, IReadOnlyList<string> items, int lineLength)
    {
        var dashes = DashSeparator(lineLength);

        var sb = new StringBuilder();
        sb.Append(BoxedMessage(title, '*', lineLength));
        for (var i = 0; i < items.Count; i++)
        {
            if (i > 0)
            {
                sb.AppendLine(dashes);
            }
            sb.AppendLine(ContentLine(items[i], '*', lineLength));
        }
        sb.AppendLine(new string('*', lineLength));
        return sb.ToString();
    }

    // "* content          *" padded to exactly lineLength (when the content fits).
    private static string ContentLine(string content, char side, int lineLength)
        => $"{side}{$" {content}".PadRight(lineLength - 2)}{side}";

    private static string DashSeparator(int lineLength) => $"*{new string('-', lineLength - 2)}*";
}
