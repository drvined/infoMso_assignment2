using ProgrammingLearningApp.Domain;
using ProgrammingLearningApp.Exercises;

namespace ProgrammingLearningApp.Import;

//picks the importer that belongs to the extension of a file, so both user interfaces support the same formats
//a new format only needs a new IProgramImporter in the list below
public sealed class ProgramFileImporter
{
    private readonly List<IProgramImporter> _importers = [new TextProgramImporter(), new CodeOrgProgramImporter()];
    private readonly IFileReader _fileReader;

    // reader is a parameter so tests can pass a fake
    public ProgramFileImporter(IFileReader? fileReader = null)
    {
        _fileReader = fileReader ?? new FileSystemFileReader();
    }

    public IReadOnlyList<string> SupportedExtensions => _importers.Select(i => i.FileExtension).ToList();

    public GridProgram ImportFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!_fileReader.Exists(path))
        {
            throw new FileNotFoundException($"Program file not found: {path}", path);
        }

        return Import(path, _fileReader.ReadAllText(path));
    }

    //for text that is already read, the file name decides the format and the name of the program
    public GridProgram Import(string fileName, string text)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(text);

        var extension = Path.GetExtension(fileName);
        var importer = _importers.Find(i => i.FileExtension.Equals(extension, StringComparison.OrdinalIgnoreCase))
            ?? throw new FormatException(
                $"Files of type '{extension}' are not supported. Use {string.Join(" or ", SupportedExtensions)}.");

        return importer.Import(Path.GetFileNameWithoutExtension(fileName), text);
    }
}
