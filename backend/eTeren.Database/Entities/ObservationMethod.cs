namespace eTeren.Database.Entities;

public class ObservationMethod : IReferenceEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
