using ProgrammingLearningApp.Export;
using Xunit;

namespace ProgrammingLearningApp.Tests;

public class ExportPathFinderTests
{
    private const string Folder = "exports";

    private static string FindFreePath(params string[] existingFiles)
    {
        var files = existingFiles.ToDictionary(file => Path.Combine(Folder, file), _ => string.Empty);

        return new ExportPathFinder(new FakeFileReader(files)).FindFreePath(Folder, "programma", ".txt");
    }

    [Fact]
    public void FindFreePath_NoExistingFile_UsesTheNameItself()
    {
        Assert.Equal(Path.Combine(Folder, "programma.txt"), FindFreePath());
    }

    [Fact]
    public void FindFreePath_NameIsTaken_AddsTheFirstFreeNumber()
    {
        Assert.Equal(
            Path.Combine(Folder, "programma (3).txt"),
            FindFreePath("programma.txt", "programma (2).txt"));
    }

    [Fact]
    public void FindFreePath_OtherExtensionExists_KeepsTheName()
    {
        Assert.Equal(Path.Combine(Folder, "programma.txt"), FindFreePath("programma.json"));
    }
}
