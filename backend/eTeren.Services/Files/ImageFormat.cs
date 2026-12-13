using eTeren.Model.Constants;
using eTeren.Model.Exceptions;

namespace eTeren.Services.Files;

/// <summary>The image formats the application accepts and the first bytes that every file of that format has.</summary>
public sealed class ImageFormat
{
    private static readonly ImageFormat[] All =
    [
        new(".jpg", "image/jpeg", [0xFF, 0xD8, 0xFF]),
        new(".png", "image/png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
    ];

    private static readonly int LongestSignature = All.Max(format => format._signature.Length);

    private readonly byte[] _signature;

    private ImageFormat(string extension, string contentType, byte[] signature)
    {
        Extension = extension;
        ContentType = contentType;
        _signature = signature;
    }

    public string Extension { get; }

    public string ContentType { get; }

    /// <summary>
    /// Checks the size, the claimed MIME type and the first bytes of an upload. The file name is ignored, because a
    /// client can give any file the extension .jpg.
    /// </summary>
    /// <param name="upload">The received file; its stream is returned to the start.</param>
    /// <param name="field">The form field under which the client shows the error.</param>
    /// <param name="cancellationToken">Cancels reading.</param>
    public static async Task<ImageFormat> DetectAsync(FileUpload upload, string field, CancellationToken cancellationToken)
    {
        if (upload.Length is 0 or > ValidationRules.ImageMaxBytes)
        {
            throw new ValidationException(field, ValidationRules.ImageMessage);
        }

        var start = new byte[LongestSignature];
        var read = await upload.Content.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false, cancellationToken);
        upload.Content.Position = 0;

        return All.SingleOrDefault(format =>
                format.ContentType.Equals(upload.ContentType, StringComparison.OrdinalIgnoreCase)
                && start.AsSpan(0, read).StartsWith(format._signature))
            ?? throw new ValidationException(field, ValidationRules.ImageMessage);
    }

    public static ImageFormat FromPath(string path) =>
        All.Single(format => format.Extension == Path.GetExtension(path));
}
