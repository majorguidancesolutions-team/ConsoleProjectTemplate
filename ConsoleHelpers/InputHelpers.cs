using System.Globalization;
using System.Numerics;

namespace ConsoleHelpers;

/// <summary>
/// Prompts the user for typed, validated input. Every method re-prompts until the input is valid.
/// </summary>
/// <remarks>
/// If the input stream ends (for example, redirected input runs out) an <see cref="EndOfStreamException"/>
/// is thrown instead of looping forever.
/// </remarks>
public static class InputHelpers
{
    /// <summary>
    /// Gets a double from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="min">Inclusive minimum value [defaults to double.MinValue].</param>
    /// <param name="max">Inclusive maximum value [defaults to double.MaxValue].</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns>A valid double in the range.</returns>
    public static double GetInputAsDouble(string prompt,
                                          double min = double.MinValue,
                                          double max = double.MaxValue,
                                          bool confirm = false)
        => GetInputAsNumber(prompt, min, max, confirm, "Please enter a valid number");

    /// <summary>
    /// Gets an integer from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="min">Inclusive minimum value [defaults to int.MinValue].</param>
    /// <param name="max">Inclusive maximum value [defaults to int.MaxValue].</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns>A valid integer in the range.</returns>
    public static int GetInputAsInt(string prompt,
                                    int min = int.MinValue,
                                    int max = int.MaxValue,
                                    bool confirm = false)
        => GetInputAsNumber(prompt, min, max, confirm, "Please enter a valid integer");

    /// <summary>
    /// Gets a yes/no answer from the user. Any input starting with "y" or "n" (case-insensitive) is accepted.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns><c>true</c> for yes, <c>false</c> for no.</returns>
    public static bool GetInputAsBool(string prompt, bool confirm = false)
    {
        while (true)
        {
            var input = ReadLine($"{prompt} (Y/N)").Trim();

            bool? answer = input.StartsWith('y') || input.StartsWith('Y') ? true
                         : input.StartsWith('n') || input.StartsWith('N') ? false
                         : null;

            if (answer is null)
            {
                Console.WriteLine("Please enter Y or N");
                continue;
            }

            if (!confirm || Confirm(input))
            {
                return answer.Value;
            }
        }
    }

    /// <summary>
    /// Gets a string from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <param name="allowEmpty">Allow empty or whitespace input [defaults to true].</param>
    /// <returns>The string the user entered (and confirmed, if requested).</returns>
    public static string GetInputAsString(string prompt, bool confirm = false, bool allowEmpty = true)
    {
        while (true)
        {
            var input = ReadLine(prompt);

            if (!allowEmpty && string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (!confirm || Confirm(input))
            {
                return input;
            }
        }
    }

    /// <summary>
    /// Pauses until the user presses Enter.
    /// </summary>
    /// <remarks>
    /// Uses <see cref="Console.ReadLine"/> rather than <see cref="Console.ReadKey()"/> so it also works with
    /// redirected input (tests, piped scripts). Reaching end of input simply continues.
    /// </remarks>
    public static void WaitForUserInput(string message = "Press Enter to continue...")
    {
        Console.WriteLine(message);
        Console.ReadLine();
    }

    private static T GetInputAsNumber<T>(string prompt, T min, T max, bool confirm, string invalidMessage)
        where T : INumber<T>
    {
        while (true)
        {
            var input = ReadLine(prompt);

            if (!T.TryParse(input, CultureInfo.CurrentCulture, out var result))
            {
                Console.WriteLine(invalidMessage);
                continue;
            }

            if (result < min || result > max)
            {
                Console.WriteLine($"Please enter a value between {min} and {max}");
                continue;
            }

            if (!confirm || Confirm(result))
            {
                return result;
            }
        }
    }

    private static bool Confirm(object? value) => GetInputAsBool($"You entered {value}, is this correct?");

    private static string ReadLine(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine()
            ?? throw new EndOfStreamException("Console input ended before a valid value was entered.");
    }
}
