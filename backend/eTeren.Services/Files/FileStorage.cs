using eTeren.Model.Options;

namespace eTeren.Services.Files;

/// <summary>
/// Maps the relative paths stored in the database and in messages to files on the shared volume, and refuses any
/// path that would point outside the storage root.
/// </summary>
public sealed class FileStorage(FileStorageOptions options)
{
    private readonly string _rootPath = Path.GetFullPath(options.RootPath).TrimEnd(Path.DirectorySeparatorChar)
        + Path.DirectorySeparatorChar;

    public string GetFullPath(string relativePath)
    {
        if (Path.IsPathRooted(relativePath))
        {
            throw new InvalidOperationException($"Storage path '{relativePath}' must be relative to the storage root.");
        }

        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));
        if (!fullPath.StartsWith(_rootPath, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Storage path '{relativePath}' points outside the storage root.");
        }

        return fullPath;
    }
}
