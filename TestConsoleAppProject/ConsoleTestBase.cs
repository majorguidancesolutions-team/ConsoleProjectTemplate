namespace TestConsoleAppProject;

/// <summary>
/// Redirects the console during a test: give it input with SetInput, and check what was printed with Output.
/// Classes that inherit from this must be marked [Collection(ConsoleCollection.Name)].
/// </summary>
public abstract class ConsoleTestBase : IDisposable
{
    private readonly TextReader _originalIn;
    private readonly TextWriter _originalOut;
    private readonly StringWriter _output;

    protected ConsoleTestBase()
    {
        _originalIn = Console.In;
        _originalOut = Console.Out;
        _output = new StringWriter();
        Console.SetOut(_output);
    }

    /// <summary>Everything written to the console so far.</summary>
    protected string Output
    {
        get
        {
            return _output.ToString();
        }
    }

    /// <summary>
    /// Sets what the user "types". Each argument is one line, for example SetInput("1", "", "2").
    /// </summary>
    protected static void SetInput(params string[] lines)
    {
        string allInput = string.Join(Environment.NewLine, lines);
        Console.SetIn(new StringReader(allInput));
    }

    public void Dispose()
    {
        Console.SetIn(_originalIn);
        Console.SetOut(_originalOut);
        GC.SuppressFinalize(this);
    }
}
