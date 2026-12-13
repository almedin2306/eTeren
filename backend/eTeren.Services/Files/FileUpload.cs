namespace eTeren.Services.Files;

/// <summary>A file received from a client. The content type is what the client claims, so it is always checked.</summary>
public sealed record FileUpload(Stream Content, string ContentType, long Length);
