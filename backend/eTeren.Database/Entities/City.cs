namespace eTeren.Database.Entities;

public class City : IReferenceEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
