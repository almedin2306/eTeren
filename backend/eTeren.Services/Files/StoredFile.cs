namespace eTeren.Services.Files;

/// <summary>An open file from the storage; whoever receives it closes the stream.</summary>
public sealed record StoredFile(Stream Content, string ContentType, string Name);
