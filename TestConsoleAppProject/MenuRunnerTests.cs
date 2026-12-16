using ConsoleAppProject.Configuration;
using ConsoleAppProject.Menus;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace TestConsoleAppProject;

[Collection(ConsoleCollection.Name)]
public class MenuRunnerTests : ConsoleTestBase
{
    private readonly MenuRunner _runner = new(Options.Create(new AppOptions()), NullLogger<MenuRunner>.Instance);

    [Fact]
    public async Task RunAsync_ChooseExit_ReturnsWithoutRunningAnything()
    {
        var ran = false;
        SetInput("2");

        await _runner.RunAsync(new TestMenu(new MenuItem("Do it", () => { ran = true; })));

        ran.ShouldBeFalse();
        Output.ShouldContain("2] Exit");
    }

    [Fact]
    public async Task RunAsync_ChooseAction_RunsItPausesThenShowsMenuAgain()
    {
        var runs = 0;
        SetInput("1", "", "2");   // choose item, press Enter, exit

        await _runner.RunAsync(new TestMenu(new MenuItem("Do it", () => { runs++; })));

        runs.ShouldBe(1);
    }

    [Fact]
    public async Task RunAsync_AsyncAction_IsAwaited()
    {
        var completed = false;
        SetInput("1", "", "2");

        await _runner.RunAsync(new TestMenu(new MenuItem("Async", async () =>
        {
            await Task.Yield();
            completed = true;
        })));

        completed.ShouldBeTrue();
    }

    [Fact]
    public async Task RunAsync_Submenu_ShowsBackAndReturnsToParent()
    {
        var ran = false;
        var child = new TestMenu("Child", new MenuItem("Child action", () => { ran = true; }));
        SetInput("1", "1", "", "2", "2");   // open child, run action, Enter, Back, Exit

        await _runner.RunAsync(new TestMenu(new MenuItem(child)));

        ran.ShouldBeTrue();
        Output.ShouldContain("2] Back");
    }

    [Fact]
    public async Task RunAsync_ActionThrows_ShowsErrorAndKeepsRunning()
    {
        SetInput("1", "", "2");

        await _runner.RunAsync(new TestMenu(new MenuItem("Boom", () => throw new InvalidOperationException("kaboom"))));

        Output.ShouldContain("An error occurred: kaboom");
    }

    [Fact]
    public async Task RunAsync_InputEnds_ThrowsEndOfStream()
    {
        SetInput();

        await Should.ThrowAsync<EndOfStreamException>(() => _runner.RunAsync(new TestMenu()));
    }

    private sealed class TestMenu : Menu
    {
        private readonly string _title;
        private readonly MenuItem[] _items;

        public TestMenu(params MenuItem[] items)
            : this("Test", items)
        {
        }

        public TestMenu(string title, params MenuItem[] items)
        {
            _title = title;
            _items = items;
        }

        public override string Title => _title;

        public override IEnumerable<MenuItem> GetItems() => _items;
    }
}
