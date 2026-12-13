namespace eTeren.Database.Entities;

/// <summary>A row of a reference table: every one has a name that users search and sort by.</summary>
public interface IReferenceEntity : IEntity
{
    string Name { get; set; }
}
