using ProgrammingLearningApp.Domain;
using ProgrammingLearningApp.Execution;
using ProgrammingLearningApp.Export;
using ProgrammingLearningApp.Import;
using ProgrammingLearningApp.Parsing;
using Xunit;

namespace ProgrammingLearningApp.Tests;

public class CodeOrgProgramImporterTests
{
    private const string MoveBlock = """{ "id": "0", "type": "maze_moveForward" }""";
    private const string LeftBlock = """{ "id": "2", "type": "maze_turn", "children": [{ "id": "1", "type": "turnLeft" }] }""";
    private const string RightBlock = """{ "id": "4", "type": "maze_turn", "children": [{ "id": "3", "type": "turnRight" }] }""";

    private static string ProgramWith(params string[] blocks) =>
        $$"""
        { "id": "9", "type": "program", "children": [
            { "id": "8", "type": "statementList", "children": [{{string.Join(",", blocks)}}] }
        ] }
        """;

    private static GridProgram Import(string json) => new CodeOrgProgramImporter().Import("test", json);

    [Fact]
    public void Import_UsesTheGivenName()
    {
        Assert.Equal("test", Import(ProgramWith(MoveBlock)).Name);
    }

    [Fact]
    public void Import_MoveForward_BecomesMoveOfOneStep()
    {
        var command = Assert.Single(Import(ProgramWith(MoveBlock)).Commands);

        Assert.Equal(1, Assert.IsType<Move>(command).Steps);
    }

    [Theory]
    [InlineData(LeftBlock, TurnSide.Left)]
    [InlineData(RightBlock, TurnSide.Right)]
    public void Import_Turn_ReadsTheSideFromItsChild(string block, TurnSide expected)
    {
        var command = Assert.Single(Import(ProgramWith(block)).Commands);

        Assert.Equal(expected, Assert.IsType<Turn>(command).Side);
    }

    //program 1 and 2 from appendix A of the assignment
    [Fact]
    public void Import_AssignmentProgram1_GivesTheExpectedResult()
    {
        var program = Import(ProgramWith(MoveBlock, RightBlock, RightBlock, MoveBlock));

        var result = new ProgramExecutor().Execute(program);

        Assert.Equal("Move 1, Turn right, Turn right, Move 1.", result.FormatTrace());
        Assert.Equal("End state (0,0) facing west.", result.FormatEndState());
    }

    [Fact]
    public void Import_AssignmentProgram2_GivesTheExpectedResult()
    {
        var program = Import(ProgramWith(MoveBlock, LeftBlock, RightBlock, MoveBlock, LeftBlock));

        var result = new ProgramExecutor().Execute(program);

        Assert.Equal("Move 1, Turn left, Turn right, Move 1, Turn left.", result.FormatTrace());
        Assert.Equal("End state (2,0) facing north.", result.FormatEndState());
    }

    //the ui puts the imported program in the editor as text, so it must be readable by the parser again
    [Fact]
    public void Import_ExportedAsText_CanBeParsedToTheSameProgram()
    {
        var text = new TextProgramExporter().ToText(Import(ProgramWith(MoveBlock, LeftBlock, RightBlock)));

        var parsedAgain = new ProgramParser().Parse("test", text);

        Assert.Equal(text, new TextProgramExporter().ToText(parsedAgain));
    }

    [Theory]
    [InlineData("maze_ifElse")]
    [InlineData("maze_forever")]
    public void Import_UnsupportedCommand_ThrowsWithTheBlockName(string type)
    {
        var json = ProgramWith(MoveBlock, $$"""{ "id": "5", "type": "{{type}}" }""");

        var error = Assert.Throws<FormatException>(() => Import(json));

        Assert.Contains(type, error.Message);
    }

    //program 3 from the appendix has maze_forever directly in the program instead of a statementList
    [Fact]
    public void Import_ForeverAsOuterBlock_ThrowsWithTheBlockName()
    {
        const string json = """{ "type": "program", "children": [{ "type": "maze_forever", "children": [] }] }""";

        var error = Assert.Throws<FormatException>(() => Import(json));

        Assert.Contains("maze_forever", error.Message);
    }

    [Theory]
    [InlineData("""{ "type": "maze_turn" }""")]
    [InlineData("""{ "type": "maze_turn", "children": [] }""")]
    [InlineData("""{ "type": "maze_turn", "children": [null] }""")]
    [InlineData("""{ "type": "maze_turn", "children": [{ "type": "turnAround" }] }""")]
    public void Import_TurnWithoutValidSide_Throws(string block)
    {
        Assert.Throws<FormatException>(() => Import(ProgramWith(block)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Move 10")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("""{ "type": 5 }""")]
    [InlineData("""{ "type": "program" }""")]
    [InlineData("""{ "type": "program", "children": [null] }""")]
    [InlineData("""{ "type": "program", "children": [{ "type": "statementList", "children": [] }] }""")]
    [InlineData("""{ "type": "program", "children": [{ "type": "statementList", "children": [{}] }] }""")]
    public void Import_InvalidFile_Throws(string json)
    {
        Assert.Throws<FormatException>(() => Import(json));
    }

    [Fact]
    public void Import_OurOwnJsonExport_IsNotACodeOrgProgram()
    {
        var json = new JsonProgramExporter().Export(new GridProgram("test", [new Move(1)]));

        var error = Assert.Throws<FormatException>(() => Import(json));

        Assert.Contains("not a code.org program", error.Message);
    }
}
