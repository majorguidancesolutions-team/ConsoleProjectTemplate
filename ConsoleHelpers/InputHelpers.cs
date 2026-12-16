namespace ConsoleHelpers;

/// <summary>
/// Asks the user for input and keeps asking until the input is valid.
/// </summary>
/// <remarks>
/// If the input runs out (for example, when input is piped in from a file) these methods throw an
/// <see cref="EndOfStreamException"/> instead of asking forever.
/// </remarks>
public static class InputHelpers
{
    /// <summary>
    /// Gets a double from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="min">Smallest value allowed [defaults to double.MinValue].</param>
    /// <param name="max">Largest value allowed [defaults to double.MaxValue].</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns>A valid double between min and max.</returns>
    public static double GetInputAsDouble(string prompt,
                                          double min = double.MinValue,
                                          double max = double.MaxValue,
                                          bool confirm = false)
    {
        while (true)
        {
            string input = ReadLine(prompt);

            double result;
            if (!double.TryParse(input, out result))
            {
                Console.WriteLine("Please enter a valid number");
                continue;
            }

            if (result < min || result > max)
            {
                Console.WriteLine($"Please enter a value between {min} and {max}");
                continue;
            }

            if (!confirm)
            {
                return result;
            }

            if (ConfirmInput(result.ToString()))
            {
                return result;
            }
        }
    }

    /// <summary>
    /// Gets an integer from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="min">Smallest value allowed [defaults to int.MinValue].</param>
    /// <param name="max">Largest value allowed [defaults to int.MaxValue].</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns>A valid integer between min and max.</returns>
    public static int GetInputAsInt(string prompt,
                                    int min = int.MinValue,
                                    int max = int.MaxValue,
                                    bool confirm = false)
    {
        while (true)
        {
            string input = ReadLine(prompt);

            int result;
            if (!int.TryParse(input, out result))
            {
                Console.WriteLine("Please enter a valid integer");
                continue;
            }

            if (result < min || result > max)
            {
                Console.WriteLine($"Please enter a value between {min} and {max}");
                continue;
            }

            if (!confirm)
            {
                return result;
            }

            if (ConfirmInput(result.ToString()))
            {
                return result;
            }
        }
    }

    /// <summary>
    /// Gets a yes/no answer from the user. Anything starting with "y" or "n" (upper or lower case) is accepted.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <returns>true for yes, false for no.</returns>
    public static bool GetInputAsBool(string prompt, bool confirm = false)
    {
        while (true)
        {
            string input = ReadLine($"{prompt} (Y/N)").Trim();

            bool saidYes = input.StartsWith("y", StringComparison.OrdinalIgnoreCase);
            bool saidNo = input.StartsWith("n", StringComparison.OrdinalIgnoreCase);

            if (!saidYes && !saidNo)
            {
                Console.WriteLine("Please enter Y or N");
                continue;
            }

            if (!confirm)
            {
                return saidYes;
            }

            if (ConfirmInput(input))
            {
                return saidYes;
            }
        }
    }

    /// <summary>
    /// Gets a string from the user.
    /// </summary>
    /// <param name="prompt">The question to ask the user.</param>
    /// <param name="confirm">Ask the user to confirm their input.</param>
    /// <param name="allowEmpty">Allow empty or blank input [defaults to true].</param>
    /// <returns>The string the user entered.</returns>
    public static string GetInputAsString(string prompt, bool confirm = false, bool allowEmpty = true)
    {
        while (true)
        {
            string input = ReadLine(prompt);

            if (!allowEmpty && string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                continue;
            }

            if (!confirm)
            {
                return input;
            }

            if (ConfirmInput(input))
            {
                return input;
            }
        }
    }

    /// <summary>
    /// Pauses until the user presses Enter.
    /// </summary>
    /// <remarks>
    /// Uses Console.ReadLine instead of Console.ReadKey so it also works when input is piped in (and in tests).
    /// </remarks>
    public static void WaitForUserInput()
    {
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    // Asks "You entered X, is this correct? (Y/N)" and returns the answer.
    private static bool ConfirmInput(string value)
    {
        return GetInputAsBool($"You entered {value}, is this correct?");
    }

    // Shows the prompt and reads one line. Throws if there is no more input, so callers never loop forever.
    private static string ReadLine(string prompt)
    {
        Console.WriteLine(prompt);
        string? input = Console.ReadLine();
        if (input == null)
        {
            throw new EndOfStreamException("Console input ended before a valid value was entered.");
        }
        return input;
    }
}
