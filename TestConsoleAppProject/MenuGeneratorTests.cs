using ConsoleAppProject.Menus;

namespace TestConsoleAppProject;

public class MenuGeneratorTests
{
    [Fact]
    public void GenerateMenu_NumbersOptionsFromOne()
    {
        List<string> options = new List<string> { "First", "Second" };

        string menu = MenuGenerator.GenerateMenu("Title", "Pick", options, 30);

        menu.ShouldContain("1] First");
        menu.ShouldContain("2] Second");
    }

    [Theory]
    [InlineData(20)]
    [InlineData(40)]
    [InlineData(80)]
    public void GenerateMenu_AllBordersUseLineLength(int lineLength)
    {
        List<string> options = new List<string> { "Only" };

        string menu = MenuGenerator.GenerateMenu("Title", "Pick", options, lineLength);
        string[] lines = menu.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        string stars = new string('*', lineLength);
        string dashes = new string('-', lineLength);
        lines[0].ShouldBe(stars);
        lines[2].ShouldBe(stars);
        lines[4].ShouldBe(dashes);
        lines[lines.Length - 1].ShouldBe(stars);
    }
}
