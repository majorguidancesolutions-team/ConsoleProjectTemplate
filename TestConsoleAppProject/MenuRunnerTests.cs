using ConsoleAppProject.Configuration;
using ConsoleAppProject.Menus;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace TestConsoleAppProject;

[Collection(ConsoleCollection.Name)]
public class MenuRunnerTests : ConsoleTestBase
{
    private readonly MenuRunner _runner;
    private int _runCount;

    public MenuRunnerTests()
    {
        _runner = new MenuRunner(Options.Create(new AppOptions()), NullLogger<MenuRunner>.Instance);
        _runCount = 0;
    }

    // Methods the test menus can run
    private void CountRun()
    {
        _runCount++;
    }

    private async Task CountRunAsync()
    {
        await Task.Delay(1);
        _runCount++;
    }

    private void ThrowError()
    {
        throw new InvalidOperationException("kaboom");
    }

    private static TestMenu MenuWithOneItem(MenuItem item)
    {
        List<MenuItem> items = new List<MenuItem>();
        items.Add(item);
        return new TestMenu("Test", items);
    }

    [Fact]
    public async Task RunAsync_ChooseExit_ReturnsWithoutRunningAnything()
    {
        SetInput("2");

        await _runner.RunAsync(MenuWithOneItem(new MenuItem("Do it", CountRun)));

        _runCount.ShouldBe(0);
        Output.ShouldContain("2] Exit");
    }

    [Fact]
    public async Task RunAsync_ChooseItem_RunsItThenShowsMenuAgain()
    {
        SetInput("1", "", "2");   // choose item, press Enter, Exit

        await _runner.RunAsync(MenuWithOneItem(new MenuItem("Do it", CountRun)));

        _runCount.ShouldBe(1);
    }

    [Fact]
    public async Task RunAsync_AsyncItem_IsAwaited()
    {
        SetInput("1", "", "2");

        await _runner.RunAsync(MenuWithOneItem(new MenuItem("Async", CountRunAsync)));

        _runCount.ShouldBe(1);
    }

    [Fact]
    public async Task RunAsync_Submenu_ShowsBackAndReturnsToParent()
    {
        TestMenu child = MenuWithOneItem(new MenuItem("Child item", CountRun));
        SetInput("1", "1", "", "2", "2");   // open child, run item, Enter, Back, Exit

        await _runner.RunAsync(MenuWithOneItem(new MenuItem(child)));

        _runCount.ShouldBe(1);
        Output.ShouldContain("2] Back");
    }

    [Fact]
    public async Task RunAsync_ItemThrows_ShowsErrorAndKeepsRunning()
    {
        SetInput("1", "", "2");

        await _runner.RunAsync(MenuWithOneItem(new MenuItem("Boom", ThrowError)));

        Output.ShouldContain("An error occurred: kaboom");
    }

    [Fact]
    public async Task RunAsync_InputEnds_ThrowsEndOfStream()
    {
        SetInput();
        TestMenu menu = new TestMenu("Test", new List<MenuItem>());

        await Should.ThrowAsync<EndOfStreamException>(_runner.RunAsync(menu));
    }
}
