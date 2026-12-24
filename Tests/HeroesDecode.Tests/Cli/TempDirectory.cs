namespace HeroesDecode.Tests.Cli;

internal sealed class TempDirectory : IDisposable
{
    public string FullPath { get; } = Directory.CreateTempSubdirectory("HeroesDecode.Tests-").FullName;

    public string GetPath(params string[] paths) => Path.Combine([FullPath, .. paths]);

    public string CopyFile(string sourceFile, params string[] paths)
    {
        string destination = GetPath(paths);

        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(sourceFile, destination);

        return destination;
    }

    public string CreateInvalidFile(string fileName)
    {
        string destination = GetPath(fileName);
        File.WriteAllText(destination, "not a replay");

        return destination;
    }

    public void Dispose() => Directory.Delete(FullPath, true);
}