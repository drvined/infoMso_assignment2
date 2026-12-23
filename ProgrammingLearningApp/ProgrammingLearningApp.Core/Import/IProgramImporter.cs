using ProgrammingLearningApp.Domain;

namespace ProgrammingLearningApp.Import;

//strategy pattern import format, the counterpart of IProgramExporter
public interface IProgramImporter
{
    string FileExtension { get; }

    //throws a FormatException when the text is not a valid program in this format
    GridProgram Import(string name, string text);
}
