using ConsoleAppProject.Configuration;
using ConsoleHelpers;
using Microsoft.Extensions.Options;

namespace ConsoleAppProject.Demos.ConsoleHelpersDemo;

public sealed class ConsoleHelpersDemo
{
    private readonly int _lineLength;

    public ConsoleHelpersDemo(IOptions<AppOptions> options)
    {
        _lineLength = options.Value.LineLength;
    }

    public void ShowFormattedMessages()
    {
        var name = InputHelpers.GetInputAsString("What is your name?");
        Console.WriteLine(OutputHelpers.BoxedMessage(name, '*'));
        Console.WriteLine(OutputHelpers.BoxedMessage(name, '-'));

        // Messages longer than the box are not wrapped: this one pushes the right border out.
        var tooLong = "Learning C# is like discovering a secret superpower. Each class, method, and interface unlocks new worlds. Stick with it, have fun, and watch your coding skills level up!";
        Console.WriteLine(OutputHelpers.BoxedMessage(tooLong, '-'));

        Console.WriteLine(new string('~', _lineLength));
        Console.WriteLine(OutputHelpers.BoxedMessageWithTitle("Welcome", name));
        Console.WriteLine(OutputHelpers.BoxedListWithTitle("Things to try", ["Boxed messages", "Titled boxes", "Lists"], _lineLength));
    }

    public void ShowInputHelpers()
    {
        var constant = InputHelpers.GetInputAsDouble("Please enter your favorite constant", min: 0, max: 100, confirm: true);
        Console.WriteLine($"You entered {constant}");

        var guess = InputHelpers.GetInputAsInt("Guess a number between 1 and 7", min: 1, max: 7, confirm: true);
        Console.WriteLine($"You guessed {guess}");

        var keepGoing = InputHelpers.GetInputAsBool("Would you like to continue?", confirm: true);
        Console.WriteLine($"Continue: {(keepGoing ? "yes" : "no")}");

        var best = InputHelpers.GetInputAsBool("Is C# the best language?");
        Console.WriteLine($"C# is the best: {(best ? "yes" : "no")}");

        var name = InputHelpers.GetInputAsString("What is your name?", allowEmpty: false);
        Console.WriteLine($"Hello {name}!");

        var confirmedName = InputHelpers.GetInputAsString("Enter your name again", confirm: true);
        Console.WriteLine($"Hello again {confirmedName}!");
    }
}
