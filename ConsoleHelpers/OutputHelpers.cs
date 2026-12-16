using System.Text;

namespace ConsoleHelpers;

/// <summary>
/// Builds boxed, formatted strings for console output. These methods return strings; they don't print anything.
/// </summary>
/// <remarks>
/// Every line is exactly lineLength characters wide, as long as the text fits.
/// Text that is too long is not wrapped, so it pushes the right border out.
/// </remarks>
public static class OutputHelpers
{
    /// <summary>
    /// Puts one message in a box. A '*' border uses '*' on the sides; any other border uses '|'.
    /// </summary>
    /// <example>
    /// <code>
    /// *******************************
    /// * SOME STRING HERE            *
    /// *******************************
    /// or
    /// -------------------------------
    /// | SOME STRING HERE            |
    /// -------------------------------
    /// </code>
    /// </example>
    public static string BoxedMessage(string message, char borderChar, int lineLength = 80)
    {
        List<string> items = new List<string>();
        items.Add(message);
        return BoxedList(items, borderChar, lineLength);
    }

    /// <summary>
    /// Puts a list in one box, one item per line.
    /// </summary>
    /// <example>
    /// <code>
    /// *******************************
    /// * SOME STRING HERE            *
    /// * SOME STRING HERE            *
    /// *******************************
    /// </code>
    /// </example>
    public static string BoxedList(List<string> items, char borderChar, int lineLength = 80)
    {
        string border = new string(borderChar, lineLength);

        // '*' borders use '*' on the sides; any other border uses '|'
        char side = '|';
        if (borderChar == '*')
        {
            side = '*';
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine(border);
        foreach (string item in items)
        {
            sb.AppendLine(ContentLine(item, side, lineLength));
        }
        sb.AppendLine(border);
        return sb.ToString();
    }

    /// <summary>
    /// Puts a title in a box, then the message between dashed lines.
    /// </summary>
    /// <example>
    /// <code>
    /// *******************************
    /// * Header goes here            *
    /// *******************************
    /// *-----------------------------*
    /// * SOME STRING HERE            *
    /// *-----------------------------*
    /// *******************************
    /// </code>
    /// </example>
    public static string BoxedMessageWithTitle(string title, string message, int lineLength = 80)
    {
        string dashes = DashSeparator(lineLength);
        string stars = new string('*', lineLength);

        StringBuilder sb = new StringBuilder();
        sb.Append(BoxedMessage(title, '*', lineLength));
        sb.AppendLine(dashes);
        sb.AppendLine(ContentLine(message, '*', lineLength));
        sb.AppendLine(dashes);
        sb.AppendLine(stars);
        return sb.ToString();
    }

    /// <summary>
    /// Puts a title in a box, then each array item, separated by dashed lines.
    /// </summary>
    /// <example>
    /// <code>
    /// *******************************
    /// * Header goes here            *
    /// *******************************
    /// * SOME STRING HERE            *
    /// *-----------------------------*
    /// * SOME STRING HERE            *
    /// *******************************
    /// </code>
    /// </example>
    public static string BoxedArrayWithTitle(string title, string[] items, int lineLength = 80)
    {
        List<string> itemList = new List<string>(items);
        return BoxedListWithTitle(title, itemList, lineLength);
    }

    /// <summary>
    /// Puts a title in a box, then each list item, separated by dashed lines.
    /// </summary>
    /// <example>
    /// <code>
    /// *******************************
    /// * Header goes here            *
    /// *******************************
    /// * SOME STRING HERE            *
    /// *-----------------------------*
    /// * SOME STRING HERE            *
    /// *******************************
    /// </code>
    /// </example>
    public static string BoxedListWithTitle(string title, List<string> items, int lineLength = 80)
    {
        string dashes = DashSeparator(lineLength);
        string stars = new string('*', lineLength);

        StringBuilder sb = new StringBuilder();
        sb.Append(BoxedMessage(title, '*', lineLength));
        for (int i = 0; i < items.Count; i++)
        {
            // dashes go between items, not before the first one
            if (i > 0)
            {
                sb.AppendLine(dashes);
            }
            sb.AppendLine(ContentLine(items[i], '*', lineLength));
        }
        sb.AppendLine(stars);
        return sb.ToString();
    }

    // Builds "* content          *" padded to exactly lineLength (when the content fits).
    private static string ContentLine(string content, char side, int lineLength)
    {
        string paddedContent = (" " + content).PadRight(lineLength - 2);
        return side + paddedContent + side;
    }

    // Builds "*----------------*"
    private static string DashSeparator(int lineLength)
    {
        return "*" + new string('-', lineLength - 2) + "*";
    }
}
