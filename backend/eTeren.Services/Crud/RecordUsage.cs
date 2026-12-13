namespace eTeren.Services.Crud;

/// <summary>How many rows of one other table point to a record.</summary>
public sealed record RecordUsage(int Count, string Singular, string Plural)
{
    public override string ToString() => $"{Count} {(Count == 1 ? Singular : Plural)}";
}
