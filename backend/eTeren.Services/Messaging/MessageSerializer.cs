using System.Text.Json;

namespace eTeren.Services.Messaging;

public static class MessageSerializer
{
    /// <summary>
    /// Used by the publisher and the consumers. A missing constructor value or a null in a non-nullable property
    /// fails deserialisation instead of reaching the handler as null.
    /// </summary>
    public static readonly JsonSerializerOptions Options = new()
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };
}
