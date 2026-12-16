using ConsoleAppProject.Menus;

namespace TestConsoleAppProject;

public class MenuGeneratorTests
{
    [Fact]
    public void GenerateMenu_NumbersOptionsFromOne()
    {
        var menu = MenuGenerator.GenerateMenu("Title", "Pick", ["First", "Second"], 30);

        menu.ShouldContain("1] First");
        menu.ShouldContain("2] Second");
    }

    [Theory]
    [InlineData(20)]
    [InlineData(40)]
    [InlineData(80)]
    public void GenerateMenu_AllBordersUseLineLength(int lineLength)
    {
        var lines = MenuGenerator.GenerateMenu("Title", "Pick", ["Only"], lineLength)
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        lines.Where(l => l.All(c => c is '*' or '-'))
             .ShouldAllBe(l => l.Length == lineLength);
        lines[^1].ShouldBe(new string('*', lineLength));
    }
}
