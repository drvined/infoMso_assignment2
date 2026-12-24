using ProgrammingLearningApp.Exercises;

namespace ProgrammingLearningApp.Export;

//finds a file path that is not used yet, so an export never overwrites an earlier one
public sealed class ExportPathFinder
{
    private readonly IFileReader _fileReader;

    // reader is a parameter so tests can pass a fake
    public ExportPathFinder(IFileReader? fileReader = null)
    {
        _fileReader = fileReader ?? new FileSystemFileReader();
    }

    //gives name.txt, or name (2).txt, name (3).txt and so on when that file already exists
    public string FindFreePath(string folder, string name, string extension)
    {
        ArgumentNullException.ThrowIfNull(folder);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(extension);

        var path = Path.Combine(folder, name + extension);

        for (var number = 2; _fileReader.Exists(path); number++)
        {
            path = Path.Combine(folder, $"{name} ({number}){extension}");
        }

        return path;
    }
}
