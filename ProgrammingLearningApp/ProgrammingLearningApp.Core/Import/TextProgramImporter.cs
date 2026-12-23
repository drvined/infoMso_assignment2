using ProgrammingLearningApp.Domain;
using ProgrammingLearningApp.Parsing;

namespace ProgrammingLearningApp.Import;

//imports a program in our own text format, the parser does the work
public sealed class TextProgramImporter : IProgramImporter
{
    private readonly ProgramParser _parser = new();

    public string FileExtension => ".txt";

    public GridProgram Import(string name, string text) => _parser.Parse(name, text);
}
