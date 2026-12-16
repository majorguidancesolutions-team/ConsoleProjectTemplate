using ConsoleAppProject.Configuration;
using ConsoleHelpers;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject.Demos.ConsoleHelpersDemo;

public class ConsoleHelpersDemo
{
    private readonly int _lineLength;

    public ConsoleHelpersDemo(IOptions<AppOptions> options)
    {
        _lineLength = options.Value.LineLength;
    }

    public void ShowFormattedMessages()
    {
        string name = InputHelpers.GetInputAsString("What is your name?");
        Console.WriteLine(OutputHelpers.BoxedMessage(name, '*'));
        Console.WriteLine(OutputHelpers.BoxedMessage(name, '-'));

        // Messages longer than the box are not wrapped: this one pushes the right border out.
        string tooLong = "Learning C# is like discovering a secret superpower. Each class, method, and interface unlocks new worlds. Stick with it, have fun, and watch your coding skills level up!";
        Console.WriteLine(OutputHelpers.BoxedMessage(tooLong, '-'));

        Console.WriteLine(new string('~', _lineLength));
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Welcome", name));

        List<string> thingsToTry = new List<string>();
        thingsToTry.Add("Boxed messages");
        thingsToTry.Add("Titled boxes");
        thingsToTry.Add("Lists");
        Console.WriteLine(OutputHelpers.BoxedListWithTitle("Things to try", thingsToTry, _lineLength));
    }

    public void ShowInputHelpers()
    {
        double constant = InputHelpers.GetInputAsDouble("Please enter your favorite constant", 0, 100, true);
        Console.WriteLine($"You entered {constant}");

        int guess = InputHelpers.GetInputAsInt("Guess a number between 1 and 7", 1, 7, true);
        Console.WriteLine($"You guessed {guess}");

        bool keepGoing = InputHelpers.GetInputAsBool("Would you like to continue?", true);
        if (keepGoing)
        {
            Console.WriteLine("Continue: yes");
        }
        else
        {
            Console.WriteLine("Continue: no");
        }

        bool isBest = InputHelpers.GetInputAsBool("Is C# the best language?");
        if (isBest)
        {
            Console.WriteLine("C# is the best: yes");
        }
        else
        {
            Console.WriteLine("C# is the best: no");
        }

        string name = InputHelpers.GetInputAsString("What is your name?", false, false);
        Console.WriteLine($"Hello {name}!");

        string confirmedName = InputHelpers.GetInputAsString("Enter your name again", true);
        Console.WriteLine($"Hello again {confirmedName}!");
    }
}
