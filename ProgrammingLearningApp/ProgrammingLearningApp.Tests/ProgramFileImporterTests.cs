using ProgrammingLearningApp.Domain;
using ProgrammingLearningApp.Import;
using Xunit;

namespace ProgrammingLearningApp.Tests;

public class ProgramFileImporterTests
{
    private const string CodeOrgProgram =
        """{ "type": "program", "children": [{ "type": "statementList", "children": [{ "type": "maze_moveForward" }] }] }""";

    private static ProgramFileImporter ImporterWith(string path, string contents) =>
        new(new FakeFileReader(new Dictionary<string, string> { [path] = contents }));

    [Fact]
    public void ImportFile_TextFile_IsReadAsOurOwnFormat()
    {
        var program = ImporterWith("maps/Rectangle2.txt", TestPrograms.Example2).ImportFile("maps/Rectangle2.txt");

        Assert.Equal("Rectangle2", program.Name);
        Assert.IsType<Repeat>(Assert.Single(program.Commands));
    }

    [Theory]
    [InlineData("maps/maze.json")]
    [InlineData("maps/maze.JSON")]
    public void ImportFile_JsonFile_IsReadAsCodeOrg(string path)
    {
        var program = ImporterWith(path, CodeOrgProgram).ImportFile(path);

        Assert.Equal("maze", program.Name);
        Assert.IsType<Move>(Assert.Single(program.Commands));
    }

    [Theory]
    [InlineData("program.docx")]
    [InlineData("program")]
    public void Import_UnknownExtension_ThrowsWithTheSupportedOnes(string fileName)
    {
        var error = Assert.Throws<FormatException>(() => new ProgramFileImporter().Import(fileName, "Move 1"));

        Assert.Contains(".txt or .json", error.Message);
    }

    [Fact]
    public void ImportFile_MissingFile_Throws()
    {
        var importer = ImporterWith("a.txt", "Move 1");

        Assert.Throws<FileNotFoundException>(() => importer.ImportFile("b.txt"));
    }
}
