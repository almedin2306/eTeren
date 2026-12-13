using System.ComponentModel.DataAnnotations;
using System.Text;

namespace eTeren.Model.Validation;

/// <summary>
/// Limits the size of a text in bytes, not characters. BCrypt silently ignores everything after 72 bytes, and letters
/// such as š, č and ž take two bytes each.
/// </summary>
public sealed class MaxUtf8BytesAttribute(int maxBytes) : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is not string text || Encoding.UTF8.GetByteCount(text) <= maxBytes;
}
