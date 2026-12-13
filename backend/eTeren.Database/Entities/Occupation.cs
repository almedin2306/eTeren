namespace eTeren.Database.Entities;

public class Occupation : IReferenceEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
