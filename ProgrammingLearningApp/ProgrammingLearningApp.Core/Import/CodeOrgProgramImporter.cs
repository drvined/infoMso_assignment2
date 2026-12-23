using System.Text.Json;
using ProgrammingLearningApp.Domain;

namespace ProgrammingLearningApp.Import;

//imports a code.org program, the json is a tree of blocks: program -> statementList -> commands
//only blocks that our language also has can be imported, any other block gives a FormatException
public sealed class CodeOrgProgramImporter : IProgramImporter
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private sealed record Block(string? Type, List<Block?>? Children);

    public string FileExtension => ".json";

    public GridProgram Import(string name, string text)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(text);

        var root = ReadRoot(text);
        if (root?.Type != "program")
        {
            throw new FormatException("This is not a code.org program: the outer block must have type 'program'.");
        }

        var commands = ChildrenOf(root).SelectMany(ToCommands).ToList();
        if (commands.Count == 0)
        {
            throw new FormatException("The program contains no commands.");
        }

        return new GridProgram(name, commands);
    }

    private static Block? ReadRoot(string text)
    {
        try
        {
            return JsonSerializer.Deserialize<Block>(text, Options);
        }
        catch (JsonException ex)
        {
            throw new FormatException("The file is not a valid code.org json file.", ex);
        }
    }

    private static List<Command> ToCommands(Block? list) =>
        list?.Type == "statementList"
            ? ChildrenOf(list).Select(ToCommand).ToList()
            : throw Unsupported(list);

    private static Command ToCommand(Block? block) => block?.Type switch
    {
        //a code.org move is always one cell
        "maze_moveForward" => new Move(1),
        "maze_turn" => ToTurn(block),
        _ => throw Unsupported(block)
    };

    //the direction of a turn is not in the block itself but in its only child
    private static Turn ToTurn(Block block) => ChildrenOf(block) switch
    {
        [{ Type: "turnLeft" }] => new Turn(TurnSide.Left),
        [{ Type: "turnRight" }] => new Turn(TurnSide.Right),
        _ => throw new FormatException("A 'maze_turn' block needs one child: 'turnLeft' or 'turnRight'.")
    };

    private static List<Block?> ChildrenOf(Block block) => block.Children ?? [];

    private static FormatException Unsupported(Block? block) =>
        new($"The code.org block '{block?.Type ?? "without type"}' is not supported, so this program cannot be imported.");
}
