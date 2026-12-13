using eTeren.Model.Options;
using Microsoft.Extensions.Logging;

namespace eTeren.Services.Files;

/// <summary>
/// Saves, opens and deletes files on the shared volume. The database and the messages hold relative paths; refuses any
/// path that would point outside the storage root.
/// </summary>
public sealed class FileStorage(FileStorageOptions options, ILogger<FileStorage> logger)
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

    /// <summary>Saves the content under a new random name and returns the relative path for the database.</summary>
    public async Task<string> SaveAsync(string folder, string extension, Stream content, CancellationToken cancellationToken)
    {
        // Always "/", because the path is written by one service and read by another, possibly on a different system.
        var relativePath = $"{folder}/{Guid.NewGuid():N}{extension}";
        var fullPath = GetFullPath(relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        try
        {
            await using var file = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
            await content.CopyToAsync(file, cancellationToken);
        }
        catch
        {
            // Half of a file is of no use: the disk is full or the client closed the connection.
            Delete(relativePath);
            throw;
        }

        return relativePath;
    }

    public Stream OpenRead(string relativePath) =>
        new FileStream(GetFullPath(relativePath), FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);

    /// <summary>
    /// Deletes a file whose database row is already gone. A failure is only logged: the user's action has succeeded
    /// and a file without a row is not visible anywhere.
    /// </summary>
    public void Delete(string relativePath)
    {
        try
        {
            File.Delete(GetFullPath(relativePath));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            logger.LogError(exception, "File {Path} could not be deleted from the storage", relativePath);
        }
    }
}
