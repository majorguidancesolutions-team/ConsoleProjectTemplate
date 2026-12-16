namespace TestConsoleAppProject;

/// <summary>
/// Redirects the console for the duration of a test: feed input with <see cref="SetInput"/>,
/// inspect what was written with <see cref="Output"/>.
/// Subclasses must be marked <c>[Collection(ConsoleCollection.Name)]</c>.
/// </summary>
public abstract class ConsoleTestBase : IDisposable
{
    private readonly TextReader _originalIn = Console.In;
    private readonly TextWriter _originalOut = Console.Out;
    private readonly StringWriter _output = new();

    protected ConsoleTestBase() => Console.SetOut(_output);

    protected string Output => _output.ToString();

    protected static void SetInput(params string[] lines) =>
        Console.SetIn(new StringReader(string.Join(Environment.NewLine, lines)));

    public void Dispose()
    {
        Console.SetIn(_originalIn);
        Console.SetOut(_originalOut);
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Console.In/Out are process-wide, so tests that redirect them must never run alongside other tests.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ConsoleCollection
{
    public const string Name = "Console";
}
