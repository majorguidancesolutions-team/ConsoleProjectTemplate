namespace TestConsoleAppProject;

/// <summary>
/// Console input and output are shared by the whole test run, so tests that redirect them
/// must not run at the same time as other tests.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public class ConsoleCollection
{
    public const string Name = "Console";
}
