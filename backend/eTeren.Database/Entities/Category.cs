namespace eTeren.Database.Entities;

public class Category : IReferenceEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
