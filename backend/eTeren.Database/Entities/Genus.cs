namespace eTeren.Database.Entities;

public class Genus : IReferenceEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int FamilyId { get; set; }
    public Family Family { get; set; } = null!;
}
